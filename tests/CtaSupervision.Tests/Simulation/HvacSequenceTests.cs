using CtaSupervision.Infrastructure.Simulation.Control;

namespace CtaSupervision.Tests.Simulation;

[TestFixture]
public sealed class HvacSequenceTests
{
    private const double Winter = 0;
    private const double Summer = 32;
    private const double Indoor = 21;

    [Test]
    public void En_hiver_la_roue_est_sollicitee_avant_la_batterie_chaude()
    {
        var outputs = HvacSequence.Resolve(demand: 40, Winter, Indoor);

        Assert.Multiple(() =>
        {
            Assert.That(outputs.Wheel, Is.EqualTo(80).Within(0.01));
            Assert.That(outputs.HeatingValve, Is.Zero);
        });
    }

    [Test]
    public void La_batterie_chaude_complete_une_fois_la_roue_au_maximum()
    {
        var outputs = HvacSequence.Resolve(demand: 75, Winter, Indoor);

        Assert.Multiple(() =>
        {
            Assert.That(outputs.Wheel, Is.EqualTo(100));
            Assert.That(outputs.HeatingValve, Is.EqualTo(50).Within(0.01));
        });
    }

    [Test]
    public void Besoin_de_froid_avec_air_exterieur_frais_roue_arretee_pour_le_free_cooling()
    {
        var outputs = HvacSequence.Resolve(demand: -60, outdoorTemperature: 15, Indoor);

        Assert.Multiple(() =>
        {
            Assert.That(outputs.Wheel, Is.Zero);
            Assert.That(outputs.CoolingValve, Is.EqualTo(60).Within(0.01));
        });
    }

    [Test]
    public void En_ete_la_roue_recupere_la_fraicheur_avant_la_batterie_froide()
    {
        var outputs = HvacSequence.Resolve(demand: -75, Summer, Indoor);

        Assert.Multiple(() =>
        {
            Assert.That(outputs.Wheel, Is.EqualTo(100));
            Assert.That(outputs.CoolingValve, Is.EqualTo(50).Within(0.01));
        });
    }

    [TestCase(100)]
    [TestCase(-100)]
    [TestCase(30)]
    [TestCase(-30)]
    public void Chaud_et_froid_ne_sont_jamais_actifs_ensemble(double demand)
    {
        var outputs = HvacSequence.Resolve(demand, Winter, Indoor);

        Assert.That(outputs.HeatingValve * outputs.CoolingValve, Is.Zero);
    }
}
