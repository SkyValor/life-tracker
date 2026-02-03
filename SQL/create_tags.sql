CREATE TABLE IF NOT EXISTS Tag (
    id          INTEGER PRIMARY KEY,
    name        TEXT    UNIQUE NOT NULL,
    description TEXT,
    category_id INTEGER,
    link_ids    TEXT,
    FOREIGN KEY (category_id) REFERENCES Categories (id)
        ON DELETE SET NULL
);
