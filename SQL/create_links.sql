CREATE TABLE IF NOT EXISTS Link (
    id          INTEGER PRIMARY KEY,
    url         TEXT    UNIQUE NOT NULL,
    title       TEXT    NOT NULL,
    description TEXT,
    tag_ids     TEXT,
    thumbnail   TEXT,
    created_at  TEXT    NOT NULL
);
