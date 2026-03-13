namespace DocumentManagement.Core.Models;

public class DocumentUploadResult
{
    public string Message { get; set; } = string.Empty;
    public bool IsDuplicate { get; set; }
    public int Id { get; set; }
    public string DocumentHash { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string SavedPath { get; set; } = string.Empty;
    public List<string> PdfKeywords { get; set; } = [];
    public DateTime ContractDate { get; set; }
}