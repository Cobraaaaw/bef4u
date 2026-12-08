namespace CtaSupervision.Application.Abstractions;

/// <summary>Calcul et vérification des empreintes de mots de passe.</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string passwordHash, string providedPassword);
}
