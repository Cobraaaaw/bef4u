namespace CtaSupervision.Application.Security;

/// <summary>Rôles des utilisateurs de la supervision, du moins au plus privilégié.</summary>
public static class Roles
{
    /// <summary>Consulte le synoptique, les alarmes et l'historique.</summary>
    public const string Viewer = "Viewer";

    /// <summary>Modifie les consignes, le planning et acquitte les alarmes.</summary>
    public const string Operator = "Operator";

    /// <summary>Gère les utilisateurs et le simulateur.</summary>
    public const string Administrator = "Administrator";

    public static IReadOnlyList<string> All { get; } = [Viewer, Operator, Administrator];

    public static bool IsKnown(string role) => All.Contains(role, StringComparer.Ordinal);

    public static string LabelOf(string role) => role switch
    {
        Viewer => "Lecteur",
        Operator => "Exploitant",
        Administrator => "Administrateur",
        _ => role,
    };
}
