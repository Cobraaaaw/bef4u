namespace CtaSupervision.Infrastructure.Simulation;

/// <summary>Pannes pouvant être provoquées pour tester la supervision.</summary>
[Flags]
public enum SimulationFaults
{
    None = 0,

    /// <summary>Le filtre de soufflage s'encrasse progressivement.</summary>
    SupplyFilterClogging = 1,

    /// <summary>La courroie de la roue est cassée : le moteur tourne, la roue non.</summary>
    WheelBeltBroken = 2,

    /// <summary>Le ventilateur de soufflage ne démarre plus.</summary>
    SupplyFanFailure = 4,

    /// <summary>Le contact d'alarme incendie du bâtiment est actif.</summary>
    FireAlarm = 8,
}
