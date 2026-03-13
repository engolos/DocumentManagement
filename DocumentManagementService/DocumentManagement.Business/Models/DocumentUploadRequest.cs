using Microsoft.AspNetCore.Http;

namespace DocumentManagement.Business.Models;

public class DocumentUploadRequest
{
    public IFormFile Pdf { get; set; } = default!;

    public List<string> PdfKeywords { get; set; } = [];

    public DateTime ContractDate { get; set; }
}