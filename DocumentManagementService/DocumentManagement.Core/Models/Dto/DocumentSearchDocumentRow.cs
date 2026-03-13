namespace DocumentManagement.Core.Models.Dto
{
    public class DocumentSearchDocumentRow
    {
        public int DocumentId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string DocumentHash { get; set; } = string.Empty;

        public DateTime ContractDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public string[] Keywords { get; set; } = [];
    }
}