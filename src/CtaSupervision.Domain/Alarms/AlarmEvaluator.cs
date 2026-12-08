using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Domain.Alarms;

/// <summary>
/// Évalue les alarmes à chaque nouvel état et produit leurs transitions,
/// en appliquant la temporisation propre à chaque alarme.
/// </summary>
/// <remarks>Instance avec état : une seule instance doit suivre une installation.</remarks>
public sealed class AlarmEvaluator(IAlarmCatalog catalog)
{
    private readonly Dictionary<string, DateTimeOffset> _pendingSince = new(StringComparer.Ordinal);
    private readonly HashSet<string> _active = new(StringComparer.Ordinal);
    private readonly Lock _sync = new();

    public IReadOnlyList<AlarmTransition> Evaluate(PlantState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        // Des valeurs périmées ne doivent ni déclencher ni acquitter d'alarme.
        if (!state.IsCommunicationOk)
        {
            return [];
        }

        lock (_sync)
        {
            return catalog.All
                .Select(alarm => EvaluateOne(alarm, state))
                .OfType<AlarmTransition>()
                .ToList();
        }
    }

    private AlarmTransition? EvaluateOne(AlarmDefinition alarm, PlantState state)
    {
        var now = state.Timestamp;

        if (!alarm.Condition.IsMet(state))
        {
            _pendingSince.Remove(alarm.Code);
            return _active.Remove(alarm.Code)
                ? new AlarmTransition(alarm, AlarmTransitionKind.Cleared, now)
                : null;
        }

        if (_active.Contains(alarm.Code))
        {
            return null;
        }

        var since = _pendingSince.TryGetValue(alarm.Code, out var pending) ? pending : now;
        _pendingSince[alarm.Code] = since;

        if (now - since < alarm.Delay)
        {
            return null;
        }

        _pendingSince.Remove(alarm.Code);
        _active.Add(alarm.Code);
        return new AlarmTransition(alarm, AlarmTransitionKind.Raised, now);
    }
}
