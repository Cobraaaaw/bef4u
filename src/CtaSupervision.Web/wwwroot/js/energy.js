// Histogramme de l'énergie récupérée par jour. Données fournies par la page (attributs data-*).
(() => {
    "use strict";

    const canvas = document.getElementById("energy-chart");
    const split = value => (value ? value.split("|") : []);

    new Chart(canvas, {
        type: "bar",
        data: {
            labels: split(canvas.dataset.labels),
            datasets: [{
                label: "Énergie récupérée (kWh)",
                data: split(canvas.dataset.values).map(Number),
                backgroundColor: window.ctaCharts.primaryColor,
            }],
        },
        options: { scales: { y: { beginAtZero: true } } },
    });
})();
