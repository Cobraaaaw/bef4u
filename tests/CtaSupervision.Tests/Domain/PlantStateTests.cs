using CtaSupervision.Domain.Plant;

namespace CtaSupervision.Tests.Domain;

[TestFixture]
public sealed class PlantStateTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

    [Test]
    public void With_ajoute_des_valeurs_sans_modifier_l_original()
    {
        var original = new PlantState(Now, new Dictionary<string, double> { ["A"] = 1 }, isCommunicationOk: true);

        var enriched = original.With(new Dictionary<string, double> { ["B"] = 2 });

        Assert.Multiple(() =>
        {
            Assert.That(enriched.Get("A"), Is.EqualTo(1));
            Assert.That(enriched.Get("B"), Is.EqualTo(2));
            Assert.That(original.Get("B"), Is.Null);
        });
    }

    [Test]
    public void AsStale_conserve_les_valeurs_mais_signale_la_perte_de_communication()
    {
        var state = new PlantState(Now, new Dictionary<string, double> { ["A"] = 1 }, isCommunicationOk: true);

        var stale = state.AsStale();

        Assert.Multiple(() =>
        {
            Assert.That(stale.IsCommunicationOk, Is.False);
            Assert.That(stale.Get("A"), Is.EqualTo(1));
        });
    }
}
