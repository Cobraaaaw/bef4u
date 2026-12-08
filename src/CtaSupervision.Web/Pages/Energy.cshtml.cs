using CtaSupervision.Application.Energy;
using CtaSupervision.Web.Formatting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CtaSupervision.Web.Pages;

public sealed class EnergyModel(IEnergyReportService energyReportService) : PageModel
{
    public static IReadOnlyList<int> PeriodOptions { get; } = [7, 14, 31];

    [BindProperty(SupportsGet = true)]
    public int Days { get; set; } = 7;

    public IReadOnlyList<DailyEnergy> Report { get; private set; } = [];

    public double Total => Report.Sum(day => day.RecoveredKilowattHours);

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        Report = await energyReportService.GetDailyRecoveredEnergyAsync(Days, cancellationToken);

    public static string FormatEnergy(double kilowattHours) =>
        $"{kilowattHours.ToString("N1", PointValueFormatter.DisplayCulture)} kWh";

    public static string FormatDate(DateOnly day) =>
        $"{PointValueFormatter.FormatDay(day.DayOfWeek)} {day.ToString("dd/MM", PointValueFormatter.DisplayCulture)}";
}
