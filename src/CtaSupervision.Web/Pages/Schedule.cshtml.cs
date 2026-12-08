using CtaSupervision.Application.Scheduling;
using CtaSupervision.Domain.Points;
using CtaSupervision.Domain.Scheduling;
using CtaSupervision.Web.Formatting;
using CtaSupervision.Web.Security;
using Microsoft.AspNetCore.Mvc;

namespace CtaSupervision.Web.Pages;

public sealed class ScheduleModel(
    IScheduleService scheduleService,
    IPointCatalog catalog,
    PointValueFormatter formatter,
    TimeProvider timeProvider) : SupervisionPageModel
{
    public sealed class NewSlotInput
    {
        public DayOfWeek Day { get; set; } = DayOfWeek.Monday;

        public TimeOnly Start { get; set; } = new(7, 0);

        public TimeOnly End { get; set; } = new(19, 0);

        public OperatingMode Mode { get; set; } = OperatingMode.Comfort;
    }

    public WeeklySchedule Schedule { get; private set; } = new([], OperatingMode.Economy);

    public ScheduleSettings Settings { get; private set; } = ScheduleSettings.Default;

    public OperatingMode RequestedNow { get; private set; }

    [BindProperty]
    public NewSlotInput NewSlot { get; set; } = new();

    /// <summary>Modes proposés, avec leurs libellés issus du catalogue des points.</summary>
    public IReadOnlyDictionary<int, string> ModeOptions => catalog.Find(PointIds.OperatingMode)!.Options;

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Settings = await scheduleService.GetSettingsAsync(cancellationToken);
        Schedule = await scheduleService.GetScheduleAsync(cancellationToken);
        RequestedNow = Schedule.ModeAt(timeProvider.GetLocalNow().DateTime);
    }

    public IEnumerable<ScheduleSlot> SlotsOf(DayOfWeek day) => Schedule.Slots.Where(slot => slot.Day == day);

    public string FormatMode(OperatingMode mode) => formatter.Format(PointIds.OperatingMode, (int)mode);

    public Task<IActionResult> OnPostAddAsync(CancellationToken cancellationToken) =>
        ExecuteAuthorizedAsync(
            Policies.CanOperate,
            () => scheduleService.AddSlotAsync(new ScheduleSlot(0, NewSlot.Day, NewSlot.Start, NewSlot.End, NewSlot.Mode), cancellationToken),
            "Plage ajoutée.");

    public Task<IActionResult> OnPostDeleteAsync(long id, CancellationToken cancellationToken) =>
        ExecuteAuthorizedAsync(
            Policies.CanOperate,
            () => scheduleService.DeleteSlotAsync(id, cancellationToken),
            "Plage supprimée.");

    public Task<IActionResult> OnPostSettingsAsync(bool isEnabled, OperatingMode unoccupiedMode, CancellationToken cancellationToken) =>
        ExecuteAuthorizedAsync(
            Policies.CanOperate,
            () => scheduleService.SaveSettingsAsync(new ScheduleSettings(isEnabled, unoccupiedMode), cancellationToken),
            isEnabled ? "Planning activé." : "Planning désactivé.");
}
