// Optional: include in <head> (before the stylesheet paints) to apply the stored theme without a flash.
(function () {
  try {
    var t = localStorage.getItem('az-theme');
    if (t && t !== 'system') document.documentElement.setAttribute('data-az-theme', t);
  } catch (e) { /* ignore */ }
})();
