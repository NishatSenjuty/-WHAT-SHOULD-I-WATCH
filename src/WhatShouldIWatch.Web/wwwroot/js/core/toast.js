(function (WSIW) {
  "use strict";

  function stack() {
    var $s = $(".toast-stack");
    if (!$s.length) $s = $('<div class="toast-stack" role="status" aria-live="polite"></div>').appendTo("body");
    return $s;
  }

  // type: "info" | "success" | "error"
  function show(message, type, timeoutMs) {
    var $t = $('<div class="app-toast"></div>').addClass(type || "info").text(message);
    stack().append($t);
    setTimeout(function () { $t.fadeOut(200, function () { $t.remove(); }); }, timeoutMs || 3500);
  }

  WSIW.core.toast = { show: show };
})(window.WSIW);
