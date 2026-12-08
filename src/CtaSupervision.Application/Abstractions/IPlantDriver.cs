namespace CtaSupervision.Application.Abstractions;

/// <summary>
/// Accès à l'automate de la CTA (réel via Modbus/BACnet, ou simulé).
/// Toute erreur de communication est signalée par <see cref="PlantCommunicationException"/>.
/// </summary>
public interface IPlantDriver
{
    Task<IReadOnlyDictionary<string, double>> ReadAllAsync(CancellationToken cancellationToken);

    Task WriteAsync(string pointId, double value, CancellationToken cancellationToken);
}
