namespace CtaSupervision.Application.Models;

/// <summary>Compte utilisateur. Le mot de passe n'est jamais stocké, seulement son empreinte.</summary>
public sealed record UserAccount(long Id, string UserName, string DisplayName, string Role, string PasswordHash);
