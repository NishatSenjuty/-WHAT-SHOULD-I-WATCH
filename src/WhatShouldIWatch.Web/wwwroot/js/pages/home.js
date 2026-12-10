// Home (Phase 1): confirms the full stack works end to end.
// Health comes from /api/health; languages and genres come from SQL Server via /api/lookups.
// Phase 3 replaces this with the featured banner and TMDB carousels.
(function (WSIW) {
  "use strict";
  var api = WSIW.core.api;
  var states = WSIW.components.states;
  var esc = states.esc;

  var LABEL = { ok: "Connected", down: "Unavailable", not_configured: "Not configured" };
  var HINT = {
    database: { down: "Check ConnectionStrings:Default and that SQL Server is running." },
    tmdb: {
      not_configured: "Add your TMDB Read Access Token with dotnet user-secrets (see README).",
      down: "TMDB rejected the token or is unreachable.",
    },
  };

  function statusRow(name, key, value) {
    var hint = (HINT[key] && HINT[key][value]) || "";
    return '<li class="status-row"><div><div class="fw-semibold">' + esc(name) + "</div>" +
      (hint ? '<div class="small text-muted-2">' + esc(hint) + "</div>" : "") + "</div>" +
      '<span class="status-pill ' + esc(value) + '">' + esc(LABEL[value] || value) + "</span></li>";
  }

  function loadHealth() {
    var $box = $("#health").html(states.skeletonLines(3));
    api.get("/health").done(function (h) {
      $box.html('<ul class="status-list">' +
        statusRow("API", "api", "ok") +
        statusRow("SQL Server", "database", h.database) +
        statusRow("TMDB", "tmdb", h.tmdb) + "</ul>" +
        '<p class="small text-muted-2 mt-3 mb-0">Checked ' + esc(new Date(h.checkedAtUtc).toLocaleTimeString()) + "</p>");
    }).fail(function (err) { states.error($box, err, loadHealth); });
  }

  function loadLookups() {
    var $langs = $("#languages").html(states.skeletonChips(10));
    var $genres = $("#genres").html(states.skeletonChips(12));
    api.get("/lookups").done(function (data) {
      if (!data.languages.length) {
        $langs.html(states.empty({ icon: "fa-language", title: "No languages yet", message: "Run the database migration to seed reference data." }));
      } else {
        $langs.html('<div class="chip-grid">' + data.languages.map(function (l) {
          var native = l.nativeName && l.nativeName !== l.englishName ? ' <span class="chip-native">' + esc(l.nativeName) + "</span>" : "";
          return '<span class="chip">' + esc(l.englishName) + native + "</span>";
        }).join("") + "</div>");
      }
      if (!data.genres.length) {
        $genres.html(states.empty({ icon: "fa-masks-theater", title: "No genres yet", message: "Run the database migration to seed reference data." }));
      } else {
        $genres.html('<div class="chip-grid">' + data.genres.map(function (g) {
          return '<span class="chip">' + esc(g.name) + "</span>";
        }).join("") + "</div>");
      }
    }).fail(function (err) {
      states.error($langs, err, loadLookups);
      $genres.empty();
    });
  }

  $(function () {
    loadHealth();
    loadLookups();
    $("#refresh-health").on("click", loadHealth);
  });
})(window.WSIW);
