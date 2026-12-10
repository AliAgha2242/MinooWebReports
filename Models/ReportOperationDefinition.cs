namespace MinooWebReports.Models;

public sealed class ReportOperationDefinition
{
    public string ButtonText { get; set; } = string.Empty;
    public int TargetReportId { get; set; }
    public IReadOnlyList<ReportOperationMapping> Mappings { get; set; } = [];
}

public sealed class ReportOperationMapping
{
    public string ParameterName { get; set; } = string.Empty;
    public string SourceType { get; set; } = "Column";
    public string SourceValue { get; set; } = string.Empty;
}
