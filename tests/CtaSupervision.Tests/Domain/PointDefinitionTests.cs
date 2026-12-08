using CtaSupervision.Domain.Points;

namespace CtaSupervision.Tests.Domain;

[TestFixture]
public sealed class PointDefinitionTests
{
    private readonly DefaultPointCatalog _catalog = new();

    private PointDefinition Point(string id) => _catalog.Find(id)!;

    [TestCase(14)]
    [TestCase(20.5)]
    [TestCase(28)]
    public void ValidateWrite_accepte_une_consigne_dans_les_bornes(double value)
    {
        var result = Point(PointIds.SupplyTemperatureSetpoint).ValidateWrite(value);

        Assert.That(result.IsSuccess, Is.True);
    }

    [TestCase(13.9)]
    [TestCase(35)]
    [TestCase(double.NaN)]
    public void ValidateWrite_refuse_une_consigne_hors_bornes_ou_invalide(double value)
    {
        var result = Point(PointIds.SupplyTemperatureSetpoint).ValidateWrite(value);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Is.Not.Empty);
    }

    [Test]
    public void ValidateWrite_refuse_l_ecriture_d_une_mesure()
    {
        var result = Point(PointIds.SupplyTemperature).ValidateWrite(20);

        Assert.That(result.IsSuccess, Is.False);
    }

    [TestCase(0, true)]
    [TestCase(2, true)]
    [TestCase(3, false)]
    [TestCase(1.5, false)]
    public void ValidateWrite_n_accepte_que_les_modes_connus(double mode, bool expected)
    {
        var result = Point(PointIds.OperatingMode).ValidateWrite(mode);

        Assert.That(result.IsSuccess, Is.EqualTo(expected));
    }

    [Test]
    public void Le_catalogue_ne_contient_pas_d_identifiant_en_double()
    {
        var ids = _catalog.All.Select(point => point.Id);

        Assert.That(ids, Is.Unique);
    }

    [Test]
    public void Find_retourne_null_pour_un_point_inconnu()
    {
        Assert.That(_catalog.Find("Inconnu"), Is.Null);
    }
}
