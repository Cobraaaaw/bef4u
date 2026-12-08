# Supervision de CTA

[![CI](https://github.com/Cobraaaaw/bef4u/actions/workflows/ci.yml/badge.svg)](https://github.com/Cobraaaaw/bef4u/actions/workflows/ci.yml)

Interface web de supervision d'une **centrale de traitement d'air (CTA) double flux** équipée
d'une roue de récupération, d'une batterie chaude et d'une batterie froide.

ASP.NET Core 10 · Razor Pages · SignalR · EF Core (SQLite, migrations) · NUnit · Modbus TCP

![Synoptique](docs/synoptique.png)

## Fonctionnalités

| Page | Contenu | Accès |
|---|---|---|
| **Synoptique** | Schéma animé en temps réel (roue et ventilateurs qui tournent, batteries colorées selon l'ouverture des vannes), indicateurs clés, alarmes en cours | Tous |
| **Commandes** | Mode (Arrêt / Confort / Réduit), consignes de soufflage et de CO₂, validées côté serveur, journal des modifications | Lecture : tous · Modification : exploitant |
| **Alarmes** | Alarmes en cours et historique, acquittement | Lecture : tous · Acquittement : exploitant |
| **Planning** | Plages horaires hebdomadaires appliquées automatiquement, avec respect des dérogations manuelles | Lecture : tous · Modification : exploitant |
| **Historique** | Courbes de tous les points sur 15 min à 7 jours | Tous |
| **Énergie** | Énergie récupérée par la roue jour par jour (kWh) | Tous |
| **Utilisateurs** | Création et suppression de comptes | Administrateur |
| **Simulation** | Météo imposée et injection de pannes (filtre encrassé, courroie de roue cassée, panne ventilateur, alarme incendie) | Administrateur |

Sans CTA réelle, un **automate simulé** tourne en tâche de fond, avec sa propre régulation
(PI sur la température de soufflage, séquence roue → batterie, débit piloté par le CO₂, protection
antigel) et un modèle physique simplifié. Pour une vraie CTA, un **pilote Modbus TCP** est fourni.

## Démarrer

Prérequis : SDK .NET 10.

```bash
dotnet run --project src/CtaSupervision.Web
dotnet test
```

La base SQLite `cta-supervision.db` est créée par les migrations au premier lancement.

Comptes de démonstration (environnement *Development* uniquement, `appsettings.Development.json`) :

| Identifiant | Mot de passe | Rôle |
|---|---|---|
| `admin` | `Admin-CTA-2026` | Administrateur |
| `exploitant` | `Exploit-CTA-2026` | Exploitant |
| `lecteur` | `Lecteur-CTA-2026` | Lecteur |

## Architecture

```
src/
├── CtaSupervision.Domain          Règles métier pures, sans aucune dépendance
│   ├── Points/                    Catalogue des points, validation des consignes
│   ├── Plant/                     État immuable de la CTA
│   ├── Alarms/                    Conditions composables, catalogue, évaluateur temporisé
│   ├── Kpis/                      Rendement de la roue (EN 308), puissance, intégration en énergie
│   └── Scheduling/                Planning hebdomadaire
├── CtaSupervision.Application     Cas d'utilisation et ports (interfaces)
│   ├── Abstractions/              IPlantDriver, dépôts, notification temps réel, hachage…
│   ├── Monitoring/                Cycle de supervision (PlantMonitor) et ses étapes
│   ├── Setpoints/ Alarms/ History/ Energy/ Scheduling/ Security/
├── CtaSupervision.Infrastructure  Adaptateurs
│   ├── Simulation/                Automate simulé (régulation + physique)
│   ├── Modbus/                    Client Modbus TCP et pilote d'automate réel
│   ├── Persistence/               EF Core : dépôts, configurations, migrations
│   └── Security/                  Hachage des mots de passe, comptes de démarrage
└── CtaSupervision.Web             Razor Pages, hub SignalR, tâches de fond, API d'historique
tests/
└── CtaSupervision.Tests           Domaine, simulateur, services, dépôts SQLite, Modbus de bout en bout
```

Les dépendances vont vers l'intérieur : le domaine ne connaît rien ; l'application ne connaît que le
domaine et définit des interfaces ; l'infrastructure et le web les implémentent (inversion des
dépendances). Le web est le seul endroit qui assemble le tout (`Composition/`).

### Principe clé : superviser, pas réguler

La régulation et les sécurités tournent **dans l'automate**. La supervision lit, affiche, historise,
alerte et écrit des consignes. Si le site web s'arrête, la CTA continue de fonctionner.

### Un cycle de supervision (toutes les 2 s)

1. `PlantStateReader` lit l'automate via `IPlantDriver` et ajoute les valeurs calculées. En cas
   d'échec, le dernier état est conservé et marqué **périmé** (affiché en gris).
2. `AlarmProcessor` évalue les alarmes (temporisation anti-rebond) et enregistre leurs transitions.
3. `HistoryRecorder` historise les valeurs toutes les 10 s.
4. L'état est mémorisé puis diffusé aux navigateurs par SignalR.

Les tâches de fond (supervision, planning, purge de l'historique) héritent de `PeriodicScopedWorker`,
qui gère la minuterie, une portée d'injection de dépendances par passage et la journalisation des
erreurs.

### Choix techniques

- **Authentification par cookie** et `PasswordHasher` d'ASP.NET Core (PBKDF2), plutôt qu'ASP.NET
  Core Identity complet : trois rôles fixes ne justifient pas le schéma et l'interface d'Identity.
  Toute page exige une connexion (politique par défaut) ; chaque action est vérifiée côté serveur.
- **Planning déclenché sur front** : le mode n'est appliqué qu'au changement de plage. Une dérogation
  manuelle reste donc en vigueur jusqu'à la plage suivante, comme sur une GTB classique.
- **Client Modbus maison** (fonctions 0x03 et 0x06), sans dépendance externe,
  testé de bout en bout contre un faux automate TCP.
- **Formatage unique côté serveur** : le hub SignalR envoie les valeurs brutes (animations) et les
  valeurs formatées (affichage), pour n'avoir qu'une seule logique de formatage.

### Points d'extension

- **Ajouter un point** : une ligne dans `DefaultPointCatalog`. Il apparaît automatiquement dans
  l'historique, et dans les commandes s'il s'agit d'une consigne.
- **Ajouter une alarme** : une ligne dans `DefaultAlarmCatalog`, en combinant les conditions existantes.
- **Ajouter un indicateur** : une classe `IComputedPoint` enregistrée dans l'injection de dépendances.
- **Autre protocole** (BACnet…) : une implémentation de `IPlantDriver` et une valeur de `Plant:Driver`.

## Brancher une vraie CTA (Modbus TCP)

Dans `appsettings.json` : `"Plant": { "Driver": "Modbus" }`, puis renseigner la section `Modbus`
(adresse IP, port, identifiant d'esclave) et la table des registres de l'automate. Chaque registre de
maintien 16 bits est associé à un point, avec une échelle (`Scale: 10` pour une résolution de 0,1) et
un signe éventuel (`IsSigned`). Seuls les registres `Writable` peuvent recevoir des consignes. La
section fournie est un **exemple** à adapter à la table d'échange de l'automate.

## Configuration (`appsettings.json`)

| Section | Rôle |
|---|---|
| `ConnectionStrings:Supervision` | Chaîne de connexion de la base |
| `Database:Provider` | `Sqlite` |
| `Plant:Driver` | `Simulation` ou `Modbus` |
| `Modbus` | Connexion et table des registres de l'automate |
| `Monitoring` | Intervalles de lecture, d'historisation, de planning ; rétention de l'historique |
| `Simulation` | Météo, débit nominal, rendement de la roue, horaires d'occupation |
| `Authentication:SeedUsers` | Comptes créés au démarrage s'ils n'existent pas |

## Migrations

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add <Nom> --project src/CtaSupervision.Infrastructure \
  --startup-project src/CtaSupervision.Web --output-dir Persistence/Migrations
```

Les migrations sont appliquées automatiquement au démarrage. Un test échoue si le modèle a changé
sans migration.

## Pistes d'évolution

- SQL Server : ajouter le paquet `Microsoft.EntityFrameworkCore.SqlServer`, une valeur `SqlServer`
  dans `DatabaseProvider` et une migration dédiée (les migrations actuelles sont générées pour SQLite).
- Humidité : roue enthalpique, déshumidification et post-chauffe.
- Notifications des alarmes critiques par e-mail, jours fériés dans le planning.
- Pilote BACnet/IP.
