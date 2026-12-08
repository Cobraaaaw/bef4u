namespace CtaSupervision.Domain.Points;

/// <summary>Référentiel des points de données d'une installation.</summary>
public interface IPointCatalog
{
    IReadOnlyList<PointDefinition> All { get; }

    PointDefinition? Find(string pointId);
}
