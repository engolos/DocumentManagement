namespace DocumentManagement.Infrastructure.Queries;

public class DocumentManagementQueries
{
    public const string DuplicateDocumentLookup = @"
        SELECT
            id,
            file_path AS FilePath,
            CASE
                WHEN document_hash = @DocumentHash THEN 'hash'
                WHEN file_name = @FileName THEN 'file_name'
            END AS DuplicateType
        FROM document_records
        WHERE document_hash = @DocumentHash
           OR file_name = @FileName
        ORDER BY CASE
            WHEN document_hash = @DocumentHash THEN 0
            ELSE 1
        END
        LIMIT 1;
        ";

    public const string InsertDocument = @"
        INSERT INTO document_records (file_name, file_path, document_hash, contract_date)
        VALUES (@FileName, @FilePath, @DocumentHash, @ContractDate)
        RETURNING id;
        ";

    public const string InsertDocumentKeyword = @"
        INSERT INTO document_keywords (document_id, keyword)
        VALUES (@DocumentId, @Keyword);
        ";

    public const string GetDocumentsByIds = @"
        SELECT
            dr.id AS DocumentId,
            dr.file_name AS FileName,
            dr.file_path AS FilePath,
            dr.document_hash AS DocumentHash,
            dr.contract_date AS ContractDate,
            dr.created_at AS CreatedAt,
            COALESCE(array_agg(dk.keyword) FILTER (WHERE dk.keyword IS NOT NULL), ARRAY[]::text[]) AS Keywords
        FROM document_records dr
        LEFT JOIN document_keywords dk ON dk.document_id = dr.id
        WHERE dr.id = ANY(@DocumentIds)
        GROUP BY dr.id, dr.file_name, dr.file_path, dr.document_hash, dr.contract_date, dr.created_at;
        ";
}