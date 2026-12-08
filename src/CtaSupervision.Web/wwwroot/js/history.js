// Courbe historique d'un point, rafraîchie périodiquement.
(() => {
    "use strict";

    const REFRESH_MILLISECONDS = 10_000;

    const pointSelect = document.getElementById("history-point");
    const periodSelect = document.getElementById("history-period");
    const status = document.getElementById("history-status");

    const chart = new Chart(document.getElementById("history-chart"), {
        type: "line",
        data: { labels: [], datasets: [{ label: "", data: [], borderColor: "#185fa5", borderWidth: 2, pointRadius: 0, tension: 0.2 }] },
        options: {
            animation: false,
            maintainAspectRatio: false,
            interaction: { mode: "index", intersect: false },
            scales: { x: { ticks: { maxTicksLimit: 8 } } },
            plugins: { legend: { display: true } },
        },
    });

    async function refresh() {
        const option = pointSelect.selectedOptions[0];
        const unit = option.dataset.unit;
        const url = `/api/history/${encodeURIComponent(pointSelect.value)}?minutes=${periodSelect.value}`;

        try {
            const response = await fetch(url);
            if (!response.ok) {
                throw new Error(`HTTP ${response.status}`);
            }
            const series = await response.json();

            chart.data.labels = series.map(point => point.time);
            chart.data.datasets[0].data = series.map(point => point.value);
            chart.data.datasets[0].label = unit ? `${option.text} (${unit})` : option.text;
            chart.update();

            status.textContent = series.length === 0
                ? "Pas encore de données sur cette période : l'historique est enregistré toutes les 10 secondes."
                : `${series.length} valeurs.`;
        } catch (error) {
            status.textContent = `Impossible de charger l'historique (${error.message}).`;
        }
    }

    pointSelect.addEventListener("change", refresh);
    periodSelect.addEventListener("change", refresh);
    refresh();
    setInterval(refresh, REFRESH_MILLISECONDS);
})();
