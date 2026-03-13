namespace DocumentManagement.Core.Models.Dto
{
    public class DuplicateDocumentLookup
    {
        public int Id { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public string DuplicateType { get; set; } = string.Empty;
    }
}