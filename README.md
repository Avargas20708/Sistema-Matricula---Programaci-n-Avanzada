# Sistema Matrícula Universitaria (SM)

Portal académico desarrollado en ASP.NET Core MVC y .NET 8, con perfiles de administración, docencia y estudiante. Incluye gestión de carreras, cursos, grupos, expedientes, matrícula, comprobantes y sincronización opcional con Firebase.

## Inicio rápido: SQLite Demo

Requisitos: .NET SDK 8. Para usar la sincronización Firebase local, también Node.js y Java (Firebase Emulator Suite).

1. En una terminal, desde `Firebase`, ejecute `npm ci` y `npm run restaurar` para iniciar los emuladores; manténgala abierta.
2. En otra terminal, desde la raíz, ejecute `dotnet restore`, `dotnet build` y `dotnet run --launch-profile Demo`. La base SQLite y los datos de prueba se crean al iniciar.
3. Abra http://localhost:5092.

| Perfil | Usuario | Contraseña |
| --- | --- | --- |
| Administrador | Admin | Admin123! |
| Estudiante | estudiante@campus.local | Estudiante!2026 |
| Docente | docente@campus.local | Docente!2026 |

El perfil `Demo` usa SQLite y establece las cuentas de prueba al iniciar. Los datos son ficticios. El perfil `SQLServer` utiliza la conexión configurada en `appsettings.json`; prepare la base SQL Server y sus migraciones antes de usarlo. No almacene credenciales reales en archivos de configuración.

## Verificación

```powershell
dotnet restore
dotnet build --no-restore
python -m pip install -r tests/requirements.txt
python tests/verificar_http.py --project . --report TestResults/resultado_http.json
```