using DocumentManagement.Business.Models;
using DocumentManagement.Business.Services.Abstract;
using DocumentManagement.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentManagementController : ControllerBase
{
    private readonly IDocumentManagement _documentManagement;

    public DocumentManagementController(IDocumentManagement documentManagement)
    {
        _documentManagement = documentManagement;
    }

    [HttpPost("upload-pdf")]
    public async Task<IActionResult> UploadPdf([FromForm] DocumentUploadRequest request, CancellationToken cancellationToken)
    {
        if (request.Pdf is null || request.Pdf.Length == 0)
        {
            return BadRequest("PDF dosyasi gonderilmedi.");
        }

        if (!string.Equals(Path.GetExtension(request.Pdf.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Sadece PDF dosyasi kabul edilir.");
        }

        if (request.PdfKeywords is null || request.PdfKeywords.Count == 0)
        {
            return BadRequest("En az bir adet PDF keyword gonderilmelidir.");
        }

        var result = await _documentManagement.SavePdfAsync(request, cancellationToken);

        if (result.IsDuplicate)
        {
            return Conflict(new { result.Message, FilePath = result.SavedPath, result.Id });
        }

        return Ok(result);
    }

    [HttpGet("search-document")]
    public async Task<IActionResult> SearchDocument([FromQuery] DocumentSearchRequest request, CancellationToken cancellationToken)
    {
        if (!request.ContractDate.HasValue
            && !request.CreatedDate.HasValue
            && (request.Keywords is null || request.Keywords.Count == 0))
        {
            return BadRequest("En az bir arama kriteri gonderilmelidir.");
        }

        var result = await _documentManagement.SearchDocumentsAsync(request, cancellationToken);
        return Ok(result);
    }
}
