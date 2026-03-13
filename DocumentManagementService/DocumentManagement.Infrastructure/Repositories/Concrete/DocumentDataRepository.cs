using Dapper;
using DocumentManagement.Core.Constants;
using DocumentManagement.Core.Models;
using DocumentManagement.Infrastructure.Queries;
using DocumentManagement.Infrastructure.Repositories.Abstract;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace DocumentManagement.Infrastructure.Repositories.Concrete;

public class DocumentDataRepository : IDocumentDataRepository
{
    private readonly string _connectionString;

    public DocumentDataRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString(ConfigurationKeys.ConnectionStrings.PostgreSql)
            ?? throw new InvalidOperationException($"Connection string '{ConfigurationKeys.ConnectionStrings.PostgreSql}' bulunamadi.");
    }

    public async Task<DuplicateDocumentResult?> GetDuplicateDocumentAsync(
        string fileName,
        string documentHash,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<DuplicateDocumentResult>(new CommandDefinition(
            DocumentManagementQueries.DuplicateDocumentLookup,
            new
            {
                FileName = fileName,
                DocumentHash = documentHash
            },
            cancellationToken: cancellationToken));
    }

    public async Task<int> SaveDocumentAsync(
        string fileName,
        string filePath,
        string documentHash,
        DateTime contractDate,
        IReadOnlyCollection<string> keywords,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        var id = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            DocumentManagementQueries.InsertDocument,
            new
            {
                FileName = fileName,
                FilePath = filePath,
                DocumentHash = documentHash,
                ContractDate = contractDate
            },
            transaction: transaction,
            cancellationToken: cancellationToken));

        var keywordParameters = keywords.Select(keyword => new
        {
            DocumentId = id,
            Keyword = keyword
        });

        await connection.ExecuteAsync(new CommandDefinition(
            DocumentManagementQueries.InsertDocumentKeyword,
            keywordParameters,
            transaction: transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
        return id;
    }

    public async Task<IReadOnlyCollection<DocumentSearchDataItem>> GetDocumentsByIdsAsync(
        IReadOnlyCollection<int> documentIds,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var items = await connection.QueryAsync<DocumentSearchDataItem>(new CommandDefinition(
            DocumentManagementQueries.GetDocumentsByIds,
            new { DocumentIds = documentIds.ToArray() },
            cancellationToken: cancellationToken));

        return items.ToList();
    }
}
