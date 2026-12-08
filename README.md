# Supervision de CTA

Interface web de supervision d'une **centrale de traitement d'air (CTA) double flux** équipée
d'une roue de récupération, d'une batterie chaude et d'une batterie froide.

ASP.NET Core 10 · Razor Pages · SignalR · EF Core (SQLite) · NUnit

![Synoptique](docs/synoptique.png)

## Fonctionnalités

| Page | Contenu |
|---|---|
| **Synoptique** | Schéma animé de la CTA mis à jour en temps réel (roue et ventilateurs qui tournent, batteries colorées selon l'ouverture des vannes), indicateurs clés, alarmes en cours |
| **Commandes** | Mode (Arrêt / Confort / Réduit), consigne de soufflage, consigne de CO₂, avec validation côté serveur et journal des modifications |
| **Alarmes** | Alarmes en cours et historique, acquittement |
| **Historique** | Courbes de tous les points sur 15 min à 7 jours |
| **Simulation** | Température extérieure imposée et injection de pannes (filtre encrassé, courroie de roue cassée, panne ventilateur, alarme incendie) |

Aucune CTA réelle n'est nécessaire : un **automate simulé** tourne en tâche de fond, avec sa propre
régulation (PI sur la température de soufflage, séquence roue → batterie, débit piloté par le CO₂,
protection antigel) et un modèle physique simplifié.

## Démarrer

Prérequis : SDK .NET 10.

```bash
dotnet run --project src/CtaSupervision.Web
```

Puis ouvrir l'URL affichée (par défaut http://localhost:5209). La base SQLite `cta-supervision.db`
est créée automatiquement au premier lancement.

```bash
dotnet test
```

## Architecture

```
src/
├── CtaSupervision.Domain          Règles métier pures, sans dépendance
│   ├── Points/                    Catalogue des points, validation des consignes
│   ├── Plant/                     État immuable de la CTA
│   ├── Alarms/                    Conditions composables, catalogue, évaluateur temporisé
│   └── Kpis/                      Rendement de la roue (EN 308), puissance récupérée
├── CtaSupervision.Application     Cas d'utilisation et ports (interfaces)
│   ├── Abstractions/              IPlantDriver, dépôts, notification temps réel…
│   ├── Monitoring/                Cycle de supervision (PlantMonitor) et ses étapes
│   ├── Setpoints/ Alarms/ History/
├── CtaSupervision.Infrastructure  Adaptateurs
│   ├── Simulation/                Automate simulé (régulation + physique)
│   └── Persistence/               EF Core : historique, alarmes, journal d'audit
└── CtaSupervision.Web             Razor Pages, hub SignalR, tâche de fond, API d'historique
tests/
└── CtaSupervision.Tests           Domaine, simulateur, services, dépôts SQLite
```

Les dépendances vont vers l'intérieur : le domaine ne connaît rien ; l'application ne connaît que le
domaine et définit des interfaces ; l'infrastructure et le web les implémentent (inversion des
dépendances).

### Principe clé : superviser, pas réguler

La régulation et les sécurités tournent **dans l'automate** (ici simulé). La supervision lit, affiche,
historise, alerte et écrit des consignes. Si le site web s'arrête, la CTA continue de fonctionner.

### Un cycle de supervision (toutes les 2 s)

1. `PlantStateReader` lit l'automate via `IPlantDriver` et ajoute les valeurs calculées. En cas
   d'échec, le dernier état est conservé et marqué **périmé** (affiché en gris).
2. `AlarmProcessor` évalue les alarmes (avec temporisation anti-rebond) et enregistre leurs transitions.
3. `HistoryRecorder` historise les valeurs toutes les 10 s.
4. L'état est mémorisé puis diffusé aux navigateurs par SignalR.

### Points d'extension

- **Brancher une vraie CTA** : implémenter `IPlantDriver` (Modbus TCP, BACnet/IP…) et l'enregistrer
  dans `InfrastructureServiceCollectionExtensions` selon `Plant:Driver`.
- **Ajouter un point** : une ligne dans `DefaultPointCatalog`. Il apparaît automatiquement dans
  l'historique, et dans les commandes s'il s'agit d'une consigne.
- **Ajouter une alarme** : une ligne dans `DefaultAlarmCatalog`, en combinant les conditions existantes.
- **Ajouter un indicateur** : une classe `IComputedPoint` enregistrée dans l'injection de dépendances.

## Configuration (`appsettings.json`)

| Section | Rôle |
|---|---|
| `ConnectionStrings:Supervision` | Chaîne de connexion de la base |
| `Database:Provider` | `Sqlite` |
| `Plant:Driver` | `Simulation` |
| `Monitoring` | Intervalles de lecture et d'historisation |
| `Simulation` | Météo, débit nominal, rendement de la roue, horaires d'occupation |

## Pistes d'évolution

- Authentification et rôles (ASP.NET Core Identity) : lecteur, exploitant, administrateur.
- Passage à SQL Server : ajouter le paquet `Microsoft.EntityFrameworkCore.SqlServer`, une valeur
  `SqlServer` dans `DatabaseProvider` et le `UseSqlServer` correspondant.
- Migrations EF Core à la place de `EnsureCreated`.
- Planning horaire (occupation, jours fériés), purge de l'historique, notifications par e-mail.
- Humidité : roue enthalpique, déshumidification et post-chauffe.
