using DocumentManagement.Business.Models;
using DocumentManagement.Core.Constants;
using DocumentManagement.Core.Models;
using DocumentManagement.Infrastructure.Repositories.Abstract;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace DocumentManagement.Infrastructure.Repositories.Concrete;

public class ElasticDocumentSearchRepository : IElasticDocumentSearchRepository
{
    private readonly string _elasticsearchUrl;
    private readonly string _elasticsearchIndexName;
    private readonly IHttpClientFactory _httpClientFactory;

    public ElasticDocumentSearchRepository(IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _elasticsearchUrl = configuration[ConfigurationKeys.Elasticsearch.Url]
            ?? throw new InvalidOperationException($"{ConfigurationKeys.Elasticsearch.Url} bulunamadi.");
        _elasticsearchIndexName = configuration[ConfigurationKeys.Elasticsearch.IndexName]
            ?? ConfigurationKeys.Elasticsearch.DefaultIndexName;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IReadOnlyCollection<ElasticDocumentSearchHit>> SearchDocumentsAsync(
        DocumentSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient();
        var payload = BuildElasticSearchPayload(request);
        using var content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync(
            $"{_elasticsearchUrl.TrimEnd('/')}/{_elasticsearchIndexName}/_search",
            content,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationToken);

        var items = new List<ElasticDocumentSearchHit>();
        var hits = document.RootElement.GetProperty("hits").GetProperty("hits");

        foreach (var hit in hits.EnumerateArray())
        {
            if (hit.TryGetProperty("_source", out var source)
                && source.TryGetProperty(ElasticsearchFieldNames.DocumentId, out var documentIdElement)
                && documentIdElement.TryGetInt32(out var documentId))
            {
                var score = hit.TryGetProperty(ElasticsearchFieldNames.Score, out var scoreElement)
                    && scoreElement.ValueKind is JsonValueKind.Number
                    ? scoreElement.GetDouble()
                    : 0;

                items.Add(new ElasticDocumentSearchHit
                {
                    DocumentId = documentId,
                    Score = score
                });
            }
        }

        return items;
    }

    private static string BuildElasticSearchPayload(DocumentSearchRequest request)
    {
        var filterClauses = new List<object>();
        var shouldClauses = new List<object>();
        var cleanedKeywords = request.Keywords
            .Where(static keyword => !string.IsNullOrWhiteSpace(keyword))
            .Select(static keyword => keyword.Trim())
            .ToList();

        if (request.ContractDate.HasValue)
        {
            filterClauses.Add(new
            {
                term = new Dictionary<string, string>
                {
                    [ElasticsearchFieldNames.MetadataContractDate] = request.ContractDate.Value.ToString("O")
                }
            });
        }

        if (request.CreatedDate.HasValue)
        {
            filterClauses.Add(new
            {
                term = new Dictionary<string, string>
                {
                    [ElasticsearchFieldNames.MetadataCreatedAt] = request.CreatedDate.Value.ToString("O")
                }
            });
        }

        foreach (var keyword in cleanedKeywords)
        {
            shouldClauses.Add(new
            {
                match = new Dictionary<string, object>
                {
                    [ElasticsearchFieldNames.MetadataKeywords] = new
                    {
                        query = keyword,
                        fuzziness = "AUTO",
                        boost = 2
                    }
                }
            });
        }

        if (cleanedKeywords.Count > 1)
        {
            shouldClauses.Add(new
            {
                match = new Dictionary<string, object>
                {
                    [ElasticsearchFieldNames.MetadataKeywords] = new
                    {
                        query = string.Join(' ', cleanedKeywords),
                        @operator = "and",
                        boost = 5
                    }
                }
            });
        }

        var payload = new
        {
            _source = new[] { ElasticsearchFieldNames.DocumentId },
            sort = new object[]
            {
                new Dictionary<string, object>
                {
                    [ElasticsearchFieldNames.Score] = new
                    {
                        order = "desc"
                    }
                }
            },
            query = new
            {
                @bool = new
                {
                    filter = filterClauses,
                    should = shouldClauses,
                    minimum_should_match = shouldClauses.Count > 0 ? 1 : 0
                }
            }
        };

        return JsonSerializer.Serialize(payload);
    }
}