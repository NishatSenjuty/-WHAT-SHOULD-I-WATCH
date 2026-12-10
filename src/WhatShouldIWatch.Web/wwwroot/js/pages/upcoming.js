// Sections that arrive in later phases show an honest empty state instead of fake content.
(function (WSIW) {
  "use strict";
  $(function () {
    var $m = $("#upcoming");
    $m.html(WSIW.components.states.empty({
      icon: $m.data("icon"),
      title: $m.data("title"),
      message: $m.data("message"),
      actionHref: "/index.html",
      actionLabel: "Back to Home",
    }));
  });
})(window.WSIW);
