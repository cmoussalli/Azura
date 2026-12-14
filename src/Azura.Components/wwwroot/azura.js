// Azura.Components - small interop helpers (popups, focus, clipboard, resize, drag).
const popups = [];
const traps = new Map();
const observers = new Map();
const FOCUSABLE = 'a[href],button:not([disabled]),input:not([disabled]):not([type=hidden]),select:not([disabled]),textarea:not([disabled]),[tabindex]:not([tabindex="-1"]),[data-az-nav-item]:not([disabled])';

function focusables(el) {
  return [...el.querySelectorAll(FOCUSABLE)].filter(e => e.offsetParent !== null || e.getClientRects().length);
}

export function init() { }

// ---------- theme ----------
export function setTheme(theme) {
  const root = document.documentElement;
  try {
    if (!theme || theme === 'system') { root.removeAttribute('data-az-theme'); localStorage.removeItem('az-theme'); }
    else { root.setAttribute('data-az-theme', theme); localStorage.setItem('az-theme', theme); }
  } catch { /* storage unavailable */ }
}
export function getTheme() {
  try {
    const t = localStorage.getItem('az-theme') || 'system';
    if (t !== 'system') document.documentElement.setAttribute('data-az-theme', t);
    return t;
  } catch { return 'system'; }
}

// ---------- clipboard / download / focus ----------
export async function copyText(text) {
  try { await navigator.clipboard.writeText(text); return true; }
  catch {
    const ta = document.createElement('textarea');
    ta.value = text; ta.style.position = 'fixed'; ta.style.opacity = '0';
    document.body.appendChild(ta); ta.select();
    let ok = false;
    try { ok = document.execCommand('copy'); } catch { ok = false; }
    ta.remove();
    return ok;
  }
}
export function downloadText(fileName, text, mime) {
  const blob = new Blob([text], { type: mime || 'text/plain' });
  const a = document.createElement('a');
  a.href = URL.createObjectURL(blob); a.download = fileName;
  document.body.appendChild(a); a.click(); a.remove();
  setTimeout(() => URL.revokeObjectURL(a.href), 1000);
}
export function focusEl(el) { if (el && el.focus) el.focus(); }
export function focusById(id) { const el = document.getElementById(id); if (el) el.focus(); }
export function focusFirstIn(id) {
  const el = document.getElementById(id);
  if (!el) return;
  const f = focusables(el);
  if (f.length) f[0].focus();
}
export function scrollToEnd(el) { if (el) el.scrollTo({ left: el.scrollWidth, behavior: 'smooth' }); }
export function clickEl(el) { if (el) el.click(); }

// ---------- popups ----------
function place(p) {
  const el = p.el;
  if (!el || !el.isConnected) return;
  const vw = window.innerWidth, vh = window.innerHeight, m = 4;
  let a;
  if (p.anchor && p.anchor.isConnected) a = p.anchor.getBoundingClientRect();
  else { const x = p.opts.x ?? 0, y = p.opts.y ?? 0; a = { left: x, right: x, top: y, bottom: y, width: 0, height: 0 }; }
  if (p.opts.matchWidth) el.style.minWidth = a.width + 'px';
  const w = el.offsetWidth, h = el.offsetHeight;
  let [side, align] = (p.opts.placement || 'bottom-start').split('-');
  const gap = p.opts.offset ?? 2;
  const space = { bottom: vh - a.bottom, top: a.top, right: vw - a.right, left: a.left };
  const opposite = { bottom: 'top', top: 'bottom', left: 'right', right: 'left' };
  const need = (side === 'top' || side === 'bottom') ? h : w;
  if (space[side] < need + gap + m && space[opposite[side]] > space[side]) side = opposite[side];
  let x, y;
  if (side === 'bottom' || side === 'top') {
    y = side === 'bottom' ? a.bottom + gap : a.top - gap - h;
    x = align === 'end' ? a.right - w : align === 'center' ? a.left + a.width / 2 - w / 2 : a.left;
  } else {
    x = side === 'right' ? a.right + gap : a.left - gap - w;
    y = align === 'end' ? a.bottom - h : align === 'center' ? a.top + a.height / 2 - h / 2 : a.top;
  }
  x = Math.max(m, Math.min(x, vw - w - m));
  y = Math.max(m, Math.min(y, vh - h - m));
  el.style.left = x + 'px'; el.style.top = y + 'px';
  el.style.visibility = 'visible';
  el.dataset.side = side;
}

function closePopup(p, restoreFocus) {
  const i = popups.indexOf(p);
  if (i < 0) return;
  popups.splice(i, 1);
  if (p.ro) p.ro.disconnect();
  if (restoreFocus) { const t = (p.anchor && focusables(p.anchor)[0]) || p.prev; if (t && t.isConnected) t.focus(); }
  p.dotnet.invokeMethodAsync('NotifyClose').catch(() => { });
}

export function showPopup(key, el, anchor, opts, dotnet) {
  if (!el) return;
  hidePopup(key);
  const p = { key, el, anchor, opts: opts || {}, dotnet, prev: document.activeElement };
  popups.push(p);
  place(p);
  if (window.ResizeObserver) { p.ro = new ResizeObserver(() => place(p)); p.ro.observe(el); }
  if (p.opts.autoFocus) requestAnimationFrame(() => {
    const t = el.querySelector('[data-az-autofocus]') || focusables(el)[0];
    if (t) t.focus({ preventScroll: true });
  });
}

export function hidePopup(key) {
  const i = popups.findIndex(p => p.key === key);
  if (i < 0) return;
  const p = popups[i];
  popups.splice(i, 1);
  if (p.ro) p.ro.disconnect();
  const active = document.activeElement;
  if (!active || active === document.body || p.el.contains(active)) {
    const t = (p.anchor && p.anchor.isConnected && focusables(p.anchor)[0]) || p.prev;
    if (t && t.isConnected) t.focus({ preventScroll: true });
  }
}

export function updatePopup(key, opts) {
  const p = popups.find(q => q.key === key);
  if (p) { Object.assign(p.opts, opts || {}); place(p); }
}

document.addEventListener('pointerdown', e => {
  for (const p of [...popups]) {
    if (p.opts.closeOnOutside === false) continue;
    if (p.el.contains(e.target) || (p.anchor && p.anchor.contains(e.target))) continue;
    closePopup(p, false);
  }
}, true);

window.addEventListener('keydown', e => {
  if (e.key !== 'Escape' || !popups.length) return;
  for (let i = popups.length - 1; i >= 0; i--) {
    const p = popups[i];
    if (p.opts.closeOnEsc === false) continue;
    e.stopPropagation(); e.preventDefault();
    closePopup(p, true);
    return;
  }
}, true);

let placeQueued = false;
function replaceAll() {
  if (placeQueued || !popups.length) return;
  placeQueued = true;
  requestAnimationFrame(() => { placeQueued = false; popups.forEach(place); });
}
window.addEventListener('resize', replaceAll);
window.addEventListener('scroll', e => { if (!popups.some(p => p.el.contains(e.target))) replaceAll(); }, true);

// ---------- arrow-key navigation (menus, listboxes, tabs, toolbars, trees) ----------
document.addEventListener('keydown', e => {
  const keys = ['ArrowDown', 'ArrowUp', 'ArrowLeft', 'ArrowRight', 'Home', 'End'];
  if (!keys.includes(e.key) || e.altKey || e.ctrlKey || e.metaKey) return;
  const target = e.target;
  if (!target || !target.closest) return;
  const item = target.closest('[data-az-nav-item]');
  const nav = (item || target).closest('[data-az-nav]');
  if (!nav) return;
  if (!item) {
    // e.g. a filter input at the top of a list: ArrowDown moves into the list
    if (e.key === 'ArrowDown' && target.matches('input')) {
      const first = [...nav.querySelectorAll('[data-az-nav-item]')].find(i => !i.disabled && i.closest('[data-az-nav]') === nav);
      if (first) { e.preventDefault(); first.focus(); }
    }
    return;
  }
  if (target.matches('input:not([type=checkbox]):not([type=radio]),textarea,select')) return;
  const vertical = nav.dataset.azNav !== 'horizontal';
  const sub = nav.hasAttribute('data-az-submenu');
  if (vertical && e.key === 'ArrowRight') {
    if (item.getAttribute('aria-haspopup') === 'menu') {
      e.preventDefault(); item.click();
      let tries = 0;
      const t = setInterval(() => {
        const first = item.parentElement.querySelector('[data-az-submenu] [data-az-nav-item]');
        if (first) { first.focus(); clearInterval(t); } else if (++tries > 20) clearInterval(t);
      }, 30);
    }
    return;
  }
  if (vertical && e.key === 'ArrowLeft') {
    if (sub) { const parent = nav.parentElement.querySelector(':scope > [data-az-nav-item]'); if (parent) { e.preventDefault(); parent.focus(); } }
    return;
  }
  const items = [...nav.querySelectorAll('[data-az-nav-item]')].filter(i => !i.disabled && i.closest('[data-az-nav]') === nav && (i.offsetParent !== null));
  if (!items.length) return;
  const idx = items.indexOf(item);
  let next = idx;
  const prevKey = vertical ? 'ArrowUp' : 'ArrowLeft', nextKey = vertical ? 'ArrowDown' : 'ArrowRight';
  if (e.key === nextKey) next = (idx + 1) % items.length;
  else if (e.key === prevKey) next = (idx - 1 + items.length) % items.length;
  else if (e.key === 'Home') next = 0;
  else if (e.key === 'End') next = items.length - 1;
  else return;
  e.preventDefault();
  items[next].focus();
});

// Firefox needs data on dragstart for HTML drag & drop to begin.
let noDrag = false;
document.addEventListener('pointerdown', e => { noDrag = !!(e.target && e.target.closest && e.target.closest('[data-az-nodrag]')); }, true);
document.addEventListener('pointerup', () => { noDrag = false; }, true);
document.addEventListener('dragstart', e => {
  if (noDrag) { e.preventDefault(); return; }
  if (e.target && e.target.closest && e.target.closest('[data-az-drag]')) {
    try { e.dataTransfer.setData('text/plain', 'az'); e.dataTransfer.effectAllowed = 'move'; } catch { /* ignore */ }
  }
});

// ---------- focus trap ----------
export function trapFocus(key, el) {
  if (!el) return;
  releaseFocus(key, false);
  const prev = document.activeElement;
  const handler = e => {
    if (e.key !== 'Tab') return;
    const f = focusables(el);
    if (!f.length) { e.preventDefault(); return; }
    const first = f[0], last = f[f.length - 1], active = document.activeElement;
    if (e.shiftKey && (active === first || !el.contains(active))) { e.preventDefault(); last.focus(); }
    else if (!e.shiftKey && (active === last || !el.contains(active))) { e.preventDefault(); first.focus(); }
  };
  el.addEventListener('keydown', handler);
  traps.set(key, { el, handler, prev });
  requestAnimationFrame(() => {
    if (el.contains(document.activeElement)) return;
    const t = el.querySelector('[data-az-autofocus]') || focusables(el)[0] || el;
    t.focus({ preventScroll: true });
  });
}
export function releaseFocus(key, restore) {
  const t = traps.get(key);
  if (!t) return;
  t.el.removeEventListener('keydown', t.handler);
  traps.delete(key);
  if (restore !== false && t.prev && t.prev.isConnected) t.prev.focus({ preventScroll: true });
}

// ---------- overflow measurement (command bar, tabs) ----------
export function observeOverflow(key, el, dotnet) {
  if (!el) return;
  unobserve(key);
  let last = -1;
  const calc = () => {
    if (!el.isConnected) return;
    const items = [...el.querySelectorAll(':scope > [data-az-ov]')];
    let reserve = 0;
    el.querySelectorAll(':scope > [data-az-ov-reserve]').forEach(r => reserve += r.offsetWidth);
    const gap = parseFloat(getComputedStyle(el).columnGap) || 0;
    const more = el.querySelector(':scope > [data-az-ov-more]');
    const moreW = (more && more.offsetWidth) || 40;
    const avail = el.clientWidth - reserve;
    const widths = items.map(i => i.offsetWidth + gap);
    const total = widths.reduce((s, w) => s + w, 0);
    let count = items.length;
    if (total > avail + 1) {
      let acc = 0; count = 0;
      for (const w of widths) { if (acc + w > avail - moreW) break; acc += w; count++; }
    }
    if (count !== last) { last = count; dotnet.invokeMethodAsync('SetVisibleCount', count).catch(() => { }); }
  };
  const ro = new ResizeObserver(calc); ro.observe(el);
  const mo = new MutationObserver(calc); mo.observe(el, { childList: true, subtree: true, characterData: true });
  observers.set(key, { disconnect() { ro.disconnect(); mo.disconnect(); } });
  calc();
}
export function observeSize(key, el, dotnet) {
  if (!el) return;
  unobserve(key);
  let timer, last = 0;
  const ro = new ResizeObserver(entries => {
    const w = Math.round(entries[0].contentRect.width);
    if (!w || Math.abs(w - last) < 2) return;
    last = w;
    clearTimeout(timer);
    timer = setTimeout(() => dotnet.invokeMethodAsync('OnResize', w).catch(() => { }), 60);
  });
  ro.observe(el);
  observers.set(key, { disconnect() { ro.disconnect(); clearTimeout(timer); } });
}
export function unobserve(key) {
  const o = observers.get(key);
  if (o) { o.disconnect(); observers.delete(key); }
}

// ---------- pointer drag tracking (column / panel / tile resize) ----------
export function trackDrag(dotnet, opts) {
  const t = opts.target;
  const vertical = opts.prop === 'height';
  const start = t ? (vertical ? t.offsetHeight : t.offsetWidth) : 0;
  let size = start, dx = 0, dy = 0;
  const move = e => {
    dx = e.clientX - opts.startX; dy = e.clientY - opts.startY;
    if (t) {
      size = Math.max(opts.min ?? 40, Math.min(opts.max ?? 100000, start + (opts.sign ?? 1) * (vertical ? dy : dx)));
      t.style[opts.prop] = size + 'px';
      if (opts.prop === 'width') { t.style.minWidth = size + 'px'; t.style.maxWidth = size + 'px'; }
    }
    e.preventDefault();
  };
  const up = () => {
    document.removeEventListener('pointermove', move);
    document.removeEventListener('pointerup', up);
    document.removeEventListener('pointercancel', up);
    document.body.style.cursor = ''; document.body.style.userSelect = '';
    dotnet.invokeMethodAsync(opts.method || 'OnDragEnd', dx, dy, size, opts.token ?? '').catch(() => { });
  };
  document.body.style.cursor = opts.cursor || (vertical ? 'ns-resize' : 'ew-resize');
  document.body.style.userSelect = 'none';
  document.addEventListener('pointermove', move);
  document.addEventListener('pointerup', up);
  document.addEventListener('pointercancel', up);
}
