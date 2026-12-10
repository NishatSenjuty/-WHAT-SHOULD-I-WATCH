// Runs in <head> before the page paints so the saved theme never flashes.
(function () {
  var saved = null;
  try { saved = localStorage.getItem("wsiw.theme"); } catch (e) { /* storage blocked */ }
  var pref = saved || "dark";
  var resolved = pref === "system"
    ? (window.matchMedia && window.matchMedia("(prefers-color-scheme: light)").matches ? "light" : "dark")
    : pref;
  document.documentElement.setAttribute("data-theme", resolved);
})();
