namespace DocumentManagement.Core.Constants;

public static class ConfigurationKeys
{
    public static class ConnectionStrings
    {
        public const string PostgreSql = "PostgreSql";
    }

    public static class Elasticsearch
    {
        public const string Url = "Elasticsearch:Url";
        public const string IndexName = "Elasticsearch:IndexName";
        public const string DefaultIndexName = "document_metadata";
    }
}