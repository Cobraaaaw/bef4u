using CtaSupervision.Infrastructure.Simulation.Control;

namespace CtaSupervision.Tests.Simulation;

[TestFixture]
public sealed class PiControllerTests
{
    private static readonly TimeSpan OneSecond = TimeSpan.FromSeconds(1);

    private static PiController Create() =>
        new(gain: 2, integralTime: TimeSpan.FromSeconds(10), min: 0, max: 100, initialOutput: 0);

    [Test]
    public void L_action_integrale_augmente_tant_que_l_ecart_persiste()
    {
        var controller = Create();

        var first = controller.Update(error: 5, OneSecond);
        var second = controller.Update(error: 5, OneSecond);

        Assert.That(second, Is.GreaterThan(first));
    }

    [Test]
    public void La_sortie_reste_dans_ses_bornes()
    {
        var controller = Create();

        var output = Enumerable.Range(0, 1000).Select(_ => controller.Update(error: 50, OneSecond)).Last();

        Assert.That(output, Is.EqualTo(100));
    }

    [Test]
    public void L_integrale_ne_s_emballe_pas_pendant_la_saturation()
    {
        var controller = Create();
        for (var i = 0; i < 1000; i++)
        {
            controller.Update(error: 50, OneSecond);
        }

        var afterReversal = controller.Update(error: -50, OneSecond);

        Assert.That(afterReversal, Is.LessThan(100));
    }

    [Test]
    public void Reset_revient_a_la_sortie_initiale()
    {
        var controller = Create();
        controller.Update(error: 20, OneSecond);

        controller.Reset();

        Assert.That(controller.Update(error: 0, OneSecond), Is.Zero);
    }
}
