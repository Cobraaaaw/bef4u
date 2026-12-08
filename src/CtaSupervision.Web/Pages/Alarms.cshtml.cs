using CtaSupervision.Application.Abstractions;
using CtaSupervision.Application.Alarms;
using CtaSupervision.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace CtaSupervision.Web.Pages;

public sealed class AlarmsModel(IAlarmService alarmService, IPlantSnapshotStore store) : SupervisionPageModel
{
    private const int HistoryCount = 50;

    public IReadOnlyList<AlarmEvent> ActiveAlarms { get; private set; } = [];

    public IReadOnlyList<AlarmEvent> History { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ActiveAlarms = store.Current.ActiveAlarms;
        History = await alarmService.GetHistoryAsync(HistoryCount, cancellationToken);
    }

    public async Task<IActionResult> OnPostAcknowledgeAsync(long id, CancellationToken cancellationToken)
    {
        var result = await alarmService.AcknowledgeAsync(id, cancellationToken);
        return RedirectWithStatus(result, "Alarme acquittée.");
    }
}
