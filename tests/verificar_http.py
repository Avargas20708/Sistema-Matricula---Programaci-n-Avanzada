"""HTTP smoke and authorization tests for Sistema Matrícula Universitaria."""
from pathlib import Path
import argparse
import datetime
import html
import json
import os
import sqlite3
import subprocess
import tempfile
import time
import requests
from bs4 import BeautifulSoup

parser = argparse.ArgumentParser()
parser.add_argument("--project", required=True)
parser.add_argument("--dotnet", default="dotnet")
parser.add_argument("--report", default="resultado_http.json")
parser.add_argument("--port", type=int, default=5192)
args = parser.parse_args()
project = Path(args.project).resolve()
report = Path(args.report).resolve()
report.parent.mkdir(parents=True, exist_ok=True)
base = f"http://127.0.0.1:{args.port}"
results = []

def check(name, description, condition):
    results.append({"id": name, "prueba": description, "resultado": "APROBADA" if condition else "FALLÓ"})
    print(f"{results[-1]['resultado']}: {name} {description}", flush=True)
    if not condition:
        raise AssertionError(description)

def query(dbfile, sql, *params):
    connection = sqlite3.connect(dbfile)
    try:
        row = connection.execute(sql, params).fetchone()
        return row[0] if len(row) == 1 else row
    finally:
        connection.close()

def get(session, path):
    response = session.get(base + path, allow_redirects=False, timeout=10)
    response.encoding = "utf-8"
    return response

def post(session, path, data=None):
    page = get(session, path)
    soup = BeautifulSoup(page.text, "html.parser")
    token = soup.select_one('input[name="__RequestVerificationToken"]')
    if token is None:
        raise AssertionError(f"No se encontró token antifalsificación en {path}")
    form = dict(data or {})
    form["__RequestVerificationToken"] = token["value"]
    response = session.post(base + path, data=form, allow_redirects=False, timeout=10)
    response.encoding = "utf-8"
    return response

def login(email, password, role):
    session = requests.Session()
    suffix = {"Administrador": "admin=true", "Estudiante": "estudiante=true", "Docente": "docente=true"}[role]
    page = get(session, "/Account/Login?" + suffix)
    soup = BeautifulSoup(page.text, "html.parser")
    token = soup.select_one('input[name="__RequestVerificationToken"]')
    if token is None:
        raise AssertionError("No se encontró token en el acceso")
    response = session.post(base + "/Account/Login", data={
        "Correo": email,
        "Password": password,
        "TipoAcceso": role,
        "__RequestVerificationToken": token["value"],
    }, allow_redirects=False, timeout=10)
    response.encoding = "utf-8"
    if response.status_code != 302:
        raise AssertionError(f"Falló el acceso {role}: {response.status_code} {response.text[:300]}")
    return session

with tempfile.TemporaryDirectory(prefix="sm-http-") as temp:
    dbfile = str(Path(temp) / "sm-test.db")
    env = os.environ.copy()
    env.update({
        "ASPNETCORE_ENVIRONMENT": "Demo",
        "ASPNETCORE_URLS": base,
        "ConnectionStrings__DemoConnection": f"Data Source={dbfile};Foreign Keys=True;Pooling=False",
        "Logging__LogLevel__Default": "Warning",
    })
    log_path = Path(temp) / "server.log"
    with log_path.open("w+", encoding="utf-8") as log:
        server = subprocess.Popen([
            args.dotnet,
            str(project / "bin" / "Debug" / "net8.0" / "ProyectoFinal_VargasAnaCarolina.dll"),
        ], cwd=project, env=env, stdout=log, stderr=subprocess.STDOUT)
        try:
            for _ in range(160):
                try:
                    response = requests.get(base + "/Account/Login", timeout=1)
                    if response.status_code == 200:
                        break
                except requests.RequestException:
                    pass
                if server.poll() is not None:
                    log.flush()
                    raise RuntimeError(log_path.read_text(encoding="utf-8"))
                time.sleep(0.25)
            else:
                raise TimeoutError("No se inició el servidor")

            anonymous = requests.Session()
            check("PUBLIC-01", "La portada pública responde", get(anonymous, "/").status_code == 200)
            check("PUBLIC-02", "El catálogo público responde", get(anonymous, "/Catalogo").status_code == 200)
            check("AUTH-01", "La administración requiere autenticación", get(anonymous, "/Estudiantes").status_code == 302)
            check("AUTH-02", "El auto-registro público está deshabilitado", get(anonymous, "/Account/Register").status_code == 302)

            admin = login("Admin", "Admin123!", "Administrador")
            check("AUTH-03", "Administrador accede al panel", "Panel de administración" in get(admin, "/").text)
            check("AUTH-04", "Administrador accede al listado estudiantil", get(admin, "/Estudiantes").status_code == 200)

            career = query(dbfile, "SELECT Id FROM Carreras WHERE Codigo=?", "IS")
            student_email = "sm.prueba@campus.local"
            student_password = "PruebaSM!2026"
            payload = {
                "Identificacion": "SM-TEST-001",
                "Nombre": "Estudiante de Prueba SM",
                "Correo": student_email,
                "Telefono": "8888-1111",
                "Direccion": "Heredia",
                "CarreraId": career,
                "Password": student_password,
                "ConfirmPassword": student_password,
            }
            created = post(admin, "/Estudiantes/Create", payload)
            student_id = query(dbfile, "SELECT Id FROM Estudiantes WHERE Identificacion=?", "SM-TEST-001")
            student_user = query(dbfile, "SELECT UserId FROM Estudiantes WHERE Id=?", student_id)
            role = query(dbfile, "SELECT r.Name FROM AspNetUserRoles ur JOIN AspNetRoles r ON r.Id=ur.RoleId WHERE ur.UserId=?", student_user)
            check("STUDENT-01", "Alta administrativa crea expediente y rol Estudiante", created.status_code == 302 and student_id is not None and role == "Estudiante")

            student = login(student_email, student_password, "Estudiante")
            profile = get(student, "/Perfil")
            check("STUDENT-02", "La cuenta estudiantil abre su propio perfil", profile.status_code == 200 and "Estudiante de Prueba SM" in profile.text)
            check("STUDENT-03", "La matrícula está disponible para el estudiante", get(student, "/Inscripciones").status_code == 200)
            check("STUDENT-04", "El historial está disponible para el estudiante", get(student, "/Inscripciones/Historial").status_code == 200)
            forbidden = get(student, "/Estudiantes")
            check("STUDENT-05", "El estudiante no accede a administración", forbidden.status_code in (302, 403))

            contact = post(student, "/Perfil", {"Telefono": "8777-2222", "Direccion": "Alajuela"})
            address = query(dbfile, "SELECT Direccion FROM Estudiantes WHERE Id=?", student_id)
            check("STUDENT-06", "El estudiante actualiza solo sus datos de contacto", contact.status_code == 302 and address == "Alajuela")

            wrong = requests.Session()
            bad_login = post(wrong, "/Account/Login", {"Correo": student_email, "Password": "Incorrecta!2026", "TipoAcceso": "Estudiante"})
            check("AUTH-05", "Una contraseña incorrecta no autentica", bad_login.status_code == 200 and "No fue posible ingresar" in bad_login.text)

            teacher = login("docente@campus.local", "Docente!2026", "Docente")
            check("TEACHER-01", "Docente accede al espacio de docencia", get(teacher, "/Docencia").status_code == 200)
            check("TEACHER-02", "Docente no accede a administración", get(teacher, "/Estudiantes").status_code in (302, 403))

            delete_page = get(admin, f"/Estudiantes/Delete/{student_id}")
            soup = BeautifulSoup(delete_page.text, "html.parser")
            token = soup.select_one('input[name="__RequestVerificationToken"]')
            deleted = admin.post(base + f"/Estudiantes/Delete/{student_id}", data={"__RequestVerificationToken": token["value"]}, allow_redirects=False, timeout=10)
            check("STUDENT-07", "Administración elimina expediente, historial y cuenta de prueba", deleted.status_code == 302 and query(dbfile, "SELECT COUNT(*) FROM Estudiantes WHERE Id=?", student_id) == 0 and query(dbfile, "SELECT COUNT(*) FROM AspNetUsers WHERE Id=?", student_user) == 0)

            default_student = login("estudiante@campus.local", "Estudiante!2026", "Estudiante")
            check("STUDENT-08", "La cuenta estudiantil Demo inicia y abre el perfil", get(default_student, "/Perfil").status_code == 200)
            check("DB-01", "No hay violaciones de claves foráneas", query(dbfile, "SELECT COUNT(*) FROM pragma_foreign_key_check") == 0)
        finally:
            server.kill()
            server.wait(timeout=10)
            log.flush()
            log.seek(0)
            server_log = log.read()
            report.with_suffix(".servidor.log").write_text(server_log, encoding="utf-8")

summary = {
    "fecha_utc": datetime.datetime.now(datetime.timezone.utc).isoformat(),
    "entorno": "ASP.NET Core MVC / Identity / EF Core / SQLite Demo",
    "resultado_global": "APROBADO" if all(item["resultado"] == "APROBADA" for item in results) else "FALLÓ",
    "total": len(results),
    "pruebas": results,
}
report.write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding="utf-8")