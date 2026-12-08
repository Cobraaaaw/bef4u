// Temps réel : reçoit l'état de la CTA via SignalR et met à jour tous les éléments
// marqués par des attributs data-* (data-display, data-level, data-spin…).
// Les autres scripts peuvent écouter l'événement « plant:snapshot ».
(() => {
    "use strict";

    const SPIN_FULL_SPEED_SECONDS = 1.2;

    function renderDisplays(snapshot) {
        document.querySelectorAll("[data-display]").forEach(element => {
            element.textContent = snapshot.display[element.dataset.display] ?? "—";
        });
    }

    function renderLevels(snapshot) {
        document.querySelectorAll("[data-level]").forEach(element => {
            const percent = snapshot.values[element.dataset.level] ?? 0;
            element.style.setProperty("--level", (percent / 100).toFixed(2));
        });
    }

    function renderSpins(snapshot) {
        document.querySelectorAll("[data-spin]").forEach(element => {
            const percent = Math.round((snapshot.values[element.dataset.spin] ?? 0) / 10) * 10;
            if (element.dataset.lastSpeed === String(percent)) {
                return; // Évite de relancer l'animation si la vitesse n'a pas changé.
            }
            element.dataset.lastSpeed = String(percent);
            element.style.animationPlayState = percent > 0 ? "running" : "paused";
            if (percent > 0) {
                element.style.animationDuration = `${(SPIN_FULL_SPEED_SECONDS * 100 / percent).toFixed(2)}s`;
            }
        });
    }

    function setBadge(element, text, cssClass) {
        if (!element) {
            return;
        }
        element.textContent = text;
        element.className = `badge text-decoration-none ${cssClass}`;
    }

    function renderStatus(snapshot) {
        document.body.classList.toggle("stale", !snapshot.communicationOk);
        setBadge(document.querySelector("[data-communication]"),
            snapshot.communicationOk ? "Automate en ligne" : "Communication perdue",
            snapshot.communicationOk ? "text-bg-success" : "text-bg-danger");

        const count = snapshot.alarms.length;
        setBadge(document.querySelector("[data-alarm-count]"),
            `${count} alarme${count > 1 ? "s" : ""}`,
            count > 0 ? "text-bg-danger" : "text-bg-secondary");

        const timestamp = document.querySelector("[data-timestamp]");
        if (timestamp) {
            timestamp.textContent = snapshot.timestamp;
        }
    }

    function renderAlarmList(snapshot) {
        const list = document.querySelector("[data-alarm-list]");
        const template = document.getElementById("alarm-item-template");
        if (!list || !template) {
            return;
        }

        if (snapshot.alarms.length === 0) {
            const empty = document.createElement("li");
            empty.className = "list-group-item text-muted";
            empty.textContent = "Aucune alarme.";
            list.replaceChildren(empty);
            return;
        }

        list.replaceChildren(...snapshot.alarms.map(alarm => {
            const item = template.content.firstElementChild.cloneNode(true);
            const severity = item.querySelector("[data-field=severity]");
            severity.textContent = alarm.severity;
            severity.classList.add(alarm.severityClass);
            item.querySelector("[data-field=label]").textContent = alarm.label;
            item.querySelector("[data-field=raisedAt]").textContent = alarm.raisedAt;
            return item;
        }));
    }

    function render(snapshot) {
        renderDisplays(snapshot);
        renderLevels(snapshot);
        renderSpins(snapshot);
        renderStatus(snapshot);
        renderAlarmList(snapshot);
        document.dispatchEvent(new CustomEvent("plant:snapshot", { detail: snapshot }));
    }

    function showDisconnected() {
        setBadge(document.querySelector("[data-communication]"), "Serveur injoignable", "text-bg-danger");
        document.body.classList.add("stale");
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/plant")
        .withAutomaticReconnect()
        .build();

    connection.on("snapshot", render);
    connection.onreconnecting(showDisconnected);
    connection.onclose(showDisconnected);

    async function start() {
        try {
            await connection.start();
        } catch {
            showDisconnected();
            setTimeout(start, 5000);
        }
    }

    start();
})();
