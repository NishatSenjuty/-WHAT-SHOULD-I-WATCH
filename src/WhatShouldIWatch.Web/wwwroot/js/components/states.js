// Shared loading, empty and error states so every page handles them the same way.
(function (WSIW) {
  "use strict";

  function esc(s) { return $("<div>").text(s == null ? "" : String(s)).html(); }

  function skeletonLines(count) {
    var html = "";
    for (var i = 0; i < (count || 3); i++) {
      html += '<div class="skeleton skeleton-line" style="width:' + (60 + ((i * 17) % 35)) + '%"></div>';
    }
    return '<div aria-busy="true" aria-label="Loading">' + html + "</div>";
  }

  function skeletonChips(count) {
    var html = "";
    for (var i = 0; i < (count || 8); i++) html += '<span class="skeleton skeleton-chip"></span>';
    return '<div class="chip-grid" aria-busy="true" aria-label="Loading">' + html + "</div>";
  }

  function empty(opts) {
    opts = opts || {};
    return '<div class="state">' +
      '<div class="state-icon"><i class="fa-solid ' + esc(opts.icon || "fa-film") + '"></i></div>' +
      "<h3>" + esc(opts.title || "Nothing here yet") + "</h3>" +
      (opts.message ? "<p>" + esc(opts.message) + "</p>" : "") +
      (opts.actionHref ? '<a class="btn-accent mt-2" href="' + esc(opts.actionHref) + '">' + esc(opts.actionLabel || "Continue") + "</a>" : "") +
      "</div>";
  }

  // Renders an error with a Retry button wired to `onRetry`.
  function error($target, err, onRetry) {
    var $el = $('<div class="state error" role="alert">' +
      '<div class="state-icon"><i class="fa-solid fa-triangle-exclamation"></i></div>' +
      "<h3>" + esc((err && err.title) || "Couldn't load this") + "</h3>" +
      "<p>" + esc((err && err.message) || "Please try again.") + "</p>" +
      (onRetry ? '<button type="button" class="btn-ghost mt-2 js-retry"><i class="fa-solid fa-rotate-right me-2"></i>Retry</button>' : "") +
      "</div>");
    if (onRetry) $el.find(".js-retry").on("click", onRetry);
    $target.empty().append($el);
  }

  WSIW.components.states = { skeletonLines: skeletonLines, skeletonChips: skeletonChips, empty: empty, error: error, esc: esc };
})(window.WSIW);
