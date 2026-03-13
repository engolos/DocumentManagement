CREATE TABLE IF NOT EXISTS document_records (
    id SERIAL PRIMARY KEY,
    file_name TEXT NOT NULL,
    file_path TEXT NOT NULL,
    document_hash TEXT NOT NULL UNIQUE,
    contract_date TIMESTAMP NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

ALTER TABLE document_records
    ADD COLUMN IF NOT EXISTS document_hash TEXT;

ALTER TABLE document_records
    DROP COLUMN IF EXISTS keywords;

CREATE UNIQUE INDEX IF NOT EXISTS ux_document_records_document_hash
    ON document_records (document_hash);

CREATE UNIQUE INDEX IF NOT EXISTS ux_document_records_file_name
    ON document_records (file_name);

CREATE TABLE IF NOT EXISTS document_keywords (
    id SERIAL PRIMARY KEY,
    document_id INTEGER NOT NULL,
    keyword TEXT NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_document_keywords_document_records
        FOREIGN KEY (document_id) REFERENCES document_records (id) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS ix_document_keywords_document_id
    ON document_keywords (document_id);
