// Réglages communs à tous les graphiques de l'application.
(() => {
    "use strict";

    Chart.defaults.animation = false;
    Chart.defaults.maintainAspectRatio = false;
    Chart.defaults.font.family = "system-ui, sans-serif";
    Chart.defaults.color = "#5f6368";

    window.ctaCharts = Object.freeze({
        primaryColor: "#185fa5",
    });
})();
