namespace CtaSupervision.Web.ViewModels;

/// <summary>Options d'une liste déroulante de valeurs discrètes (ex. modes de fonctionnement).</summary>
public sealed record OptionListModel(IReadOnlyDictionary<int, string> Options, double? SelectedValue = null);
