// Builds the shared shell around each page's <main>: desktop sidebar, tablet top nav,
// mobile bottom bar, theme toggle and footer. Navigation is defined once, here.
(function (WSIW) {
  "use strict";

  var NAV = [
    { key: "home", label: "Home", icon: "fa-house", href: "/index.html" },
    { key: "discover", label: "Discover", icon: "fa-compass", href: "/discover.html" },
    { key: "decide", label: "Decide", icon: "fa-wand-magic-sparkles", href: "/decide.html" },
    { key: "library", label: "My Library", short: "Library", icon: "fa-bookmark", href: "/library.html" },
    { key: "stats", label: "Statistics", short: "Stats", icon: "fa-chart-simple", href: "/stats.html" },
    { key: "profile", label: "Profile", icon: "fa-user", href: "/profile.html" },
  ];

  var THEME_ICON = { dark: "fa-moon", light: "fa-sun", system: "fa-circle-half-stroke" };
  var THEME_LABEL = { dark: "Dark theme", light: "Light theme", system: "System theme" };

  function brand() {
    return '<a class="brand" href="/index.html" aria-label="What Should I Watch? home">' +
      '<span class="brand-mark"><i class="fa-solid fa-clapperboard"></i></span><span>What Should I Watch?</span></a>';
  }

  function navLinks(active, cls) {
    return NAV.map(function (n) {
      var isActive = n.key === active;
      return '<li><a class="nav-link-app ' + (cls || "") + (isActive ? " active" : "") + '" href="' + n.href + '"' +
        (isActive ? ' aria-current="page"' : "") + '><i class="fa-solid ' + n.icon + '"></i><span>' + n.label + "</span></a></li>";
    }).join("");
  }

  function themeButton(extraClass) {
    return '<button type="button" class="icon-btn js-theme-toggle ' + (extraClass || "") + '" aria-label="Change theme" title="Change theme">' +
      '<i class="fa-solid fa-moon"></i></button>';
  }

  function render() {
    var active = document.body.getAttribute("data-page") || "";
    var $main = $("main#page").addClass("app-main");
    if (!$main.length) return;

    var sidebar =
      '<aside class="app-sidebar" aria-label="Main navigation">' + brand() +
      '<nav><ul class="nav-list">' + navLinks(active) + "</ul></nav>" +
      '<div class="sidebar-footer"><button type="button" class="nav-link-app border-0 bg-transparent w-100 text-start js-theme-toggle">' +
      '<i class="fa-solid fa-moon"></i><span class="js-theme-label">Dark theme</span></button></div></aside>';

    var topbar =
      '<header class="app-topbar">' + brand() +
      '<nav class="topbar-nav" aria-label="Main navigation"><ul class="nav-list d-flex flex-row">' + navLinks(active) + "</ul></nav>" +
      '<div class="d-flex align-items-center gap-2 ms-auto">' + themeButton("d-lg-none") + "</div></header>";

    var bottombar =
      '<nav class="app-bottombar" aria-label="Main navigation">' + NAV.map(function (n) {
        var isActive = n.key === active;
        return '<a href="' + n.href + '" class="' + (isActive ? "active" : "") + '"' + (isActive ? ' aria-current="page"' : "") +
          '><i class="fa-solid ' + n.icon + '"></i><span>' + (n.short || n.label) + "</span></a>";
      }).join("") + "</nav>";

    var footer =
      '<footer class="app-footer">' +
      '<p class="mb-1">Movie and TV data from <a href="https://www.themoviedb.org" target="_blank" rel="noopener">The Movie Database (TMDB)</a>. ' +
      "This product uses the TMDB API but is not endorsed or certified by TMDB.</p>" +
      "<p class=\"mb-0\">&copy; " + new Date().getFullYear() + " What Should I Watch?</p></footer>";

    $main.wrap('<div class="app-content"></div>');
    $(".app-content").prepend(topbar);
    $main.append(footer);
    $("body").prepend(sidebar).append(bottombar);

    syncThemeControls(WSIW.core.theme.get());
    $(document).on("click", ".js-theme-toggle", function () {
      var next = WSIW.core.theme.cycle();
      WSIW.core.toast.show(THEME_LABEL[next], "info", 1500);
    });
    $(document).on("wsiw:theme", function (_e, pref) { syncThemeControls(pref); });
  }

  function syncThemeControls(pref) {
    $(".js-theme-toggle i").attr("class", "fa-solid " + (THEME_ICON[pref] || THEME_ICON.dark));
    $(".js-theme-label").text(THEME_LABEL[pref] || THEME_LABEL.dark);
  }

  WSIW.core.layout = { render: render, nav: NAV };
  $(render);
})(window.WSIW);
