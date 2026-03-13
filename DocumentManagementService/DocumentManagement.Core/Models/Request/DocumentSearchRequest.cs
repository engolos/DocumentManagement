namespace DocumentManagement.Core.Models;

public class DocumentSearchRequest
{
    public DateTime? ContractDate { get; set; }

    public DateTime? CreatedDate { get; set; }

    public List<string> Keywords { get; set; } = [];
}