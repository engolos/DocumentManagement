namespace DocumentManagement.Core.Models;

public class DocumentSearchResult
{
    public List<DocumentSearchItem> Items { get; set; } = [];
}

public class DocumentSearchItem
{
    public int DocumentId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string DocumentHash { get; set; } = string.Empty;

    public DateTime ContractDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<string> Keywords { get; set; } = [];

    public double Score { get; set; }
}