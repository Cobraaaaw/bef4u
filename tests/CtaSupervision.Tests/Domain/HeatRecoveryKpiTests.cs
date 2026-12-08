using CtaSupervision.Domain.Kpis;
using CtaSupervision.Domain.Points;
using CtaSupervision.Tests.TestDoubles;

namespace CtaSupervision.Tests.Domain;

[TestFixture]
public sealed class HeatRecoveryKpiTests
{
    private static PlantStateBuilder WinterState(double wheelSpeed = 100) => new PlantStateBuilder()
        .With(PointIds.OutdoorTemperature, 0)
        .With(PointIds.AfterWheelTemperature, 16)
        .With(PointIds.ReturnTemperature, 21)
        .With(PointIds.WheelSpeed, wheelSpeed)
        .With(PointIds.SupplyAirflow, 10_000);

    [Test]
    public void Efficiency_applique_la_formule_EN_308()
    {
        var efficiency = new HeatRecoveryEfficiency().Compute(WinterState().Build());

        Assert.That(efficiency, Is.EqualTo(16.0 / 21.0 * 100).Within(0.01));
    }

    [Test]
    public void Efficiency_n_est_pas_calculee_si_la_roue_est_ralentie()
    {
        var efficiency = new HeatRecoveryEfficiency().Compute(WinterState(wheelSpeed: 40).Build());

        Assert.That(efficiency, Is.Null);
    }

    [Test]
    public void Efficiency_n_est_pas_calculee_si_l_ecart_de_temperature_est_trop_faible()
    {
        var state = WinterState()
            .With(PointIds.OutdoorTemperature, 19)
            .With(PointIds.ReturnTemperature, 21)
            .Build();

        Assert.That(new HeatRecoveryEfficiency().Compute(state), Is.Null);
    }

    [Test]
    public void Efficiency_est_null_si_une_mesure_manque()
    {
        var state = new PlantStateBuilder().With(PointIds.OutdoorTemperature, 0).Build();

        Assert.That(new HeatRecoveryEfficiency().Compute(state), Is.Null);
    }

    [Test]
    public void RecoveredPower_vaut_environ_53_6_kW_pour_10000_m3h_et_16_K()
    {
        var power = new RecoveredPower().Compute(WinterState().Build());

        Assert.That(power, Is.EqualTo(53.65).Within(0.05));
    }
}
