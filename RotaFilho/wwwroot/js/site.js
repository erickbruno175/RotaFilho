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


    var map = L.map('map').setView([-6.401, -39.300], 13);

    L.tileLayer(
        'https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}',
        {
            attribution: 'Tiles © Esri',
            maxZoom: 30
        }).addTo(map);

    var marker = L.marker([-6.401, -39.300]).addTo(map);

    marker.bindPopup("Localização atual").openPopup();

});