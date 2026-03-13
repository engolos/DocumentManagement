using DocumentManagement.Business.Models;
using DocumentManagement.Core.Models;

namespace DocumentManagement.Infrastructure.Repositories.Abstract;

public interface IElasticDocumentSearchRepository
{
    Task<IReadOnlyCollection<ElasticDocumentSearchHit>> SearchDocumentsAsync(
        DocumentSearchRequest request,
        CancellationToken cancellationToken = default);
}