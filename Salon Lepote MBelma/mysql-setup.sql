-- Pokreni u phpMyAdmin (tab SQL) ili preko MariaDB klijenta.
CREATE DATABASE IF NOT EXISTS salon_lepote_mbelma
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE salon_lepote_mbelma;

CREATE TABLE IF NOT EXISTS zaposleni (
  Id VARCHAR(64) NOT NULL PRIMARY KEY,
  Ime VARCHAR(120) NOT NULL,
  Usluga VARCHAR(100) NOT NULL,
  Pozicija VARCHAR(150) NOT NULL,
  Plata DECIMAL(10,2) NOT NULL DEFAULT 0.00,
  DatumPoslednjePovisice DATE NULL,
  PoslednjaPovisicaIznos DECIMAL(10,2) NOT NULL DEFAULT 0.00,
  KorisnickoIme VARCHAR(80) NOT NULL,
  Lozinka VARCHAR(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS klijenti (
  Id VARCHAR(64) NOT NULL PRIMARY KEY,
  Ime VARCHAR(100) NOT NULL,
  Prezime VARCHAR(100) NOT NULL,
  Telefon VARCHAR(40) NOT NULL,
  Email VARCHAR(150) NOT NULL,
  Napomena TEXT NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS rezervacije (
  Id VARCHAR(64) NOT NULL PRIMARY KEY,
  Ime VARCHAR(150) NOT NULL,
  Telefon VARCHAR(40) NOT NULL,
  Usluga VARCHAR(100) NOT NULL,
  Opcija VARCHAR(120) NOT NULL,
  Cena DECIMAL(10,2) NOT NULL DEFAULT 0.00,
  Radnik VARCHAR(120) NOT NULL,
  Datum DATE NOT NULL,
  Vreme VARCHAR(10) NOT NULL,
  Status VARCHAR(40) NOT NULL DEFAULT 'Na čekanju',
  KEY idx_rezervacije_datum_radnik (Datum, Radnik)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS slobodni_dani (
  Id VARCHAR(64) NOT NULL PRIMARY KEY,
  RadnikId VARCHAR(64) NOT NULL,
  RadnikIme VARCHAR(120) NOT NULL,
  Usluga VARCHAR(100) NOT NULL,
  DatumOd DATE NOT NULL,
  DatumDo DATE NOT NULL,
  Razlog TEXT NOT NULL,
  Status VARCHAR(40) NOT NULL DEFAULT 'Na čekanju',
  DatumSlanja DATETIME NOT NULL,
  KomentarAdmina TEXT NOT NULL,
  KEY idx_slobodni_dani_radnik (RadnikId, Status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Korisnik za povezivanje C# aplikacije sa lokalnom XAMPP MariaDB bazom:
CREATE USER IF NOT EXISTS 'salon_app'@'127.0.0.1' IDENTIFIED BY '';
CREATE USER IF NOT EXISTS 'salon_app'@'localhost' IDENTIFIED BY '';
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE ON salon_lepote_mbelma.* TO 'salon_app'@'127.0.0.1';
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE ON salon_lepote_mbelma.* TO 'salon_app'@'localhost';
FLUSH PRIVILEGES;
