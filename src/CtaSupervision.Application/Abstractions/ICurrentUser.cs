namespace CtaSupervision.Application.Abstractions;

/// <summary>Identité de l'utilisateur à l'origine de l'action en cours.</summary>
public interface ICurrentUser
{
    string Name { get; }
}
