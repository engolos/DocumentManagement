using DocumentManagement.Business.Models;
using DocumentManagement.Core.Models;

namespace DocumentManagement.Business.Services.Abstract;

public interface IDocumentManagement
{
    Task<DocumentUploadResult> SavePdfAsync(DocumentUploadRequest request, CancellationToken cancellationToken = default);
    Task<DocumentSearchResult> SearchDocumentsAsync(DocumentSearchRequest request, CancellationToken cancellationToken = default);
}