using DocumentManagement.Core.Models;

namespace DocumentManagement.Infrastructure.Repositories.Abstract;

public interface IDocumentDataRepository
{
    Task<DuplicateDocumentResult?> GetDuplicateDocumentAsync(
        string fileName,
        string documentHash,
        CancellationToken cancellationToken = default);

    Task<int> SaveDocumentAsync(
        string fileName,
        string filePath,
        string documentHash,
        DateTime contractDate,
        IReadOnlyCollection<string> keywords,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<DocumentSearchDataItem>> GetDocumentsByIdsAsync(
        IReadOnlyCollection<int> documentIds,
        CancellationToken cancellationToken = default);
}