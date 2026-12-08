using CtaSupervision.Application.Models;

namespace CtaSupervision.Web.ViewModels;

/// <summary>Modèle du tableau d'alarmes, réutilisé pour les alarmes actives et l'historique.</summary>
public sealed record AlarmTableModel(IReadOnlyList<AlarmEvent> Alarms, string EmptyMessage, bool CanAcknowledge);
