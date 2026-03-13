using DocumentManagement.Business.Models;
using DocumentManagement.Business.Services.Abstract;
using DocumentManagement.Core.Models;
using DocumentManagement.Infrastructure.Repositories.Abstract;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;

namespace DocumentManagement.Business.Services.Concrete;

public class DocumentManagement : IDocumentManagement
{
    private readonly string _rootPath;
    private readonly IDocumentDataRepository _documentDataRepository;
    private readonly IElasticDocumentSearchRepository _elasticDocumentSearchRepository;

    public DocumentManagement(
        IDocumentDataRepository documentDataRepository,
        IElasticDocumentSearchRepository elasticDocumentSearchRepository)
    {
        _rootPath = Path.Combine(AppContext.BaseDirectory, "Documents");
        _documentDataRepository = documentDataRepository;
        _elasticDocumentSearchRepository = elasticDocumentSearchRepository;
    }

    public async Task<DocumentUploadResult> SavePdfAsync(DocumentUploadRequest request, CancellationToken cancellationToken = default)
    {
        var file = request.Pdf;
        var documentHash = await ComputeSha256Async(file, cancellationToken);

        var duplicate = await _documentDataRepository.GetDuplicateDocumentAsync(
            file.FileName,
            documentHash,
            cancellationToken);

        if (duplicate is not null)
        {
            return CreateDuplicateUploadResult(duplicate, file.FileName, request);
        }

        Directory.CreateDirectory(_rootPath);

        var extension = Path.GetExtension(file.FileName);
        var generatedFileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(_rootPath, generatedFileName);

        await using var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await file.CopyToAsync(stream, cancellationToken);

        var id = await _documentDataRepository.SaveDocumentAsync(
            file.FileName,
            filePath,
            documentHash,
            request.ContractDate,
            request.PdfKeywords,
            cancellationToken);

        return new DocumentUploadResult
        {
            Message = "Doküman başarı ile yüklenmiştir.",
            Id = id,
            DocumentHash = documentHash,
            FileName = file.FileName,
            SavedPath = filePath,
            PdfKeywords = request.PdfKeywords,
            ContractDate = request.ContractDate
        };
    }

    public async Task<DocumentSearchResult> SearchDocumentsAsync(DocumentSearchRequest request, CancellationToken cancellationToken = default)
    {
        var searchHits = await _elasticDocumentSearchRepository.SearchDocumentsAsync(request, cancellationToken);

        if (searchHits.Count == 0)
        {
            return new DocumentSearchResult();
        }

        var documentIds = searchHits.Select(static hit => hit.DocumentId).Distinct().ToArray();
        var documents = await _documentDataRepository.GetDocumentsByIdsAsync(documentIds, cancellationToken);
        var documentLookup = documents.ToDictionary(static item => item.DocumentId);

        var items = searchHits
            .Where(hit => documentLookup.ContainsKey(hit.DocumentId))
            .Select(hit =>
            {
                var document = documentLookup[hit.DocumentId];
                return new DocumentSearchItem
                {
                    DocumentId = document.DocumentId,
                    FileName = document.FileName,
                    FilePath = document.FilePath,
                    DocumentHash = document.DocumentHash,
                    ContractDate = document.ContractDate,
                    CreatedAt = document.CreatedAt,
                    Keywords = document.Keywords.ToList(),
                    Score = hit.Score
                };
            })
            .ToList();

        return new DocumentSearchResult
        {
            Items = items
        };
    }

    private static DocumentUploadResult CreateDuplicateUploadResult(
        DuplicateDocumentResult duplicate,
        string fileName,
        DocumentUploadRequest request)
    {
        var message = duplicate.DuplicateType == "hash"
            ? "Bu doküman daha önceden eklenmiştir."
            : "Bu isimde bir doküman daha önceden eklenmiştir.";

        return new DocumentUploadResult
        {
            Message = message,
            IsDuplicate = true,
            Id = duplicate.Id,
            FileName = fileName,
            SavedPath = duplicate.FilePath,
            PdfKeywords = request.PdfKeywords,
            ContractDate = request.ContractDate
        };
    }

    private static async Task<string> ComputeSha256Async(IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        using var sha256 = SHA256.Create();
        var hashBytes = await sha256.ComputeHashAsync(stream, cancellationToken);
        return Convert.ToHexString(hashBytes);
    }
}