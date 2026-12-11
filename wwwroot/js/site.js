document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".side-link").forEach(link => {
        if (link.href && location.pathname.toLowerCase() === new URL(link.href).pathname.toLowerCase()) link.classList.add("active");
    });
});