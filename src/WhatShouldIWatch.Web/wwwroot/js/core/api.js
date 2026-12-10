// All server calls go through here: JSON over AJAX to the same-origin /api proxy.
// Successful calls resolve with the ApiResponse envelope's `data` (and `pagination` when present).
// Failures reject with { status, title, message, errors, traceId } parsed from ProblemDetails.
(function (WSIW) {
  "use strict";
  var BASE = "/api";

  function toError(xhr, textStatus) {
    var body = xhr.responseJSON || {};
    if (xhr.status === 0) {
      return { status: 0, title: "Offline", message: textStatus === "timeout" ? "The request timed out." : "Can't reach the server. Check your connection.", errors: null };
    }
    return {
      status: xhr.status,
      title: body.title || "Error",
      message: body.detail || body.title || "Something went wrong (" + xhr.status + ").",
      errors: body.errors || null,
      traceId: body.traceId || null,
    };
  }

  function request(method, path, data, options) {
    var deferred = $.Deferred();
    var settings = $.extend({
      url: BASE + path,
      method: method,
      dataType: "json",
      timeout: 20000,
      headers: { "X-Requested-With": "XMLHttpRequest" },
    }, options || {});

    if (data !== undefined && method !== "GET") {
      settings.contentType = "application/json";
      settings.data = JSON.stringify(data);
    } else if (data !== undefined) {
      settings.data = data;
    }

    $.ajax(settings)
      .done(function (res) {
        if (res && res.success === false) { deferred.reject({ status: 200, title: "Error", message: res.message || "Request failed." }); return; }
        deferred.resolve(res ? res.data : null, res ? res.pagination : null, res);
      })
      .fail(function (xhr, textStatus) {
        var err = toError(xhr, textStatus);
        if (err.status === 401) $(document).trigger("wsiw:unauthorized", [err]);
        deferred.reject(err);
      });

    return deferred.promise();
  }

  WSIW.core.api = {
    get: function (path, query, options) { return request("GET", path, query, options); },
    post: function (path, body, options) { return request("POST", path, body, options); },
    put: function (path, body, options) { return request("PUT", path, body, options); },
    del: function (path, options) { return request("DELETE", path, undefined, options); },
  };
})(window.WSIW);
