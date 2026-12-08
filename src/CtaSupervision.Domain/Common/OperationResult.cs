namespace CtaSupervision.Domain.Common;

/// <summary>
/// Résultat d'une opération métier pouvant échouer pour une raison attendue
/// (validation, règle métier), sans recourir aux exceptions.
/// </summary>
public sealed record OperationResult
{
    private OperationResult(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public string? Error { get; }

    public static OperationResult Success() => new(true, null);

    public static OperationResult Failure(string error) => new(false, error);
}
