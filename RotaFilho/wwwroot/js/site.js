document.addEventListener("DOMContentLoaded", function () {

    function toggleMenu() {

        let sidebar = document.getElementById("sidebar");
        let main = document.getElementById("main");

        sidebar.classList.toggle("hide");
        main.classList.toggle("full");
    }

    function toggleSubmenu(e) {

        e.preventDefault();

        let parent = e.target.closest(".menu-item");

        parent.classList.toggle("open");

    }

    // disponibiliza para o HTML
    window.toggleMenu = toggleMenu;
    window.toggleSubmenu = toggleSubmenu;



});