using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Models;
using CtaSupervision.Domain.Alarms;
using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Application.Alarms;

/// <summary>Évalue les alarmes sur chaque état, enregistre leurs transitions et retourne les alarmes en cours.</summary>
public sealed class AlarmProcessor(AlarmEvaluator evaluator, IAlarmRepository repository)
{
    public async Task<IReadOnlyList<AlarmEvent>> ProcessAsync(PlantState state, CancellationToken cancellationToken)
    {
        var transitions = evaluator.Evaluate(state);
        if (transitions.Count > 0)
        {
            await repository.RecordAsync(transitions, cancellationToken).ConfigureAwait(false);
        }

        return await repository.GetActiveAsync(cancellationToken).ConfigureAwait(false);
    }
}
