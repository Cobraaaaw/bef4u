using CtaSupervision.Domain.Alarms;
using CtaSupervision.Domain.Alarms.Conditions;
using CtaSupervision.Tests.TestDoubles;

namespace CtaSupervision.Tests.Domain;

[TestFixture]
public sealed class AlarmEvaluatorTests
{
    private const string Point = "Pressure";
    private static readonly DateTimeOffset T0 = PlantStateBuilder.DefaultTime;

    private static AlarmEvaluator CreateEvaluator(TimeSpan delay)
    {
        var alarm = new AlarmDefinition("HIGH", "Pression haute", AlarmSeverity.Warning,
            ThresholdCondition.Above(Point, 100), delay);
        var catalog = Substitute.For<IAlarmCatalog>();
        catalog.All.Returns([alarm]);
        return new AlarmEvaluator(catalog);
    }

    private static IReadOnlyList<AlarmTransition> Evaluate(AlarmEvaluator evaluator, double value, TimeSpan elapsed) =>
        evaluator.Evaluate(new PlantStateBuilder().With(Point, value).At(T0 + elapsed).Build());

    [Test]
    public void Une_alarme_sans_temporisation_se_declenche_immediatement()
    {
        var evaluator = CreateEvaluator(TimeSpan.Zero);

        var transitions = Evaluate(evaluator, 150, TimeSpan.Zero);

        Assert.That(transitions.Single().Kind, Is.EqualTo(AlarmTransitionKind.Raised));
    }

    [Test]
    public void Une_alarme_temporisee_attend_la_fin_du_delai()
    {
        var evaluator = CreateEvaluator(TimeSpan.FromSeconds(10));

        Assert.Multiple(() =>
        {
            Assert.That(Evaluate(evaluator, 150, TimeSpan.Zero), Is.Empty);
            Assert.That(Evaluate(evaluator, 150, TimeSpan.FromSeconds(5)), Is.Empty);
            Assert.That(Evaluate(evaluator, 150, TimeSpan.FromSeconds(10)).Single().Kind,
                Is.EqualTo(AlarmTransitionKind.Raised));
        });
    }

    [Test]
    public void Un_depassement_bref_ne_declenche_pas_d_alarme()
    {
        var evaluator = CreateEvaluator(TimeSpan.FromSeconds(10));

        Evaluate(evaluator, 150, TimeSpan.Zero);
        Evaluate(evaluator, 50, TimeSpan.FromSeconds(5));

        Assert.That(Evaluate(evaluator, 150, TimeSpan.FromSeconds(12)), Is.Empty);
    }

    [Test]
    public void Une_alarme_active_n_est_signalee_qu_une_fois_puis_disparait()
    {
        var evaluator = CreateEvaluator(TimeSpan.Zero);

        Evaluate(evaluator, 150, TimeSpan.Zero);

        Assert.Multiple(() =>
        {
            Assert.That(Evaluate(evaluator, 150, TimeSpan.FromSeconds(1)), Is.Empty);
            Assert.That(Evaluate(evaluator, 50, TimeSpan.FromSeconds(2)).Single().Kind,
                Is.EqualTo(AlarmTransitionKind.Cleared));
        });
    }

    [Test]
    public void Un_etat_perime_n_est_pas_evalue()
    {
        var evaluator = CreateEvaluator(TimeSpan.Zero);
        var stale = new PlantStateBuilder().With(Point, 150).WithoutCommunication().Build();

        Assert.That(evaluator.Evaluate(stale), Is.Empty);
    }
}
