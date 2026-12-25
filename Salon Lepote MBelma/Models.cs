using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using MySqlConnector;

namespace Salon_Lepote_MBelma
{
    public class KlijentSalon
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string Email { get; set; } = "";
        public string Napomena { get; set; } = "";

        public string PunoIme => $"{Ime} {Prezime}".Trim();
    }

    public class Zaposleni
    {
        public string Id { get; set; } = "";
        public string Ime { get; set; } = "";
        public string Usluga { get; set; } = "";
        public string Pozicija { get; set; } = "";
        public decimal Plata { get; set; }
        public DateTime? DatumPoslednjePovisice { get; set; }
        public decimal PoslednjaPovisicaIznos { get; set; }
        public string KorisnickoIme { get; set; } = "";
        public string Lozinka { get; set; } = "";
    }

    public class ZahtevZaSlobodneDane
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string RadnikId { get; set; } = "";
        public string RadnikIme { get; set; } = "";
        public string Usluga { get; set; } = "";
        public DateTime DatumOd { get; set; } = DateTime.Today.AddDays(1);
        public DateTime DatumDo { get; set; } = DateTime.Today.AddDays(1);
        public string Razlog { get; set; } = "";
        public string Status { get; set; } = "Na čekanju";
        public DateTime DatumSlanja { get; set; } = DateTime.Now;
        public string KomentarAdmina { get; set; } = "";

        public int BrojDana => Math.Max(1, (DatumDo.Date - DatumOd.Date).Days + 1);
        public string PrikazPerioda => DatumOd.Date == DatumDo.Date
            ? DatumOd.ToString("dd.MM.yyyy")
            : $"{DatumOd:dd.MM.yyyy} – {DatumDo:dd.MM.yyyy}";
    }

    public class Rezervacija
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Ime { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string Usluga { get; set; } = "";
        public string Opcija { get; set; } = "";
        public decimal Cena { get; set; }
        public string Radnik { get; set; } = "";
        public DateTime Datum { get; set; }
        public string Vreme { get; set; } = "";
        public string Status { get; set; } = "Na čekanju";

        public string PrikazUsluge => string.IsNullOrWhiteSpace(Opcija)
            ? Usluga
            : $"{Usluga} — {Opcija}";
    }

    public sealed class OpcijaUsluge
    {
        public string Naziv { get; init; } = "";
        public decimal Cena { get; init; }
        public string Opis { get; init; } = "";
        public string PrikazCena => SalonPodaci.FormatirajCenu(Cena);
    }

    public sealed class UslugaDefinicija
    {
        public string Naziv { get; init; } = "";
        public string KratakNaziv { get; init; } = "";
        public string Opis { get; init; } = "";
        public string Ukljuceno { get; init; } = "";
        public string DetaljanOpis { get; init; } = "";
        public string PodrazumevaniRadnik { get; init; } = "";
        public List<OpcijaUsluge> Opcije { get; init; } = new();

        public bool ImaViseOpcija => Opcije.Count > 1;

        public string PrikazRasponaCene
        {
            get
            {
                if (Opcije.Count == 0) return "";
                decimal min = Opcije.Min(o => o.Cena);
                decimal max = Opcije.Max(o => o.Cena);
                return min == max
                    ? SalonPodaci.FormatirajCenu(min)
                    : $"od {SalonPodaci.FormatirajCenu(min)} do {SalonPodaci.FormatirajCenu(max)}";
            }
        }
    }

    public static class SalonPodaci
    {
        public static readonly string PodaciFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SalonLepoteMBelma");

        public static readonly string PutanjaRezervacija = Path.Combine(PodaciFolder, "rezervacije.json");
        public static readonly string PutanjaKlijenata = Path.Combine(PodaciFolder, "klijenti.json");
        public static readonly string PutanjaZaposlenih = Path.Combine(PodaciFolder, "zaposleni.json");
        public static readonly string PutanjaSlobodnihDana = Path.Combine(PodaciFolder, "slobodni_dani.json");
        public static readonly string PutanjaMysqlPodešavanja = Path.Combine(PodaciFolder, "mysql.json");
        private static readonly string PutanjaMigracije = Path.Combine(PodaciFolder, "v2_seed_done.flag");
        private static readonly string PutanjaMigracijeOdsustva = Path.Combine(PodaciFolder, "v3_odsustva_seed.flag");

        private static readonly JsonSerializerOptions JsonOpcije = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private static readonly object InitLock = new();
        private static bool _bazaInicijalizovana;

        public static void OsigurajInicijalizaciju()
        {
            if (_bazaInicijalizovana) return;
            lock (InitLock)
            {
                if (_bazaInicijalizovana) return;

                Directory.CreateDirectory(PodaciFolder);
                if (!File.Exists(PutanjaMysqlPodešavanja))
                    File.WriteAllText(PutanjaMysqlPodešavanja, JsonSerializer.Serialize(new MysqlPodešavanja(), JsonOpcije));

                using var connection = OtvoriBazu();
                foreach (var sql in new[]
                {
                    @"CREATE TABLE IF NOT EXISTS zaposleni (
                        Id VARCHAR(64) NOT NULL PRIMARY KEY,
                        Ime VARCHAR(120) NOT NULL,
                        Usluga VARCHAR(100) NOT NULL,
                        Pozicija VARCHAR(150) NOT NULL,
                        Plata DECIMAL(10,2) NOT NULL DEFAULT 0.00,
                        DatumPoslednjePovisice DATE NULL,
                        PoslednjaPovisicaIznos DECIMAL(10,2) NOT NULL DEFAULT 0.00,
                        KorisnickoIme VARCHAR(80) NOT NULL,
                        Lozinka VARCHAR(255) NOT NULL
                      ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",
                    @"CREATE TABLE IF NOT EXISTS klijenti (
                        Id VARCHAR(64) NOT NULL PRIMARY KEY,
                        Ime VARCHAR(100) NOT NULL,
                        Prezime VARCHAR(100) NOT NULL,
                        Telefon VARCHAR(40) NOT NULL,
                        Email VARCHAR(150) NOT NULL,
                        Napomena TEXT NOT NULL
                      ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",
                    @"CREATE TABLE IF NOT EXISTS rezervacije (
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
                      ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",
                    @"CREATE TABLE IF NOT EXISTS slobodni_dani (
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
                      ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
                })
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = sql;
                    command.ExecuteNonQuery();
                }

                MigrirajPostojecePodatke(connection);
                _bazaInicijalizovana = true;
            }
        }

        private static string NapraviKonekcijuString()
        {
            var envConn = Environment.GetEnvironmentVariable("SALON_MYSQL_CONNECTION");
            if (!string.IsNullOrWhiteSpace(envConn))
                return envConn;

            MysqlPodešavanja podesavanja;
            if (File.Exists(PutanjaMysqlPodešavanja))
            {
                podesavanja = JsonSerializer.Deserialize<MysqlPodešavanja>(File.ReadAllText(PutanjaMysqlPodešavanja))
                              ?? new MysqlPodešavanja();
            }
            else
            {
                podesavanja = new MysqlPodešavanja();
            }

            return new MySqlConnectionStringBuilder
            {
                Server = podesavanja.Server,
                Port = podesavanja.Port,
                Database = podesavanja.Database,
                UserID = podesavanja.User,
                Password = podesavanja.Password,
                CharacterSet = "utf8mb4",
                SslMode = MySqlSslMode.None,
                AllowPublicKeyRetrieval = true,
                ConnectionTimeout = 5
            }.ConnectionString;
        }

        private static MySqlConnection OtvoriBazu()
        {
            var connection = new MySqlConnection(NapraviKonekcijuString());
            connection.Open();
            return connection;
        }

        private static bool TabelaImaPodatke(MySqlConnection connection, string tabela)
        {
            using var check = connection.CreateCommand();
            check.CommandText = $"SELECT EXISTS(SELECT 1 FROM {tabela} LIMIT 1)";
            return Convert.ToInt32(check.ExecuteScalar()) != 0;
        }

        private static bool TabelaPostoji(MySqlConnection connection, string tabela)
        {
            using var check = connection.CreateCommand();
            check.CommandText = "SELECT EXISTS(SELECT 1 FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name = @t)";
            check.Parameters.AddWithValue("@t", tabela);
            return Convert.ToInt32(check.ExecuteScalar()) != 0;
        }

        private static List<(string Id, T Stavka)> UcitajLegacyJsonTabelu<T>(MySqlConnection connection, string tabela)
        {
            var rezultat = new List<(string Id, T Stavka)>();
            if (!TabelaPostoji(connection, tabela)) return rezultat;

            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT Id, Podaci FROM {tabela} ORDER BY Id";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                string id = reader.GetString(0);
                var stavka = JsonSerializer.Deserialize<T>(reader.GetString(1));
                if (stavka != null) rezultat.Add((id, stavka));
            }
            return rezultat;
        }

        private static List<T> UcitajJsonFajl<T>(string putanja)
        {
            if (!File.Exists(putanja)) return new List<T>();
            try
            {
                return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(putanja)) ?? new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }

        private static void MigrirajPostojecePodatke(MySqlConnection connection)
        {
            if (!TabelaImaPodatke(connection, "zaposleni"))
            {
                var legacy = UcitajLegacyJsonTabelu<Zaposleni>(connection, "app_zaposleni")
                    .Select(x => { if (string.IsNullOrWhiteSpace(x.Stavka.Id)) x.Stavka.Id = x.Id; return x.Stavka; })
                    .ToList();
                var izvor = legacy.Count > 0 ? legacy : UcitajJsonFajl<Zaposleni>(PutanjaZaposlenih);
                if (izvor.Count > 0) SacuvajZaposleneInternal(connection, izvor);
            }

            if (!TabelaImaPodatke(connection, "rezervacije"))
            {
                var legacy = UcitajLegacyJsonTabelu<Rezervacija>(connection, "app_rezervacije")
                    .Select(x => { if (string.IsNullOrWhiteSpace(x.Stavka.Id)) x.Stavka.Id = x.Id; return x.Stavka; })
                    .ToList();
                var izvor = legacy.Count > 0 ? legacy : UcitajJsonFajl<Rezervacija>(PutanjaRezervacija);
                if (izvor.Count > 0) SacuvajRezervacijeInternal(connection, izvor.Select(DopuniPodatkeRezervacije).ToList());
            }

            if (!TabelaImaPodatke(connection, "klijenti"))
            {
                var legacy = UcitajLegacyJsonTabelu<KlijentSalon>(connection, "app_klijenti")
                    .Select(x => { x.Stavka.Id = string.IsNullOrWhiteSpace(x.Id) ? Guid.NewGuid().ToString("N") : x.Id; return x.Stavka; })
                    .ToList();
                var izvor = legacy.Count > 0 ? legacy : UcitajJsonFajl<KlijentSalon>(PutanjaKlijenata);
                if (izvor.Count > 0) SacuvajKlijenteInternal(connection, izvor);
            }

            if (!TabelaImaPodatke(connection, "slobodni_dani"))
            {
                var legacy = UcitajLegacyJsonTabelu<ZahtevZaSlobodneDane>(connection, "app_slobodnidani")
                    .Select(x => { if (string.IsNullOrWhiteSpace(x.Stavka.Id)) x.Stavka.Id = x.Id; return x.Stavka; })
                    .ToList();
                var izvor = legacy.Count > 0 ? legacy : UcitajJsonFajl<ZahtevZaSlobodneDane>(PutanjaSlobodnihDana);
                if (izvor.Count > 0) SacuvajSlobodneDaneInternal(connection, izvor);
            }
        }

        private static void ObrisiNepostojeceIdove(MySqlConnection connection, MySqlTransaction transaction, string tabela, HashSet<string> aktivniIdovi)
        {
            if (aktivniIdovi.Count == 0)
            {
                using var clear = connection.CreateCommand();
                clear.Transaction = transaction;
                clear.CommandText = $"DELETE FROM {tabela}";
                clear.ExecuteNonQuery();
                return;
            }

            var parametri = new List<string>(aktivniIdovi.Count);
            using var cmd = connection.CreateCommand();
            cmd.Transaction = transaction;
            int idx = 0;
            foreach (var id in aktivniIdovi)
            {
                string imeParam = $"@id{idx++}";
                parametri.Add(imeParam);
                cmd.Parameters.AddWithValue(imeParam, id);
            }
            cmd.CommandText = $"DELETE FROM {tabela} WHERE Id NOT IN ({string.Join(", ", parametri)})";
            cmd.ExecuteNonQuery();
        }

        public static readonly List<UslugaDefinicija> KatalogUsluga = new()
        {
            new UslugaDefinicija
            {
                Naziv = "Šišanje",
                KratakNaziv = "Šišanje",
                Opis = "Pranje, precizno šišanje i oblikovanje frizure",
                Ukljuceno = "pranje kose + šišanje + feniranje.",
                DetaljanOpis = "Pranje kose, precizno šišanje prema obliku lica i završno oblikovanje (feniranje).",
                PodrazumevaniRadnik = "Sara Petrović",
                Opcije = new List<OpcijaUsluge>
                {
                    new() { Naziv = "Šišanje i oblikovanje", Cena = 1800, Opis = "Pranje kose, šišanje i završno oblikovanje (feniranje)" }
                }
            },
            new UslugaDefinicija
            {
                Naziv = "Feniranje",
                KratakNaziv = "Feniranje",
                Opis = "Feniranje na ravno, talase ili volumen",
                Ukljuceno = "pranje kose + zaštita od toplote + feniranje.",
                DetaljanOpis = "Feniranje na ravno, blage talase ili volumen, uz zaglađivanje i sjaj na kraju.",
                PodrazumevaniRadnik = "Lejla Kovačević",
                Opcije = new List<OpcijaUsluge>
                {
                    new() { Naziv = "Klasično feniranje", Cena = 1200, Opis = "Pranje, zaštita od toplote i oblikovanje fenom" }
                }
            },
            new UslugaDefinicija
            {
                Naziv = "Farbanje kose",
                KratakNaziv = "Farbanje",
                Opis = "Profesionalno bojenje kose — farba ili pramenovi",
                Ukljuceno = "konsultacija i nijansiranje + farbanje + pranje kose + maska/nega + feniranje.",
                DetaljanOpis = "Profesionalno bojenje kose (farba, izrastak ili pramenovi), pakovanje za oporavak i završno sušenje/stilizovanje.",
                PodrazumevaniRadnik = "Amina Hadžić",
                Opcije = new List<OpcijaUsluge>
                {
                    new() { Naziv = "Farba", Cena = 4500, Opis = "Kompletno farbanje kose kvalitetnom farbom" },
                    new() { Naziv = "Pramenovi", Cena = 6800, Opis = "Izvlačenje pramenova sa prelivom i negom" }
                }
            },
            new UslugaDefinicija
            {
                Naziv = "Manikir",
                KratakNaziv = "Manikir",
                Opis = "Gel lak, korekcija ili izlivanje noktiju",
                Ukljuceno = "obrada noktiju i zanoktica + oblikovanje + baza/gel lak ili korekcija + ulje za zanoktice.",
                DetaljanOpis = "Kompletna nega ruku i noktiju — gel lak, korekcija ili izlivanje noktiju, uz završnu hidrataciju.",
                PodrazumevaniRadnik = "Ema Nikolić",
                Opcije = new List<OpcijaUsluge>
                {
                    new() { Naziv = "Gel lak", Cena = 1800, Opis = "Priprema nokatne ploče i dugotrajni gel lak" },
                    new() { Naziv = "Korekcija", Cena = 2300, Opis = "Dopuna i oblikovanje geliranih noktiju" },
                    new() { Naziv = "Izlivanje", Cena = 3500, Opis = "Kompletno izlivanje i modeliranje gelom" }
                }
            },
            new UslugaDefinicija
            {
                Naziv = "Pedikir",
                KratakNaziv = "Pedikir",
                Opis = "Kompletan estetski tretman i nega stopala",
                Ukljuceno = "kupka za stopala + obrada peta i zanoktica + piling/nega + lakiranje ili obrada po želji.",
                DetaljanOpis = "Kompletan estetski tretman i nega stopala, uklanjanje zadebljanja i završna nega kremom.",
                PodrazumevaniRadnik = "Mina Jovanović",
                Opcije = new List<OpcijaUsluge>
                {
                    new() { Naziv = "Estetski pedikir", Cena = 2500, Opis = "Nega stopala, oblikovanje i lakiranje noktiju" }
                }
            }
        };

        public static string FormatirajCenu(decimal iznos)
        {
            return $"{iznos:N0}".Replace(",", ".") + " RSD";
        }

        public static string NormalizujUslugu(string naziv)
        {
            if (string.IsNullOrWhiteSpace(naziv)) return "";
            string cisto = naziv.Split('·')[0].Trim();
            string malo = cisto.ToLowerInvariant();
            if (malo.Contains("šiš") || malo.Contains("sis")) return "Šišanje";
            if (malo.Contains("fen")) return "Feniranje";
            if (malo.Contains("farb") || malo.Contains("pramen")) return "Farbanje kose";
            if (malo.Contains("manik") || malo.Contains("gel") || malo.Contains("korek") || malo.Contains("izliv")) return "Manikir";
            if (malo.Contains("pedik")) return "Pedikir";
            return cisto;
        }

        public static string PronadjiRadnikaZaUslugu(string usluga)
        {
            string norm = NormalizujUslugu(usluga);
            var zaposleni = UcitajZaposlene();
            var z = zaposleni.FirstOrDefault(x => string.Equals(x.Usluga, norm, StringComparison.OrdinalIgnoreCase));
            if (z != null) return z.Ime;
            var def = KatalogUsluga.FirstOrDefault(u => string.Equals(u.Naziv, norm, StringComparison.OrdinalIgnoreCase));
            return def?.PodrazumevaniRadnik ?? "";
        }

        public static void OsigurajPocetnePodatke()
        {
            OsigurajInicijalizaciju();

            // 1. Zaposleni
            var zaposleni = UcitajZaposlene();
            if (zaposleni.Count == 0)
            {
                zaposleni = NapraviPocetneZaposlene();
                SacuvajZaposlene(zaposleni);
            }
            else
            {
                bool izmenjeniNalozi = false;
                var podrazumevani = NapraviPocetneZaposlene();
                foreach (var z in zaposleni)
                {
                    if (string.IsNullOrWhiteSpace(z.KorisnickoIme) || string.IsNullOrWhiteSpace(z.Lozinka))
                    {
                        var sablon = podrazumevani.FirstOrDefault(p =>
                            p.Id == z.Id || string.Equals(p.Ime, z.Ime, StringComparison.OrdinalIgnoreCase));
                        string prvoIme = (z.Ime.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "radnik")
                            .ToLowerInvariant()
                            .Replace("č", "c").Replace("ć", "c").Replace("š", "s").Replace("đ", "dj").Replace("ž", "z");
                        if (string.IsNullOrWhiteSpace(z.KorisnickoIme))
                            z.KorisnickoIme = sablon?.KorisnickoIme ?? prvoIme;
                        if (string.IsNullOrWhiteSpace(z.Lozinka))
                            z.Lozinka = sablon?.Lozinka ?? "1707005";
                        izmenjeniNalozi = true;
                    }
                }
                if (izmenjeniNalozi) SacuvajZaposlene(zaposleni);
            }

            // 2. Rezervacije
            var rezervacije = UcitajRezervacije();
            if (rezervacije.Count == 0)
            {
                SacuvajRezervacije(NapraviPocetneRezervacije());
            }
            else
            {
                bool izmenjeno = false;
                for (int i = 0; i < rezervacije.Count; i++)
                {
                    var pre = rezervacije[i];
                    if (string.IsNullOrWhiteSpace(pre.Id) ||
                        string.IsNullOrWhiteSpace(pre.Radnik) ||
                        pre.Cena <= 0 ||
                        string.IsNullOrWhiteSpace(pre.Opcija))
                    {
                        rezervacije[i] = DopuniPodatkeRezervacije(pre);
                        izmenjeno = true;
                    }
                }
                if (izmenjeno) SacuvajRezervacije(rezervacije);
            }

            // 3. Klijenti
            if (UcitajKlijente().Count == 0)
            {
                SacuvajKlijente(NapraviPocetneKlijente());
            }

            // 4. Zahtevi za slobodne dane
            if (UcitajSlobodneDane().Count == 0)
            {
                SacuvajSlobodneDane(NapraviPocetneZahteveOdsustva());
            }
        }

        private static Rezervacija DopuniPodatkeRezervacije(Rezervacija r)
        {
            if (string.IsNullOrWhiteSpace(r.Id)) r.Id = Guid.NewGuid().ToString("N");
            string normUsluga = NormalizujUslugu(r.Usluga);
            var def = KatalogUsluga.FirstOrDefault(u => string.Equals(u.Naziv, normUsluga, StringComparison.OrdinalIgnoreCase));
            if (def != null)
            {
                r.Usluga = def.Naziv;
                if (string.IsNullOrWhiteSpace(r.Radnik))
                    r.Radnik = def.PodrazumevaniRadnik;
                if (string.IsNullOrWhiteSpace(r.Opcija))
                {
                    string uMalo = (r.Usluga + " " + r.Opcija).ToLowerInvariant();
                    var match = def.Opcije.FirstOrDefault(o => uMalo.Contains(o.Naziv.ToLowerInvariant()));
                    r.Opcija = (match ?? def.Opcije[0]).Naziv;
                }
                if (r.Cena <= 0)
                {
                    var op = def.Opcije.FirstOrDefault(o => string.Equals(o.Naziv, r.Opcija, StringComparison.OrdinalIgnoreCase)) ?? def.Opcije[0];
                    r.Cena = op.Cena;
                }
            }
            if (string.IsNullOrWhiteSpace(r.Status)) r.Status = "Na čekanju";
            return r;
        }

        public static List<Zaposleni> UcitajZaposlene()
        {
            OsigurajInicijalizaciju();
            using var connection = OtvoriBazu();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT Id, Ime, Usluga, Pozicija, Plata, DatumPoslednjePovisice,
                                           PoslednjaPovisicaIznos, KorisnickoIme, Lozinka
                                    FROM zaposleni
                                    ORDER BY Id";
            using var reader = command.ExecuteReader();
            var rezultat = new List<Zaposleni>();
            while (reader.Read())
            {
                rezultat.Add(new Zaposleni
                {
                    Id = reader.GetString(0),
                    Ime = reader.GetString(1),
                    Usluga = reader.GetString(2),
                    Pozicija = reader.GetString(3),
                    Plata = reader.GetDecimal(4),
                    DatumPoslednjePovisice = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    PoslednjaPovisicaIznos = reader.GetDecimal(6),
                    KorisnickoIme = reader.GetString(7),
                    Lozinka = reader.GetString(8)
                });
            }
            return rezultat;
        }

        public static void SacuvajZaposlene(List<Zaposleni> podaci)
        {
            OsigurajInicijalizaciju();
            using var connection = OtvoriBazu();
            SacuvajZaposleneInternal(connection, podaci);
        }

        private static void SacuvajZaposleneInternal(MySqlConnection connection, List<Zaposleni> podaci)
        {
            using var transaction = connection.BeginTransaction();
            var aktivniIdovi = new HashSet<string>(StringComparer.Ordinal);
            foreach (var z in podaci)
            {
                if (string.IsNullOrWhiteSpace(z.Id)) z.Id = Guid.NewGuid().ToString("N");
                aktivniIdovi.Add(z.Id);

                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = @"INSERT INTO zaposleni
                    (Id, Ime, Usluga, Pozicija, Plata, DatumPoslednjePovisice, PoslednjaPovisicaIznos, KorisnickoIme, Lozinka)
                    VALUES (@id, @ime, @usluga, @pozicija, @plata, @datumPov, @iznosPov, @korIme, @lozinka)
                    ON DUPLICATE KEY UPDATE
                      Ime = VALUES(Ime),
                      Usluga = VALUES(Usluga),
                      Pozicija = VALUES(Pozicija),
                      Plata = VALUES(Plata),
                      DatumPoslednjePovisice = VALUES(DatumPoslednjePovisice),
                      PoslednjaPovisicaIznos = VALUES(PoslednjaPovisicaIznos),
                      KorisnickoIme = VALUES(KorisnickoIme),
                      Lozinka = VALUES(Lozinka)";
                command.Parameters.AddWithValue("@id", z.Id);
                command.Parameters.AddWithValue("@ime", z.Ime ?? "");
                command.Parameters.AddWithValue("@usluga", z.Usluga ?? "");
                command.Parameters.AddWithValue("@pozicija", z.Pozicija ?? "");
                command.Parameters.AddWithValue("@plata", z.Plata);
                command.Parameters.AddWithValue("@datumPov", z.DatumPoslednjePovisice.HasValue ? z.DatumPoslednjePovisice.Value.Date : DBNull.Value);
                command.Parameters.AddWithValue("@iznosPov", z.PoslednjaPovisicaIznos);
                command.Parameters.AddWithValue("@korIme", z.KorisnickoIme ?? "");
                command.Parameters.AddWithValue("@lozinka", z.Lozinka ?? "");
                command.ExecuteNonQuery();
            }
            ObrisiNepostojeceIdove(connection, transaction, "zaposleni", aktivniIdovi);
            transaction.Commit();
        }

        public static List<Rezervacija> UcitajRezervacije()
        {
            OsigurajInicijalizaciju();
            using var connection = OtvoriBazu();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT Id, Ime, Telefon, Usluga, Opcija, Cena, Radnik, Datum, Vreme, Status
                                    FROM rezervacije
                                    ORDER BY Datum, Vreme, Id";
            using var reader = command.ExecuteReader();
            var rezultat = new List<Rezervacija>();
            while (reader.Read())
            {
                rezultat.Add(new Rezervacija
                {
                    Id = reader.GetString(0),
                    Ime = reader.GetString(1),
                    Telefon = reader.GetString(2),
                    Usluga = reader.GetString(3),
                    Opcija = reader.GetString(4),
                    Cena = reader.GetDecimal(5),
                    Radnik = reader.GetString(6),
                    Datum = reader.GetDateTime(7),
                    Vreme = reader.GetString(8),
                    Status = reader.GetString(9)
                });
            }
            return rezultat;
        }

        public static void SacuvajRezervacije(List<Rezervacija> podaci)
        {
            OsigurajInicijalizaciju();
            using var connection = OtvoriBazu();
            SacuvajRezervacijeInternal(connection, podaci);
        }

        private static void SacuvajRezervacijeInternal(MySqlConnection connection, List<Rezervacija> podaci)
        {
            using var transaction = connection.BeginTransaction();
            var aktivniIdovi = new HashSet<string>(StringComparer.Ordinal);
            foreach (var r in podaci)
            {
                if (string.IsNullOrWhiteSpace(r.Id)) r.Id = Guid.NewGuid().ToString("N");
                aktivniIdovi.Add(r.Id);

                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = @"INSERT INTO rezervacije
                    (Id, Ime, Telefon, Usluga, Opcija, Cena, Radnik, Datum, Vreme, Status)
                    VALUES (@id, @ime, @tel, @usluga, @opcija, @cena, @radnik, @datum, @vreme, @status)
                    ON DUPLICATE KEY UPDATE
                      Ime = VALUES(Ime),
                      Telefon = VALUES(Telefon),
                      Usluga = VALUES(Usluga),
                      Opcija = VALUES(Opcija),
                      Cena = VALUES(Cena),
                      Radnik = VALUES(Radnik),
                      Datum = VALUES(Datum),
                      Vreme = VALUES(Vreme),
                      Status = VALUES(Status)";
                command.Parameters.AddWithValue("@id", r.Id);
                command.Parameters.AddWithValue("@ime", r.Ime ?? "");
                command.Parameters.AddWithValue("@tel", r.Telefon ?? "");
                command.Parameters.AddWithValue("@usluga", r.Usluga ?? "");
                command.Parameters.AddWithValue("@opcija", r.Opcija ?? "");
                command.Parameters.AddWithValue("@cena", r.Cena);
                command.Parameters.AddWithValue("@radnik", r.Radnik ?? "");
                command.Parameters.AddWithValue("@datum", r.Datum.Date);
                command.Parameters.AddWithValue("@vreme", r.Vreme ?? "");
                command.Parameters.AddWithValue("@status", string.IsNullOrWhiteSpace(r.Status) ? "Na čekanju" : r.Status);
                command.ExecuteNonQuery();
            }
            ObrisiNepostojeceIdove(connection, transaction, "rezervacije", aktivniIdovi);
            transaction.Commit();
        }

        public static List<KlijentSalon> UcitajKlijente()
        {
            OsigurajInicijalizaciju();
            using var connection = OtvoriBazu();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT Id, Ime, Prezime, Telefon, Email, Napomena
                                    FROM klijenti
                                    ORDER BY Ime, Prezime, Id";
            using var reader = command.ExecuteReader();
            var rezultat = new List<KlijentSalon>();
            while (reader.Read())
            {
                rezultat.Add(new KlijentSalon
                {
                    Id = reader.GetString(0),
                    Ime = reader.GetString(1),
                    Prezime = reader.GetString(2),
                    Telefon = reader.GetString(3),
                    Email = reader.GetString(4),
                    Napomena = reader.GetString(5)
                });
            }
            return rezultat;
        }

        public static void SacuvajKlijente(List<KlijentSalon> podaci)
        {
            OsigurajInicijalizaciju();
            using var connection = OtvoriBazu();
            SacuvajKlijenteInternal(connection, podaci);
        }

        private static void SacuvajKlijenteInternal(MySqlConnection connection, List<KlijentSalon> podaci)
        {
            using var transaction = connection.BeginTransaction();
            var aktivniIdovi = new HashSet<string>(StringComparer.Ordinal);
            foreach (var k in podaci)
            {
                if (string.IsNullOrWhiteSpace(k.Id)) k.Id = Guid.NewGuid().ToString("N");
                aktivniIdovi.Add(k.Id);

                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = @"INSERT INTO klijenti
                    (Id, Ime, Prezime, Telefon, Email, Napomena)
                    VALUES (@id, @ime, @prezime, @tel, @email, @napomena)
                    ON DUPLICATE KEY UPDATE
                      Ime = VALUES(Ime),
                      Prezime = VALUES(Prezime),
                      Telefon = VALUES(Telefon),
                      Email = VALUES(Email),
                      Napomena = VALUES(Napomena)";
                command.Parameters.AddWithValue("@id", k.Id);
                command.Parameters.AddWithValue("@ime", k.Ime ?? "");
                command.Parameters.AddWithValue("@prezime", k.Prezime ?? "");
                command.Parameters.AddWithValue("@tel", k.Telefon ?? "");
                command.Parameters.AddWithValue("@email", k.Email ?? "");
                command.Parameters.AddWithValue("@napomena", k.Napomena ?? "");
                command.ExecuteNonQuery();
            }
            ObrisiNepostojeceIdove(connection, transaction, "klijenti", aktivniIdovi);
            transaction.Commit();
        }

        public static List<ZahtevZaSlobodneDane> UcitajSlobodneDane()
        {
            OsigurajInicijalizaciju();
            using var connection = OtvoriBazu();
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT Id, RadnikId, RadnikIme, Usluga, DatumOd, DatumDo,
                                           Razlog, Status, DatumSlanja, KomentarAdmina
                                    FROM slobodni_dani
                                    ORDER BY DatumOd, Id";
            using var reader = command.ExecuteReader();
            var rezultat = new List<ZahtevZaSlobodneDane>();
            while (reader.Read())
            {
                rezultat.Add(new ZahtevZaSlobodneDane
                {
                    Id = reader.GetString(0),
                    RadnikId = reader.GetString(1),
                    RadnikIme = reader.GetString(2),
                    Usluga = reader.GetString(3),
                    DatumOd = reader.GetDateTime(4),
                    DatumDo = reader.GetDateTime(5),
                    Razlog = reader.GetString(6),
                    Status = reader.GetString(7),
                    DatumSlanja = reader.GetDateTime(8),
                    KomentarAdmina = reader.GetString(9)
                });
            }
            return rezultat;
        }

        public static void SacuvajSlobodneDane(List<ZahtevZaSlobodneDane> podaci)
        {
            OsigurajInicijalizaciju();
            using var connection = OtvoriBazu();
            SacuvajSlobodneDaneInternal(connection, podaci);
        }

        private static void SacuvajSlobodneDaneInternal(MySqlConnection connection, List<ZahtevZaSlobodneDane> podaci)
        {
            using var transaction = connection.BeginTransaction();
            var aktivniIdovi = new HashSet<string>(StringComparer.Ordinal);
            foreach (var s in podaci)
            {
                if (string.IsNullOrWhiteSpace(s.Id)) s.Id = Guid.NewGuid().ToString("N");
                aktivniIdovi.Add(s.Id);

                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = @"INSERT INTO slobodni_dani
                    (Id, RadnikId, RadnikIme, Usluga, DatumOd, DatumDo, Razlog, Status, DatumSlanja, KomentarAdmina)
                    VALUES (@id, @radnikId, @radnikIme, @usluga, @datumOd, @datumDo, @razlog, @status, @datumSlanja, @komentar)
                    ON DUPLICATE KEY UPDATE
                      RadnikId = VALUES(RadnikId),
                      RadnikIme = VALUES(RadnikIme),
                      Usluga = VALUES(Usluga),
                      DatumOd = VALUES(DatumOd),
                      DatumDo = VALUES(DatumDo),
                      Razlog = VALUES(Razlog),
                      Status = VALUES(Status),
                      DatumSlanja = VALUES(DatumSlanja),
                      KomentarAdmina = VALUES(KomentarAdmina)";
                command.Parameters.AddWithValue("@id", s.Id);
                command.Parameters.AddWithValue("@radnikId", s.RadnikId ?? "");
                command.Parameters.AddWithValue("@radnikIme", s.RadnikIme ?? "");
                command.Parameters.AddWithValue("@usluga", s.Usluga ?? "");
                command.Parameters.AddWithValue("@datumOd", s.DatumOd.Date);
                command.Parameters.AddWithValue("@datumDo", s.DatumDo.Date);
                command.Parameters.AddWithValue("@razlog", s.Razlog ?? "");
                command.Parameters.AddWithValue("@status", string.IsNullOrWhiteSpace(s.Status) ? "Na čekanju" : s.Status);
                command.Parameters.AddWithValue("@datumSlanja", s.DatumSlanja);
                command.Parameters.AddWithValue("@komentar", s.KomentarAdmina ?? "");
                command.ExecuteNonQuery();
            }
            ObrisiNepostojeceIdove(connection, transaction, "slobodni_dani", aktivniIdovi);
            transaction.Commit();
        }

        public static bool JeRadnikNaOdsustvu(string radnikIme, DateTime datum, out ZahtevZaSlobodneDane? odsustvo)
        {
            var d = datum.Date;
            odsustvo = UcitajSlobodneDane().FirstOrDefault(z =>
                z.Status == "Odobreno" &&
                string.Equals(z.RadnikIme, radnikIme, StringComparison.OrdinalIgnoreCase) &&
                d >= z.DatumOd.Date &&
                d <= z.DatumDo.Date);
            return odsustvo != null;
        }

        public static string NazivDanaSrpski(DateTime datum)
        {
            return datum.DayOfWeek switch
            {
                DayOfWeek.Monday => "Pon",
                DayOfWeek.Tuesday => "Uto",
                DayOfWeek.Wednesday => "Sre",
                DayOfWeek.Thursday => "Čet",
                DayOfWeek.Friday => "Pet",
                DayOfWeek.Saturday => "Sub",
                _ => "Ned"
            };
        }

        private static List<ZahtevZaSlobodneDane> NapraviPocetneZahteveOdsustva()
        {
            DateTime danas = DateTime.Today;
            return new List<ZahtevZaSlobodneDane>
            {
                new ZahtevZaSlobodneDane
                {
                    Id = Guid.NewGuid().ToString("N"),
                    RadnikId = "z2",
                    RadnikIme = "Mina Jovanović",
                    Usluga = "Pedikir",
                    DatumOd = danas.AddDays(6),
                    DatumDo = danas.AddDays(7),
                    Razlog = "Porodična proslava i putovanje za vikend.",
                    Status = "Na čekanju",
                    DatumSlanja = DateTime.Now.AddHours(-3),
                    KomentarAdmina = ""
                },
                new ZahtevZaSlobodneDane
                {
                    Id = Guid.NewGuid().ToString("N"),
                    RadnikId = "z4",
                    RadnikIme = "Lejla Kovačević",
                    Usluga = "Feniranje",
                    DatumOd = danas.AddDays(9),
                    DatumDo = danas.AddDays(9),
                    Razlog = "Zakazan lekarski pregled u jutarnjim satima.",
                    Status = "Odobreno",
                    DatumSlanja = DateTime.Now.AddDays(-1),
                    KomentarAdmina = "Odobreno, zamena obezbeđena."
                }
            };
        }

        private static List<Zaposleni> NapraviPocetneZaposlene() => new()
        {
            new Zaposleni { Id = "z1", Ime = "Sara Petrović", Usluga = "Šišanje", Pozicija = "Frizerka — šišanje", Plata = 75000, KorisnickoIme = "sara", Lozinka = "1001" },
            new Zaposleni { Id = "z2", Ime = "Mina Jovanović", Usluga = "Pedikir", Pozicija = "Estetičarka — pedikir", Plata = 68000, KorisnickoIme = "mina", Lozinka = "1002" },
            new Zaposleni { Id = "z3", Ime = "Amina Hadžić", Usluga = "Farbanje kose", Pozicija = "Koloristkinja — farbanje", Plata = 85000, KorisnickoIme = "amina", Lozinka = "1003" },
            new Zaposleni { Id = "z4", Ime = "Lejla Kovačević", Usluga = "Feniranje", Pozicija = "Frizerka — feniranje", Plata = 65000, KorisnickoIme = "lejla", Lozinka = "1004" },
            new Zaposleni { Id = "z5", Ime = "Ema Nikolić", Usluga = "Manikir", Pozicija = "Manikir tehničar", Plata = 72000, KorisnickoIme = "ema", Lozinka = "1005" }
        };

        private static List<KlijentSalon> NapraviPocetneKlijente() => new()
        {
            new KlijentSalon { Ime = "Milica", Prezime = "Stanković", Telefon = "0641122334", Email = "milica.stankovic@gmail.com", Napomena = "Preferira jutarnje termine" },
            new KlijentSalon { Ime = "Jovana", Prezime = "Marković", Telefon = "0632233445", Email = "jovana.markovic@gmail.com", Napomena = "Redovan gel lak" },
            new KlijentSalon { Ime = "Nina", Prezime = "Đorđević", Telefon = "0653344556", Email = "nina.djordjevic@gmail.com", Napomena = "Topli tonovi pramenova" },
            new KlijentSalon { Ime = "Tijana", Prezime = "Ristić", Telefon = "0604455667", Email = "tijana.ristic@gmail.com", Napomena = "Osetljivo teme" },
            new KlijentSalon { Ime = "Selma", Prezime = "Bulić", Telefon = "0625566778", Email = "selma.bulic@gmail.com", Napomena = "Stalni klijent" },
            new KlijentSalon { Ime = "Teodora", Prezime = "Savić", Telefon = "0616677889", Email = "teodora.savic@gmail.com", Napomena = "Izlivanje badem oblik" },
            new KlijentSalon { Ime = "Hana", Prezime = "Džanković", Telefon = "0647788990", Email = "hana.dzankovic@gmail.com", Napomena = "Talasi prilikom feniranja" },
            new KlijentSalon { Ime = "Anđela", Prezime = "Pavlović", Telefon = "0638899001", Email = "andjela.pavlovic@gmail.com", Napomena = "Estetski pedikir jednom mesečno" }
        };

        private static List<Rezervacija> NapraviPocetneRezervacije()
        {
            DateTime danas = DateTime.Today;
            var lista = new List<Rezervacija>();

            void Dodaj(string radnik, string usluga, string opcija, decimal cena,
                (string ime, string tel, int danOffset, string vreme, string status)[] stavke)
            {
                foreach (var s in stavke)
                {
                    lista.Add(new Rezervacija
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        Ime = s.ime,
                        Telefon = s.tel,
                        Usluga = usluga,
                        Opcija = opcija,
                        Cena = cena,
                        Radnik = radnik,
                        Datum = danas.AddDays(s.danOffset),
                        Vreme = s.vreme,
                        Status = s.status
                    });
                }
            }

            // 1. Šišanje — Sara Petrović (10 različitih klijenata)
            Dodaj("Sara Petrović", "Šišanje", "Šišanje i oblikovanje", 1800, new[]
            {
                ("Milica Stanković", "0641122334", 0, "09:00", "Potvrđeno"),
                ("Katarina Ilić", "0602145678", 0, "11:00", "Potvrđeno"),
                ("Marija Popović", "0633256789", 0, "14:00", "Na čekanju"),
                ("Dunja Simić", "0654367890", 1, "10:00", "Potvrđeno"),
                ("Nevena Kostić", "0615478901", 1, "13:00", "Na čekanju"),
                ("Ivana Lazić", "0626589012", 2, "09:30", "Potvrđeno"),
                ("Sanja Krstić", "0647690123", 2, "15:00", "Na čekanju"),
                ("Bojana Todorović", "0608701234", 3, "11:30", "Potvrđeno"),
                ("Aleksandra Milić", "0639812345", 3, "16:00", "Na čekanju"),
                ("Jelena Filipović", "0651923456", 4, "12:00", "Potvrđeno")
            });

            // 2. Pedikir — Mina Jovanović (10 različitih klijenata)
            Dodaj("Mina Jovanović", "Pedikir", "Estetski pedikir", 2500, new[]
            {
                ("Anđela Pavlović", "0638899001", 0, "10:00", "Potvrđeno"),
                ("Tamara Živković", "0642345671", 0, "13:30", "Potvrđeno"),
                ("Zorana Mitić", "0603456782", 1, "09:00", "Na čekanju"),
                ("Maja Vasić", "0624567893", 1, "12:00", "Potvrđeno"),
                ("Nataša Rakić", "0615678904", 1, "15:30", "Na čekanju"),
                ("Dragana Đukić", "0656789015", 2, "10:30", "Potvrđeno"),
                ("Vesna Tomić", "0637890126", 2, "14:00", "Potvrđeno"),
                ("Snežana Babić", "0648901237", 3, "09:30", "Na čekanju"),
                ("Gordana Stošić", "0609012348", 3, "13:00", "Potvrđeno"),
                ("Biljana Korać", "0621123459", 4, "11:00", "Na čekanju")
            });

            // 3. Farbanje kose — Amina Hadžić (10 različitih klijenata, Farba 4.500 i Pramenovi 6.800)
            var farbanjePodaci = new (string ime, string tel, int dan, string vreme, string status, string opcija, decimal cena)[]
            {
                ("Nina Đorđević", "0653344556", 0, "09:30", "Potvrđeno", "Pramenovi", 6800),
                ("Tijana Ristić", "0604455667", 0, "12:30", "Potvrđeno", "Farba", 4500),
                ("Amela Kujević", "0632231144", 1, "10:00", "Na čekanju", "Pramenovi", 6800),
                ("Jasmina Muratović", "0643342255", 1, "14:00", "Potvrđeno", "Farba", 4500),
                ("Edina Zuković", "0624453366", 2, "09:00", "Potvrđeno", "Pramenovi", 6800),
                ("Lana Bogdanović", "0615564477", 2, "13:00", "Na čekanju", "Farba", 4500),
                ("Una Milošević", "0656675588", 3, "10:30", "Potvrđeno", "Farba", 4500),
                ("Merima Halilović", "0607786699", 3, "14:30", "Na čekanju", "Pramenovi", 6800),
                ("Irma Suljić", "0638897700", 4, "09:30", "Potvrđeno", "Pramenovi", 6800),
                ("Dina Čolović", "0649908811", 4, "13:30", "Na čekanju", "Farba", 4500)
            };
            foreach (var f in farbanjePodaci)
            {
                lista.Add(new Rezervacija
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Ime = f.ime,
                    Telefon = f.tel,
                    Usluga = "Farbanje kose",
                    Opcija = f.opcija,
                    Cena = f.cena,
                    Radnik = "Amina Hadžić",
                    Datum = danas.AddDays(f.dan),
                    Vreme = f.vreme,
                    Status = f.status
                });
            }

            // 4. Feniranje — Lejla Kovačević (10 različitih klijenata)
            Dodaj("Lejla Kovačević", "Feniranje", "Klasično feniranje", 1200, new[]
            {
                ("Hana Džanković", "0647788990", 0, "10:30", "Potvrđeno"),
                ("Selma Bulić", "0625566778", 0, "13:00", "Potvrđeno"),
                ("Ilma Zenović", "0636554333", 0, "15:30", "Na čekanju"),
                ("Almasa Bogucanin", "0605678990", 1, "11:00", "Potvrđeno"),
                ("Nadja Petrović", "0612233991", 1, "16:00", "Na čekanju"),
                ("Minela Kurtagić", "0653344882", 2, "10:00", "Potvrđeno"),
                ("Ajla Ibrahimović", "0644455773", 2, "15:30", "Potvrđeno"),
                ("Melisa Numanović", "0625566664", 3, "12:00", "Na čekanju"),
                ("Dalila Bešić", "0636677555", 4, "10:00", "Potvrđeno"),
                ("Adna Hasanović", "0607788446", 4, "14:30", "Na čekanju")
            });

            // 5. Manikir — Ema Nikolić (10 različitih klijenata, Gel lak 1.800, Korekcija 2.300, Izlivanje 3.500)
            var manikirPodaci = new (string ime, string tel, int dan, string vreme, string status, string opcija, decimal cena)[]
            {
                ("Jovana Marković", "0632233445", 0, "09:00", "Potvrđeno", "Gel lak", 1800),
                ("Teodora Savić", "0616677889", 0, "11:30", "Potvrđeno", "Izlivanje", 3500),
                ("Kristina Novaković", "0641239876", 0, "15:00", "Na čekanju", "Korekcija", 2300),
                ("Sofija Obradović", "0602348765", 1, "09:30", "Potvrđeno", "Gel lak", 1800),
                ("Isidora Đokić", "0623457654", 1, "13:00", "Na čekanju", "Izlivanje", 3500),
                ("Andrea Vujić", "0654566543", 2, "11:00", "Potvrđeno", "Korekcija", 2300),
                ("Mia Radovanović", "0635675432", 2, "14:30", "Potvrđeno", "Gel lak", 1800),
                ("Nađa Ćosić", "0646784321", 3, "10:00", "Na čekanju", "Korekcija", 2300),
                ("Petra Milutinović", "0617893210", 3, "15:00", "Potvrđeno", "Izlivanje", 3500),
                ("Emilija Stevanović", "0608902109", 4, "12:30", "Na čekanju", "Gel lak", 1800)
            };
            foreach (var m in manikirPodaci)
            {
                lista.Add(new Rezervacija
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Ime = m.ime,
                    Telefon = m.tel,
                    Usluga = "Manikir",
                    Opcija = m.opcija,
                    Cena = m.cena,
                    Radnik = "Ema Nikolić",
                    Datum = danas.AddDays(m.dan),
                    Vreme = m.vreme,
                    Status = m.status
                });
            }

            return lista.OrderBy(r => r.Datum).ThenBy(r => r.Vreme).ToList();
        }
    }
}

