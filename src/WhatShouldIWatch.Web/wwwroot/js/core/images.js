// Builds TMDB image URLs from paths returned by the API. Falls back to local placeholders.
(function (WSIW) {
  "use strict";
  var BASE = "https://image.tmdb.org/t/p/";
  var FALLBACK_POSTER = "/img/fallback-poster.svg";
  var FALLBACK_BACKDROP = "/img/fallback-backdrop.svg";

  function url(path, size) { return path ? BASE + (size || "w342") + path : null; }

  WSIW.core.images = {
    poster: function (path, size) { return url(path, size || "w342") || FALLBACK_POSTER; },
    backdrop: function (path, size) { return url(path, size || "w1280") || FALLBACK_BACKDROP; },
    posterSrcset: function (path) {
      if (!path) return "";
      return ["w185 185w", "w342 342w", "w500 500w"].map(function (s) { var p = s.split(" "); return BASE + p[0] + path + " " + p[1]; }).join(", ");
    },
    // Swap broken images for the fallback once.
    bindFallbacks: function ($root) {
      ($root || $(document)).find("img[data-fallback]").off("error.wsiw").on("error.wsiw", function () {
        var fb = $(this).attr("data-fallback");
        if (this.src.indexOf(fb) === -1) this.src = fb;
      });
    },
  };
})(window.WSIW);
