using CtaSupervision.Application.Abstractions;

namespace CtaSupervision.Infrastructure.Simulation;

/// <summary>Pilote branché sur l'automate simulé, en lieu et place d'un pilote Modbus ou BACnet.</summary>
public sealed class SimulatedPlantDriver(SimulatedAirHandlingUnit unit) : IPlantDriver
{
    public Task<IReadOnlyDictionary<string, double>> ReadAllAsync(CancellationToken cancellationToken)
    {
        var readings = unit.Read();
        if (readings.Count == 0)
        {
            throw new PlantCommunicationException("L'automate simulé n'a pas encore démarré.");
        }

        return Task.FromResult(readings);
    }

    public Task WriteAsync(string pointId, double value, CancellationToken cancellationToken)
    {
        try
        {
            unit.Write(pointId, value);
            return Task.CompletedTask;
        }
        catch (ArgumentException exception)
        {
            throw new PlantCommunicationException(exception.Message, exception);
        }
    }
}
