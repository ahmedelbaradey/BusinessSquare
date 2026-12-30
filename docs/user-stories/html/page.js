(() => {
  const all = selector => [...document.querySelectorAll(selector)];
  const byId = id => document.getElementById(id);
  const stories = all('.story'), fields = ['platform', 'phase', 'status'].map(byId), search = byId('q'), toggle = byId('toggle');
  stories.forEach(story => { story.words = story.textContent.toLowerCase(); });

  const filter = () => {
    const words = search.value.toLowerCase().split(/\s+/).filter(Boolean);
    let shown = 0;
    stories.forEach(story => {
      const fits = fields.every(f => !f.value || story.dataset[f.id] === f.value) && words.every(w => story.words.includes(w));
      story.hidden = !fits;
      shown += fits;
    });
    all('.group').forEach(group => { group.hidden = !group.querySelector('.story:not([hidden])'); });
    byId('count').textContent = `${shown} of ${stories.length} stories`;
    byId('none').hidden = shown > 0;
  };

  const show = () => {
    let target;
    try { target = byId(decodeURIComponent(location.hash.slice(1))); } catch { target = null; }
    const view = target?.closest('.view') ?? byId('stories');
    all('.view').forEach(v => v.classList.toggle('on', v === view));
    all('header nav a').forEach(a => a.getAttribute('href') === `#${view.id}` ? a.setAttribute('aria-current', 'page') : a.removeAttribute('aria-current'));
    if (!target || target === view) { scrollTo(0, 0); return; }
    if (target.hidden) { search.value = ''; fields.forEach(f => { f.value = ''; }); filter(); }
    if (target.matches('details')) target.open = true;
    target.scrollIntoView();
  };

  document.documentElement.classList.add('js');
  [search, ...fields].forEach(f => f.addEventListener('input', filter));
  toggle.addEventListener('click', () => {
    const open = toggle.textContent === 'Open all';
    stories.forEach(s => { s.open = open; });
    toggle.textContent = open ? 'Close all' : 'Open all';
  });
  let opened = [];
  addEventListener('beforeprint', () => { opened = all('details:not([open])'); opened.forEach(d => { d.open = true; }); });
  addEventListener('afterprint', () => opened.forEach(d => { d.open = false; }));
  addEventListener('hashchange', show);
  filter();
  show();
})();
