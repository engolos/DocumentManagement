#!/bin/sh
set -eu

echo "Waiting for Elasticsearch..."
until curl -fsS http://elasticsearch:9200 >/dev/null; do
  sleep 3
done

echo "Creating document_metadata index..."
curl -fsS -X PUT "http://elasticsearch:9200/document_metadata" \
  -H "Content-Type: application/json" \
  -d '{
    "mappings": {
      "properties": {
        "id": { "type": "integer" },
        "documentId": { "type": "integer" },
        "documentKey": { "type": "keyword" },
        "metadata": {
          "properties": {
            "fileName": { "type": "text", "fields": { "keyword": { "type": "keyword" } } },
            "contentType": { "type": "keyword" },
            "contractDate": { "type": "date" },
            "uploadedBy": { "type": "keyword" },
            "department": { "type": "keyword" },
            "keywords": { "type": "text", "fields": { "keyword": { "type": "keyword" } } },
            "hash": { "type": "keyword" },
            "createdAt": { "type": "date" }
          }
        }
      }
    }
  }' || true

echo "Seeding sample documents..."
curl -fsS -X POST "http://elasticsearch:9200/document_metadata/_bulk" \
  -H "Content-Type: application/x-ndjson" \
  --data-binary '
{ "index": { "_id": "1" } }
{ "id": 1, "documentId": 1001, "documentKey": "DOC-2026-0001", "metadata": { "fileName": "service-contract.pdf", "contentType": "application/pdf", "contractDate": "2026-03-13T00:00:00Z", "uploadedBy": "admin", "department": "legal", "keywords": ["contract", "service", "customer"], "hash": "A1B2C3D4E5F6", "createdAt": "2026-03-13T10:00:00Z" } }
{ "index": { "_id": "2" } }
{ "id": 2, "documentId": 1002, "documentKey": "DOC-2026-0002", "metadata": { "fileName": "nda.pdf", "contentType": "application/pdf", "contractDate": "2026-03-10T00:00:00Z", "uploadedBy": "system", "department": "procurement", "keywords": ["nda", "supplier"], "hash": "F6E5D4C3B2A1", "createdAt": "2026-03-13T10:05:00Z" } }
' || true

echo "Refreshing index..."
curl -fsS -X POST "http://elasticsearch:9200/document_metadata/_refresh" >/dev/null

echo "Elasticsearch initialization completed."
