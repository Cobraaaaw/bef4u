using CtaSupervision.Domain.Kpis;

namespace CtaSupervision.Tests.Domain;

[TestFixture]
public sealed class EnergyIntegratorTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 8, 8, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Gap = TimeSpan.FromMinutes(5);

    private static PowerSample At(double minutes, double kilowatts) => new(T0.AddMinutes(minutes), kilowatts);

    [Test]
    public void Une_puissance_constante_de_60_kW_pendant_une_heure_donne_60_kWh()
    {
        var samples = Enumerable.Range(0, 61).Select(minute => At(minute, 60));

        Assert.That(EnergyIntegrator.IntegrateKilowattHours(samples, Gap), Is.EqualTo(60).Within(1e-9));
    }

    [Test]
    public void La_methode_des_trapezes_moyenne_deux_mesures_successives()
    {
        double energy = EnergyIntegrator.IntegrateKilowattHours([At(0, 0), At(3, 60)], Gap);

        Assert.That(energy, Is.EqualTo(30 * 3 / 60.0).Within(1e-9));
    }

    [Test]
    public void Un_trou_superieur_a_l_ecart_maximal_n_est_pas_compte()
    {
        double energy = EnergyIntegrator.IntegrateKilowattHours([At(0, 60), At(1, 60), At(60, 60), At(61, 60)], Gap);

        Assert.That(energy, Is.EqualTo(2.0).Within(1e-9));
    }

    [Test]
    public void L_ordre_des_mesures_n_a_pas_d_importance()
    {
        double energy = EnergyIntegrator.IntegrateKilowattHours([At(2, 60), At(0, 60), At(1, 60)], Gap);

        Assert.That(energy, Is.EqualTo(2.0).Within(1e-9));
    }

    [Test]
    public void Une_serie_vide_ou_d_une_seule_mesure_vaut_zero()
    {
        Assert.Multiple(() =>
        {
            Assert.That(EnergyIntegrator.IntegrateKilowattHours([], Gap), Is.Zero);
            Assert.That(EnergyIntegrator.IntegrateKilowattHours([At(0, 60)], Gap), Is.Zero);
        });
    }
}
