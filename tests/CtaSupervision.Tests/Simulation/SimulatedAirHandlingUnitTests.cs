using CtaSupervision.Domain.Points;
using CtaSupervision.Infrastructure.Simulation;

namespace CtaSupervision.Tests.Simulation;

[TestFixture]
public sealed class SimulatedAirHandlingUnitTests
{
    private static readonly DateTimeOffset WinterMorning = new(2026, 12, 8, 10, 0, 0, TimeSpan.FromHours(1));

    private static SimulatedAirHandlingUnit CreateUnit(double outdoorTemperature = 0)
    {
        var unit = new SimulatedAirHandlingUnit(new SimulationOptions());
        unit.OutdoorTemperatureOverride = outdoorTemperature;
        return unit;
    }

    private static IReadOnlyDictionary<string, double> RunFor(SimulatedAirHandlingUnit unit, TimeSpan duration)
    {
        for (var elapsed = TimeSpan.Zero; elapsed <= duration; elapsed += TimeSpan.FromSeconds(1))
        {
            unit.Step(WinterMorning + elapsed);
        }

        return unit.Read();
    }

    [Test]
    public void En_hiver_la_temperature_de_soufflage_rejoint_la_consigne()
    {
        var readings = RunFor(CreateUnit(), TimeSpan.FromMinutes(10));

        Assert.That(readings[PointIds.SupplyTemperature], Is.EqualTo(19).Within(0.5));
    }

    [Test]
    public void En_hiver_la_roue_tourne_a_fond_avant_d_ouvrir_la_vanne_chaude()
    {
        var readings = RunFor(CreateUnit(outdoorTemperature: -5), TimeSpan.FromMinutes(10));

        Assert.Multiple(() =>
        {
            Assert.That(readings[PointIds.WheelSpeed], Is.EqualTo(100));
            Assert.That(readings[PointIds.HeatingValve], Is.GreaterThan(0));
            Assert.That(readings[PointIds.AfterWheelTemperature], Is.GreaterThan(10));
        });
    }

    [Test]
    public void Courroie_cassee_la_roue_ne_recupere_plus_rien()
    {
        var unit = CreateUnit();
        unit.SetFault(SimulationFaults.WheelBeltBroken, active: true);

        var readings = RunFor(unit, TimeSpan.FromMinutes(5));

        Assert.That(readings[PointIds.AfterWheelTemperature], Is.EqualTo(0).Within(0.1));
    }

    [Test]
    public void Alarme_incendie_arrete_la_cta()
    {
        var unit = CreateUnit();
        unit.SetFault(SimulationFaults.FireAlarm, active: true);

        var readings = RunFor(unit, TimeSpan.FromSeconds(10));

        Assert.Multiple(() =>
        {
            Assert.That(readings[PointIds.PlantRunning], Is.Zero);
            Assert.That(readings[PointIds.SupplyFanSpeed], Is.Zero);
            Assert.That(readings[PointIds.FireAlarm], Is.EqualTo(1));
        });
    }

    [Test]
    public void A_l_arret_par_grand_froid_la_vanne_chaude_reste_ouverte_contre_le_gel()
    {
        var unit = CreateUnit(outdoorTemperature: -8);
        unit.Write(PointIds.OperatingMode, (int)OperatingMode.Off);

        var readings = RunFor(unit, TimeSpan.FromSeconds(10));

        Assert.That(readings[PointIds.HeatingValve], Is.EqualTo(AirHandlingUnitController.FrostProtectionValveOpening));
    }

    [Test]
    public void En_mode_reduit_le_debit_est_plafonne()
    {
        var unit = CreateUnit();
        unit.Write(PointIds.OperatingMode, (int)OperatingMode.Economy);
        unit.Write(PointIds.Co2Setpoint, 600);

        var readings = RunFor(unit, TimeSpan.FromMinutes(10));

        Assert.That(readings[PointIds.SupplyFanSpeed], Is.LessThanOrEqualTo(AirHandlingUnitController.EconomyFanLimit));
    }

    [Test]
    public void Ecrire_un_point_non_inscriptible_est_refuse()
    {
        var unit = CreateUnit();

        Assert.Throws<ArgumentException>(() => unit.Write(PointIds.SupplyTemperature, 30));
    }
}
