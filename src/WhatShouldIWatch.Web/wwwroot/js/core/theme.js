// Theme preference: "dark" (default), "light" or "system". Saved locally now; synced to the profile in Phase 5.
(function (WSIW) {
  "use strict";
  var KEY = "wsiw.theme";
  var media = window.matchMedia ? window.matchMedia("(prefers-color-scheme: light)") : null;

  function get() {
    try { return localStorage.getItem(KEY) || "dark"; } catch (e) { return "dark"; }
  }

  function resolve(pref) {
    if (pref === "system") return media && media.matches ? "light" : "dark";
    return pref === "light" ? "light" : "dark";
  }

  function apply(pref) {
    document.documentElement.setAttribute("data-theme", resolve(pref));
    $(document).trigger("wsiw:theme", [pref]);
  }

  function set(pref) {
    try { localStorage.setItem(KEY, pref); } catch (e) { /* ignore */ }
    apply(pref);
  }

  // Cycles dark -> light -> system.
  function cycle() {
    var order = ["dark", "light", "system"];
    var next = order[(order.indexOf(get()) + 1) % order.length];
    set(next);
    return next;
  }

  if (media && media.addEventListener) {
    media.addEventListener("change", function () { if (get() === "system") apply("system"); });
  }

  WSIW.core.theme = { get: get, set: set, cycle: cycle };
})(window.WSIW);
