using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Salon_Lepote_MBelma
{
    public partial class Form1 : Form
    {
        private List<KlijentSalon> sviKlijenti = new();
        private List<KlijentSalon> prikazaniKlijenti = new();
        private readonly DataGridView tabela = new();
        private readonly TextBox txtPretraga = new();
        private readonly Label lblKpiKlijenti = new();
        private readonly Label lblKpiAktivni = new();
        private readonly Label lblKpiPotrosnja = new();

        public Form1()
        {
            SalonPodaci.OsigurajPocetnePodatke();
            sviKlijenti = SalonPodaci.UcitajKlijente();
            NapraviEkran();
            OsveziTabelu();
        }

        private void NapraviEkran()
        {
            Text = "MBelma  |  Evidencija klijenata";
            Size = new Size(1180, 720);
            MinimumSize = new Size(920, 560);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = SalonTheme.Krem;
            Font = new Font("Segoe UI", 9.5F);

            // Header
            var zaglavlje = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = SalonTheme.Vino, Padding = new Padding(26, 12, 26, 10) };
            var zlatnaLinija = new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = SalonTheme.Zlatna };
            zaglavlje.Controls.Add(new Label
            {
                Text = "MBELMA  ·  EVIDENCIJA",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Georgia", 9F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(28, 13)
            });
            zaglavlje.Controls.Add(new Label
            {
                Text = "Evidencija klijenata i istorija poseta",
                ForeColor = Color.White,
                Font = new Font("Georgia", 18F),
                AutoSize = true,
                Location = new Point(25, 33)
            });
            zaglavlje.Controls.Add(zlatnaLinija);

            // Glavni layout
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(24, 14, 24, 18),
                BackColor = SalonTheme.Krem
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));

            var kpiRed = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = SalonTheme.Krem, Padding = new Padding(0, 2, 0, 0) };
            kpiRed.Controls.Add(SalonTheme.NapraviKpiKarticu("Ukupno klijenata", lblKpiKlijenti, 195));
            kpiRed.Controls.Add(SalonTheme.NapraviKpiKarticu("Sa zakazanim terminima", lblKpiAktivni, 220));
            kpiRed.Controls.Add(SalonTheme.NapraviKpiKarticu("Ukupna vrednost usluga", lblKpiPotrosnja, 235));

            var pretragaRed = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = SalonTheme.Krem, Padding = new Padding(0, 10, 0, 0) };
            pretragaRed.Controls.Add(new Label { Text = "Pretraga klijenata:", AutoSize = true, ForeColor = SalonTheme.Vino, Margin = new Padding(0, 6, 8, 0) });
            txtPretraga.Width = 310;
            txtPretraga.PlaceholderText = "Ime, prezime, telefon, email ili napomena...";
            txtPretraga.TextChanged += (_, _) => OsveziTabelu();
            pretragaRed.Controls.Add(txtPretraga);

            SalonTheme.StilizujTabelu(tabela);
            tabela.Dock = DockStyle.Fill;
            tabela.CellDoubleClick += (_, _) => PrikaziTermineKlijenta();

            var dugmici = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = SalonTheme.Krem, Padding = new Padding(0, 12, 0, 0), WrapContents = false };
            var btnDodaj = SalonTheme.StilizujPrimarnoDugme("DODAJ KLIJENTA", 160, 38);
            var btnIzmeni = SalonTheme.StilizujSekundarnoDugme("IZMENI", 120, 38);
            var btnObrisi = SalonTheme.StilizujSekundarnoDugme("OBRIŠI", 120, 38);
            var btnTermini = SalonTheme.StilizujSekundarnoDugme("TERMINI KLIJENTA", 170, 38);
            var btnUvezi = SalonTheme.StilizujSekundarnoDugme("UVEZI IZ REZERVACIJA", 205, 38);

            btnDodaj.Margin = new Padding(0, 0, 10, 0);
            btnIzmeni.Margin = new Padding(0, 0, 10, 0);
            btnObrisi.Margin = new Padding(0, 0, 10, 0);
            btnTermini.Margin = new Padding(0, 0, 10, 0);

            btnDodaj.Click += (_, _) => Dodaj();
            btnIzmeni.Click += (_, _) => Izmeni();
            btnObrisi.Click += (_, _) => Obrisi();
            btnTermini.Click += (_, _) => PrikaziTermineKlijenta();
            btnUvezi.Click += (_, _) => UveziIzRezervacija();

            dugmici.Controls.AddRange(new Control[] { btnDodaj, btnIzmeni, btnObrisi, btnTermini, btnUvezi });

            layout.Controls.Add(kpiRed, 0, 0);
            layout.Controls.Add(pretragaRed, 0, 1);
            layout.Controls.Add(tabela, 0, 2);
            layout.Controls.Add(dugmici, 0, 3);

            Controls.Add(layout);
            Controls.Add(zaglavlje);
        }

        private static List<Rezervacija> NadjiTermineZaKlijenta(KlijentSalon klijent, List<Rezervacija> sveRezervacije)
        {
            string punoIme = klijent.PunoIme.Trim();
            string telefon = klijent.Telefon.Trim();

            return sveRezervacije
                .Where(r =>
                    (!string.IsNullOrEmpty(telefon) && string.Equals(r.Telefon.Trim(), telefon, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(punoIme) && string.Equals(r.Ime.Trim(), punoIme, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(klijent.Ime) && string.Equals(r.Ime.Trim(), klijent.Ime.Trim(), StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(r => r.Datum)
                .ThenByDescending(r => r.Vreme)
                .ToList();
        }

        private void OsveziTabelu()
        {
            var sveRezervacije = SalonPodaci.UcitajRezervacije();
            string pretraga = txtPretraga.Text.Trim();

            prikazaniKlijenti = sviKlijenti
                .Where(k => string.IsNullOrEmpty(pretraga) ||
                            k.Ime.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            k.Prezime.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            k.Telefon.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            k.Email.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            k.Napomena.Contains(pretraga, StringComparison.OrdinalIgnoreCase))
                .ToList();

            int aktivnih = 0;
            decimal ukupnaPotrosnja = 0;

            var redovi = sviKlijenti.Select(k =>
            {
                var termini = NadjiTermineZaKlijenta(k, sveRezervacije);
                var vazeci = termini.Where(t => t.Status != "Odbijeno").ToList();
                if (vazeci.Count > 0) aktivnih++;
                decimal potroseno = vazeci.Sum(t => t.Cena);
                ukupnaPotrosnja += potroseno;
                return (klijent: k, termini: vazeci, potroseno);
            }).ToDictionary(x => x.klijent, x => x);

            lblKpiKlijenti.Text = sviKlijenti.Count.ToString();
            lblKpiAktivni.Text = aktivnih.ToString();
            lblKpiPotrosnja.Text = SalonPodaci.FormatirajCenu(ukupnaPotrosnja);

            tabela.DataSource = null;
            tabela.DataSource = prikazaniKlijenti.Select(k =>
            {
                var info = redovi[k];
                string poslednja = info.termini.Count > 0
                    ? info.termini.First().Datum.ToString("dd.MM.yyyy")
                    : "—";
                return new
                {
                    k.Ime,
                    k.Prezime,
                    k.Telefon,
                    k.Email,
                    BrojTermina = info.termini.Count,
                    PoslednjaPoseta = poslednja,
                    Potroseno = SalonPodaci.FormatirajCenu(info.potroseno),
                    k.Napomena
                };
            }).ToList();

            if (tabela.Columns["BrojTermina"] is { } colBr) colBr.HeaderText = "Broj termina";
            if (tabela.Columns["PoslednjaPoseta"] is { } colPos) colPos.HeaderText = "Poslednji termin";
            if (tabela.Columns["Potroseno"] is { } colPot) colPot.HeaderText = "Potrošeno";
        }

        private KlijentSalon? IzabraniKlijent()
        {
            if (tabela.CurrentRow == null)
            {
                MessageBox.Show("Prvo izaberi klijenta u tabeli.", "Evidencija klijenata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            int idx = tabela.CurrentRow.Index;
            if (idx < 0 || idx >= prikazaniKlijenti.Count) return null;
            return prikazaniKlijenti[idx];
        }

        private void Dodaj()
        {
            var k = UnosKlijenta.Prikazi(this, null);
            if (k == null) return;
            sviKlijenti.Add(k);
            SalonPodaci.SacuvajKlijente(sviKlijenti);
            OsveziTabelu();
            MessageBox.Show("Klijent je sačuvan.", "Salon lepote", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Izmeni()
        {
            var postojeci = IzabraniKlijent();
            if (postojeci == null) return;

            var izmenjen = UnosKlijenta.Prikazi(this, postojeci);
            if (izmenjen == null) return;

            int stvarniIdx = sviKlijenti.IndexOf(postojeci);
            if (stvarniIdx >= 0) sviKlijenti[stvarniIdx] = izmenjen;
            SalonPodaci.SacuvajKlijente(sviKlijenti);
            OsveziTabelu();
            MessageBox.Show("Podaci klijenta su izmenjeni.", "Salon lepote", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Obrisi()
        {
            var postojeci = IzabraniKlijent();
            if (postojeci == null) return;

            if (MessageBox.Show(
                $"Da li sigurno želiš da obrišeš klijenta {postojeci.PunoIme}?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            sviKlijenti.Remove(postojeci);
            SalonPodaci.SacuvajKlijente(sviKlijenti);
            OsveziTabelu();
        }

        private void PrikaziTermineKlijenta()
        {
            var klijent = IzabraniKlijent();
            if (klijent == null) return;

            var termini = NadjiTermineZaKlijenta(klijent, SalonPodaci.UcitajRezervacije());

            using var dijalog = new Form
            {
                Text = $"Termini — {klijent.PunoIme}",
                Size = new Size(860, 440),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = SalonTheme.Krem,
                Font = Font
            };

            var traka = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = SalonTheme.Vino };
            traka.Controls.Add(new Label
            {
                Text = klijent.PunoIme,
                ForeColor = Color.White,
                Font = new Font("Georgia", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 10)
            });
            decimal ukupno = termini.Where(t => t.Status != "Odbijeno").Sum(t => t.Cena);
            traka.Controls.Add(new Label
            {
                Text = $"Telefon: {klijent.Telefon}   ·   Ukupno termina: {termini.Count}   ·   Ukupno: {SalonPodaci.FormatirajCenu(ukupno)}",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = true,
                Location = new Point(22, 37)
            });

            var grid = new DataGridView { Dock = DockStyle.Fill };
            SalonTheme.StilizujTabelu(grid);
            grid.DataSource = termini.Select(r => new
            {
                r.Usluga,
                r.Opcija,
                r.Radnik,
                Cena = SalonPodaci.FormatirajCenu(r.Cena),
                Datum = r.Datum.ToString("dd.MM.yyyy"),
                r.Vreme,
                r.Status
            }).ToList();

            var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18), BackColor = SalonTheme.Krem };
            wrap.Controls.Add(grid);

            dijalog.Controls.Add(wrap);
            dijalog.Controls.Add(traka);
            dijalog.ShowDialog(this);
        }

        private void UveziIzRezervacija()
        {
            var rezervacije = SalonPodaci.UcitajRezervacije();
            int dodato = 0;

            foreach (var r in rezervacije)
            {
                if (string.IsNullOrWhiteSpace(r.Ime)) continue;
                bool postoji = sviKlijenti.Any(k =>
                    (!string.IsNullOrWhiteSpace(r.Telefon) && string.Equals(k.Telefon.Trim(), r.Telefon.Trim(), StringComparison.OrdinalIgnoreCase)) ||
                    string.Equals(k.PunoIme.Trim(), r.Ime.Trim(), StringComparison.OrdinalIgnoreCase));
                if (postoji) continue;

                var delovi = r.Ime.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                sviKlijenti.Add(new KlijentSalon
                {
                    Ime = delovi.Length > 0 ? delovi[0] : r.Ime.Trim(),
                    Prezime = delovi.Length > 1 ? delovi[1] : "",
                    Telefon = r.Telefon.Trim(),
                    Email = "",
                    Napomena = $"Uvezeno iz rezervacije ({r.Usluga})"
                });
                dodato++;
            }

            if (dodato > 0)
            {
                SalonPodaci.SacuvajKlijente(sviKlijenti);
                OsveziTabelu();
            }

            MessageBox.Show(
                dodato > 0
                    ? $"Uspešno uvezeno {dodato} novih klijenata iz rezervacija."
                    : "Svi klijenti iz rezervacija su već u evidenciji.",
                "Uvoz klijenata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { Dodaj(); }
    }

    internal static class UnosKlijenta
    {
        public static KlijentSalon? Prikazi(IWin32Window vlasnik, KlijentSalon? postojeci)
        {
            using var f = new Form
            {
                Text = postojeci == null ? "Dodaj klijenta" : "Izmeni klijenta",
                ClientSize = new Size(440, 395),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = SalonTheme.Krem,
                Font = new Font("Segoe UI", 10F)
            };

            var traka = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = SalonTheme.Vino };
            traka.Controls.Add(new Label
            {
                Text = postojeci == null ? "Novi klijent" : "Izmena podataka klijenta",
                ForeColor = Color.White,
                Font = new Font("Georgia", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(22, 16)
            });

            var im = Polje(f, "Ime", 76, postojeci?.Ime ?? "");
            var pr = Polje(f, "Prezime", 126, postojeci?.Prezime ?? "");
            var tel = Polje(f, "Telefon", 176, postojeci?.Telefon ?? "");
            var em = Polje(f, "Email", 226, postojeci?.Email ?? "");
            var nap = Polje(f, "Napomena", 276, postojeci?.Napomena ?? "");

            var cancel = SalonTheme.StilizujSekundarnoDugme("Otkaži", 110, 38);
            cancel.Location = new Point(168, 334);
            cancel.DialogResult = DialogResult.Cancel;

            var ok = SalonTheme.StilizujPrimarnoDugme("SAČUVAJ", 128, 38);
            ok.Location = new Point(288, 334);
            ok.DialogResult = DialogResult.OK;

            f.Controls.AddRange(new Control[] { traka, cancel, ok });
            f.AcceptButton = ok;
            f.CancelButton = cancel;

            if (f.ShowDialog(vlasnik) != DialogResult.OK) return null;
            if (string.IsNullOrWhiteSpace(im.Text) || string.IsNullOrWhiteSpace(tel.Text))
            {
                MessageBox.Show("Unesi bar ime i broj telefona.", "Nedostaju podaci", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return new KlijentSalon
            {
                Id = string.IsNullOrWhiteSpace(postojeci?.Id) ? Guid.NewGuid().ToString("N") : postojeci.Id,
                Ime = im.Text.Trim(),
                Prezime = pr.Text.Trim(),
                Telefon = tel.Text.Trim(),
                Email = em.Text.Trim(),
                Napomena = nap.Text.Trim()
            };
        }

        private static TextBox Polje(Form f, string naziv, int y, string vrednost)
        {
            f.Controls.Add(new Label { Text = naziv + ":", Location = new Point(24, y + 4), Size = new Size(100, 24), ForeColor = SalonTheme.Vino });
            var t = new TextBox { Text = vrednost, Location = new Point(132, y), Size = new Size(284, 28) };
            f.Controls.Add(t);
            return t;
        }
    }
}
