CREATE TABLE IF NOT EXISTS Category (
    id    INTEGER PRIMARY KEY,
    name  TEXT    UNIQUE NOT NULL,
    color TEXT,
    CHECK(LENGTH(name) <= 36 AND LENGTH(color <= 11))
);
