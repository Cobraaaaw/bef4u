namespace CtaSupervision.Application.Abstractions;

/// <summary>L'automate de la CTA n'a pas pu être joint ou a refusé la requête.</summary>
public sealed class PlantCommunicationException : Exception
{
    public PlantCommunicationException()
    {
    }

    public PlantCommunicationException(string message)
        : base(message)
    {
    }

    public PlantCommunicationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
