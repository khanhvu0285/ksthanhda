using Hotel.Models.Printing;

namespace Hotel.Models.ViewModels.PrintTemplates;

public sealed class PrintTemplateIndexViewModel
{
    public IReadOnlyList<PrintTemplateGroupViewModel> Groups { get; set; } = [];
    public IReadOnlyList<string> Diagnostics { get; set; } = [];
    public string FolderPath { get; set; } = string.Empty;
    public int TotalTemplates { get; set; }
    public int InvalidTemplates { get; set; }
}

public sealed class PrintTemplateGroupViewModel
{
    public PrintDocumentKind Kind { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsThermal { get; set; }
    public IReadOnlyList<PrintTemplateCardViewModel> Templates { get; set; } = [];
}

public sealed class PrintTemplateCardViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
    public bool Enabled { get; set; }
    public int PaperWidthMm { get; set; }
    public string PaperLabel { get; set; } = string.Empty;
    public int BlockCount { get; set; }
    public int Version { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsThermal { get; set; }
}

public sealed class PrintTemplateEditorViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public PrintDocumentKind Kind { get; set; }
    public string KindLabel { get; set; } = string.Empty;
    public bool IsThermal { get; set; }
    public int PaperWidthMm { get; set; }
    public bool IsDefault { get; set; }
    public bool Enabled { get; set; }
    public int Version { get; set; }
    public string Json { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public IReadOnlyList<string> Errors { get; set; } = [];
    public IReadOnlyList<PrintTemplateVariableViewModel> Variables { get; set; } = [];
    public IReadOnlyList<PrintTemplateBlockHelpViewModel> BlockTypes { get; set; } = [];
}

public sealed record PrintTemplateVariableViewModel(string Key, string Sample);

public sealed record PrintTemplateBlockHelpViewModel(string Type, string Description, string Example);
