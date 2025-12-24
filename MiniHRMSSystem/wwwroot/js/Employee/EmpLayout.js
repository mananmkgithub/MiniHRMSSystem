document.addEventListener("DOMContentLoaded", () => {

    const menuBtn = document.getElementById("menuToggle");
    const sidebar = document.getElementById("sidebarMenu");

    // toggle sidebar
    menuBtn?.addEventListener("click", () => {
        sidebar.classList.toggle("open");
    });

    // close when clicking outside
    document.addEventListener("click", (e) => {
        if (window.innerWidth > 992) return;

        if (!sidebar.contains(e.target) && !menuBtn.contains(e.target)) {
            sidebar.classList.remove("open");
        }
    });
});
//Submenu
document.querySelectorAll(".menu-toggle").forEach(btn => {
    btn.addEventListener("click", () => {
        btn.classList.toggle("open");
        let submenu = btn.nextElementSibling;

        if (submenu.style.maxHeight) {
            submenu.style.maxHeight = null;
        } else {
            submenu.style.maxHeight = submenu.scrollHeight + "px";
        }
    });
});

