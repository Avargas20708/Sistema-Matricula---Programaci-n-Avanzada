document.querySelectorAll('nav a').forEach(a => {
  if (a.pathname === location.pathname) a.setAttribute('aria-current', 'page')
});

// Extensiones finales: consultas Razor parciales y widgets de selección.
document.querySelectorAll('[data-ajax-list]').forEach(root => {
  const form = root.querySelector('[data-ajax-filtros]'),
    result = root.querySelector('[data-ajax-result]'),
    error = root.querySelector('[data-ajax-error]');
  let timer, controller, sequence = 0;
  async function load(url) {
    const id = ++sequence;
    controller?.abort();
    controller = new AbortController();
    error.textContent = '';
    result.setAttribute('aria-busy', 'true');
    try {
      const r = await fetch(url, {
        headers: {
          'X-Requested-With': 'XMLHttpRequest'
        },
        signal: controller.signal,
        cache: 'no-store'
      });
      if (r.redirected) {
        location.assign(r.url);
        return;
      }
      if (!r.ok) throw new Error('No se pudo actualizar el listado. Intente nuevamente.');
      const html = await r.text();
      if (id === sequence) result.innerHTML = html;
    } catch (e) {
      if (e.name !== 'AbortError') error.textContent = e.message?.startsWith('No se pudo') ? e.message : 'No se pudo conectar con el servidor. Intente nuevamente.';
    } finally {
      if (id === sequence) result.setAttribute('aria-busy', 'false');
    }
  }
  const filter = () => {
    clearTimeout(timer);
    const q = new URLSearchParams(new FormData(form));
    q.set('page', '1');
    load(form.action + '?' + q);
  };
  form.addEventListener('submit', e => {
    e.preventDefault();
    filter();
  });
  form.querySelectorAll('input[type=search]').forEach(x => x.addEventListener('input', () => {
    clearTimeout(timer);
    timer = setTimeout(filter, 350);
  }));
  form.querySelectorAll('select').forEach(x => x.addEventListener('change', filter));
  root.addEventListener('click', e => {
    const a = e.target.closest('[data-ajax-page]');
    if (a) {
      e.preventDefault();
      clearTimeout(timer);
      load(a.href);
    }
  });
});

function actualizarResumen() {
  const selected = [...document.querySelectorAll('input[name=GrupoIds]:checked')];
  const cursos = document.getElementById('resumen-cursos'),
    creditos = document.getElementById('resumen-creditos');
  if (cursos) cursos.textContent = selected.length;
  if (creditos) creditos.textContent = selected.reduce((sum, x) => sum + Number(x.dataset.creditos), 0);
}
document.querySelectorAll('input[name=GrupoIds]').forEach(x => x.addEventListener('change', actualizarResumen));
actualizarResumen();
document.querySelectorAll('form[data-confirm]').forEach(f => f.addEventListener('submit', e => {
  if (!confirm(f.dataset.confirm)) e.preventDefault();
}));
