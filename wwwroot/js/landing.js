(function () {
  var nav = document.querySelector(".navbar-landing");
  if (!nav) return;

  function onScroll() {
    if (window.scrollY > 24) {
      nav.classList.add("shadow-sm");
    } else {
      nav.classList.remove("shadow-sm");
    }
  }

  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();

  document.querySelectorAll('a[href^="#"]').forEach(function (anchor) {
    anchor.addEventListener("click", function (e) {
      var id = this.getAttribute("href");
      if (!id || id === "#") return;
      var el = document.querySelector(id);
      if (!el) return;
      e.preventDefault();
      var top = el.getBoundingClientRect().top + window.scrollY - (nav.offsetHeight || 72);
      window.scrollTo({ top: top, behavior: "smooth" });
      var collapse = document.querySelector(".navbar-collapse.show");
      if (collapse && typeof bootstrap !== "undefined") {
        var bs = bootstrap.Collapse.getInstance(collapse);
        if (bs) bs.hide();
      }
    });
  });
})();
