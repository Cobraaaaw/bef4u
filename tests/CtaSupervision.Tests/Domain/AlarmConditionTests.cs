using CtaSupervision.Domain.Alarms.Conditions;
using CtaSupervision.Tests.TestDoubles;

namespace CtaSupervision.Tests.Domain;

[TestFixture]
public sealed class AlarmConditionTests
{
    [TestCase(101, true)]
    [TestCase(100, false)]
    public void ThresholdAbove_est_strict(double value, bool expected)
    {
        var state = new PlantStateBuilder().With("P", value).Build();

        Assert.That(ThresholdCondition.Above("P", 100).IsMet(state), Is.EqualTo(expected));
    }

    [Test]
    public void Une_condition_sur_un_point_absent_est_inactive()
    {
        var empty = new PlantStateBuilder().Build();

        Assert.Multiple(() =>
        {
            Assert.That(ThresholdCondition.Below("P", 5).IsMet(empty), Is.False);
            Assert.That(new DigitalCondition("P").IsMet(empty), Is.False);
            Assert.That(new DeviationCondition("A", "B", 1).IsMet(empty), Is.False);
        });
    }

    [TestCase(20, 19, false)]
    [TestCase(25, 19, true)]
    [TestCase(13, 19, true)]
    public void Deviation_detecte_un_ecart_dans_les_deux_sens(double measured, double reference, bool expected)
    {
        var state = new PlantStateBuilder().With("M", measured).With("R", reference).Build();

        Assert.That(new DeviationCondition("M", "R", 4).IsMet(state), Is.EqualTo(expected));
    }

    [Test]
    public void AllOf_exige_toutes_les_conditions()
    {
        var state = new PlantStateBuilder().With("A", 1).With("B", 0).Build();

        Assert.Multiple(() =>
        {
            Assert.That(new AllOfCondition(new DigitalCondition("A"), new DigitalCondition("B")).IsMet(state), Is.False);
            Assert.That(new AllOfCondition(new DigitalCondition("A")).IsMet(state), Is.True);
        });
    }
}
