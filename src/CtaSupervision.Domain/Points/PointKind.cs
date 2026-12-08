namespace CtaSupervision.Domain.Points;

/// <summary>Nature d'un point de données de la CTA.</summary>
public enum PointKind
{
    /// <summary>Valeur mesurée par une sonde (température, pression, CO₂…).</summary>
    Measurement,

    /// <summary>État ou position d'un organe (vitesse ventilateur, ouverture de vanne…).</summary>
    State,

    /// <summary>Valeur modifiable par l'exploitant (consigne, mode).</summary>
    Setpoint,

    /// <summary>Valeur calculée par la supervision (rendement, puissance récupérée).</summary>
    Computed,
}
