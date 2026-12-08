using CtaSupervision.Domain.Points;
using CtaSupervision.Domain.Scheduling;

namespace CtaSupervision.Tests.Domain;

[TestFixture]
public sealed class WeeklyScheduleTests
{
    // Le 7 décembre 2026 est un lundi.
    private static readonly DateTime Monday = new(2026, 12, 7);

    private static readonly ScheduleSlot MondayDaytime =
        new(1, DayOfWeek.Monday, new TimeOnly(7, 0), new TimeOnly(19, 0), OperatingMode.Comfort);

    private static WeeklySchedule Schedule(params ScheduleSlot[] slots) => new(slots, OperatingMode.Economy);

    [TestCase(7, 0, OperatingMode.Comfort)]
    [TestCase(12, 30, OperatingMode.Comfort)]
    [TestCase(6, 59, OperatingMode.Economy)]
    [TestCase(19, 0, OperatingMode.Economy)]
    public void ModeAt_retourne_le_mode_de_la_plage_debut_inclus_fin_exclue(int hour, int minute, OperatingMode expected)
    {
        var mode = Schedule(MondayDaytime).ModeAt(Monday.AddHours(hour).AddMinutes(minute));

        Assert.That(mode, Is.EqualTo(expected));
    }

    [Test]
    public void ModeAt_ne_tient_compte_que_des_plages_du_jour()
    {
        var tuesdayNoon = Monday.AddDays(1).AddHours(12);

        Assert.That(Schedule(MondayDaytime).ModeAt(tuesdayNoon), Is.EqualTo(OperatingMode.Economy));
    }

    [Test]
    public void CanAdd_refuse_une_plage_qui_en_chevauche_une_autre()
    {
        var overlapping = MondayDaytime with { Id = 2, Start = new TimeOnly(18, 0), End = new TimeOnly(22, 0) };

        Assert.That(Schedule(MondayDaytime).CanAdd(overlapping).IsSuccess, Is.False);
    }

    [Test]
    public void CanAdd_accepte_une_plage_contigue()
    {
        var evening = MondayDaytime with { Id = 2, Start = new TimeOnly(19, 0), End = new TimeOnly(22, 0) };

        Assert.That(Schedule(MondayDaytime).CanAdd(evening).IsSuccess, Is.True);
    }

    [Test]
    public void CanAdd_refuse_une_plage_dont_la_fin_precede_le_debut()
    {
        var inverted = MondayDaytime with { Start = new TimeOnly(19, 0), End = new TimeOnly(7, 0) };

        Assert.That(Schedule().CanAdd(inverted).IsSuccess, Is.False);
    }

    [Test]
    public void WeekDays_commence_le_lundi()
    {
        Assert.Multiple(() =>
        {
            Assert.That(WeekDays.MondayFirst[0], Is.EqualTo(DayOfWeek.Monday));
            Assert.That(WeekDays.OrderOf(DayOfWeek.Sunday), Is.EqualTo(6));
        });
    }
}
