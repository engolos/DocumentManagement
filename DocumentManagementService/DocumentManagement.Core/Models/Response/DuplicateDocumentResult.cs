namespace DocumentManagement.Core.Models;

public class DuplicateDocumentResult
{
    public int Id { get; set; }

    public string FilePath { get; set; } = string.Empty;

    public string DuplicateType { get; set; } = string.Empty;
}