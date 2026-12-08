CREATE DATABASE IF NOT EXISTS NagyTavak;

USE NagyTavak;

CREATE TABLE IF NOT EXISTS tavak (
    id INT PRIMARY KEY,
    nev VARCHAR(100),
    megye VARCHAR(100),
    terulet DECIMAL(10,2),
    max_melyseg DECIMAL(6,2),
    tipus VARCHAR(30)
);

CREATE TABLE IF NOT EXISTS meresek (
    id INT PRIMARY KEY,
    to_id INT, CONSTRAINT fk_tid FOREIGN KEY (to_id) REFERENCES tavak(id),
    datum DATE,
    homerseklet DECIMAL(5,2),
    ph DECIMAL(3,1),
    atlatszosag INT
);