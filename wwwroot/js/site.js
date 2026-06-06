document.addEventListener('DOMContentLoaded', function () {
    // Auto-hide toast pills after 4 seconds
    document.querySelectorAll('.toast-pill').forEach(function (el) {
        setTimeout(function () {
            el.style.transition = 'opacity .5s';
            el.style.opacity = '0';
            setTimeout(function () { el.remove(); }, 500);
        }, 4000);
    });
});
