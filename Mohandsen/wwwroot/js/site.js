// Mohandseen site scripts

document.addEventListener("DOMContentLoaded", function () {
    // Mobile admin sidebar toggle
    var toggle = document.querySelector(".admin-toggle");
    var sidebar = document.querySelector(".admin-sidebar");
    if (toggle && sidebar) {
        toggle.addEventListener("click", function () {
            sidebar.classList.toggle("open");
        });
    }

    // Auto-dismiss admin success/error alerts after a few seconds
    document.querySelectorAll(".admin-alert").forEach(function (alert) {
        setTimeout(function () {
            alert.style.transition = "opacity .4s ease";
            alert.style.opacity = "0";
            setTimeout(function () { alert.remove(); }, 400);
        }, 4000);
    });
});
