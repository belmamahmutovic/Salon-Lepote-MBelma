using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Salon_Lepote_MBelma
{
    public class FrmAdministracija : Form
    {
        private readonly TabControl tabs = new();
        private readonly DataGridView tabelaRezervacija = new();
        private readonly ComboBox cmbRadnikFilter = new();
        private readonly ComboBox cmbStatusFilter = new();
        private readonly TextBox txtPretragaRez = new();
        private readonly Label lblKpiRezUkupno = new();
        private readonly Label lblKpiRezCekanje = new();
        private readonly Label lblKpiRezPrihod = new();
        private readonly Label lblKpiUkupnoPlate = new();
        private readonly Label lblKpiOdsustva = new();

        private readonly DataGridView tabelaZaposlenih = new();
        private readonly DataGridView tabelaTerminaRadnika = new();
        private readonly Label lblTerminiRadnikaNaslov = new();

        // Tab 3: Slobodni dani (zahtevi)
        private readonly ComboBox cmbOdsRadnikFilter = new();
        private readonly ComboBox cmbOdsStatusFilter = new();
        private readonly DataGridView tabelaOdsustava = new();
        private readonly Label lblOdsDetalj = new();
        private readonly TextBox txtOdsKomentar = new();

        // Tab 4: Hitni termini (samo admin potvrđuje)
        private readonly DataGridView tabelaHitnih = new();

        private List<Rezervacija> prikazaneRezervacije = new();
        private List<Rezervacija> prikazaniHitni = new();
        private List<Zaposleni> sviZaposleni = new();
        private List<ZahtevZaSlobodneDane> prikazanaOdsustva = new();

        public FrmAdministracija()
        {
            DoubleBuffered = true;
            Text = "MBelma  |  Administracija salona";
            Size = new Size(1280, 790);
            MinimumSize = new Size(1060, 660);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = SalonTheme.Krem;
            Font = new Font("Segoe UI", 9.5F);

            SalonPodaci.OsigurajPocetnePodatke();
            NapraviEkran();
            OsveziSve();
        }

        private void NapraviEkran()
        {
            // Header sa monogramom
            var zaglavlje = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = SalonTheme.Vino, Padding = new Padding(26, 12, 26, 10) };
            var zlatnaLinija = new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = SalonTheme.Zlatna };
            var emblem = SalonTheme.NapraviAvatar("MB", SalonTheme.VinoTamno, 52, zlatniOkvir: true);
            emblem.Location = new Point(26, 16);

            zaglavlje.Controls.Add(emblem);
            zaglavlje.Controls.Add(new Label
            {
                Text = "MBELMA  ·  ADMINISTRACIJA SALONA",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Georgia", 9F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(92, 17)
            });
            zaglavlje.Controls.Add(new Label
            {
                Text = "Upravljanje terminima, zaposlenima, platama i slobodnim danima",
                ForeColor = Color.White,
                Font = new Font("Georgia", 17F),
                AutoSize = true,
                Location = new Point(90, 39)
            });

            var btnKlijentiHeader = SalonTheme.StilizujHeaderDugme("EVIDENCIJA KLIJENATA", 205, 40);
            btnKlijentiHeader.Click += (_, _) =>
            {
                using var forma = new Form1();
                forma.ShowDialog(this);
            };
            var headerBtnWrap = new Panel { Dock = DockStyle.Right, Width = 215, BackColor = Color.Transparent, Padding = new Padding(0, 14, 0, 10) };
            headerBtnWrap.Controls.Add(btnKlijentiHeader);

            zaglavlje.Controls.Add(headerBtnWrap);
            zaglavlje.Controls.Add(zlatnaLinija);

            // KPI traka
            var kpiWrap = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 94,
                BackColor = SalonTheme.Krem,
                Padding = new Padding(24, 14, 24, 4),
                WrapContents = false
            };
            kpiWrap.Controls.Add(SalonTheme.NapraviKpiKarticu("Ukupno termina", lblKpiRezUkupno, 175));
            kpiWrap.Controls.Add(SalonTheme.NapraviKpiKarticu("Termini na čekanju", lblKpiRezCekanje, 180));
            kpiWrap.Controls.Add(SalonTheme.NapraviKpiKarticu("Zahtevi za odsustvo", lblKpiOdsustva, 195));
            kpiWrap.Controls.Add(SalonTheme.NapraviKpiKarticu("Vrednost termina", lblKpiRezPrihod, 225));
            kpiWrap.Controls.Add(SalonTheme.NapraviKpiKarticu("Fond plata", lblKpiUkupnoPlate, 225));

            // Tabovi
            var tabWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 6, 24, 20), BackColor = SalonTheme.Krem };
            tabs.Dock = DockStyle.Fill;
            tabs.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabs.Padding = new Point(18, 8);

            var tabRezervacije = new TabPage("Rezervacije i termini") { BackColor = SalonTheme.Krem, Padding = new Padding(12) };
            var tabZaposleni = new TabPage("Zaposleni i plate") { BackColor = SalonTheme.Krem, Padding = new Padding(12) };
            var tabOdsustva = new TabPage("Slobodni dani (zahtevi)") { BackColor = SalonTheme.Krem, Padding = new Padding(12) };
            var tabHitni = new TabPage("Hitni termini") { BackColor = SalonTheme.Krem, Padding = new Padding(12) };

            SastaviTabRezervacije(tabRezervacije);
            SastaviTabZaposleni(tabZaposleni);
            SastaviTabSlobodniDani(tabOdsustva);
            SastaviTabHitni(tabHitni);

            tabs.TabPages.Add(tabRezervacije);
            tabs.TabPages.Add(tabZaposleni);
            tabs.TabPages.Add(tabOdsustva);
            tabs.TabPages.Add(tabHitni);
            tabWrap.Controls.Add(tabs);

            Controls.Add(tabWrap);
            Controls.Add(kpiWrap);
            Controls.Add(zaglavlje);
        }

        private void SastaviTabRezervacije(TabPage tab)
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = SalonTheme.Krem };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

            var filteri = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 6, 0, 0), BackColor = SalonTheme.Krem };
            filteri.Controls.Add(new Label { Text = "Radnik:", AutoSize = true, ForeColor = SalonTheme.Vino, Margin = new Padding(0, 6, 6, 0) });
            cmbRadnikFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRadnikFilter.Width = 190;
            cmbRadnikFilter.Margin = new Padding(0, 2, 16, 0);
            cmbRadnikFilter.SelectedIndexChanged += (_, _) => OsveziTabeluRezervacija();

            filteri.Controls.Add(new Label { Text = "Status:", AutoSize = true, ForeColor = SalonTheme.Vino, Margin = new Padding(0, 6, 6, 0) });
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Width = 150;
            cmbStatusFilter.Items.AddRange(new object[] { "Svi statusi", "Na čekanju", "Potvrđeno", "Završeno", "Odbijeno" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.Margin = new Padding(0, 2, 16, 0);
            cmbStatusFilter.SelectedIndexChanged += (_, _) => OsveziTabeluRezervacija();

            filteri.Controls.Add(new Label { Text = "Pretraga:", AutoSize = true, ForeColor = SalonTheme.Vino, Margin = new Padding(0, 6, 6, 0) });
            txtPretragaRez.Width = 240;
            txtPretragaRez.PlaceholderText = "Ime klijenta, usluga ili opcija...";
            txtPretragaRez.Margin = new Padding(0, 2, 0, 0);
            txtPretragaRez.TextChanged += (_, _) => OsveziTabeluRezervacija();

            filteri.Controls.Add(cmbRadnikFilter);
            filteri.Controls.Add(cmbStatusFilter);
            filteri.Controls.Add(txtPretragaRez);

            SalonTheme.StilizujTabelu(tabelaRezervacija);
            tabelaRezervacija.Dock = DockStyle.Fill;

            var akcije = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = SalonTheme.Krem, Padding = new Padding(0, 12, 0, 0), WrapContents = false };
            var btnPotvrdi = SalonTheme.StilizujZelenoDugme("POTVRDI TERMIN", 165, 38);
            var btnZavrsi = SalonTheme.StilizujPrimarnoDugme("OZNAČI ZAVRŠENO", 170, 38);
            var btnOdbij = SalonTheme.StilizujCrvenoDugme("ODBIJ ZAHTEV", 150, 38);
            var btnObrisi = SalonTheme.StilizujSekundarnoDugme("OBRIŠI TERMIN", 150, 38);
            var btnKlijenti = SalonTheme.StilizujSekundarnoDugme("EVIDENCIJA KLIJENATA", 195, 38);
            btnPotvrdi.Margin = new Padding(0, 0, 10, 0);
            btnZavrsi.Margin = new Padding(0, 0, 10, 0);
            btnOdbij.Margin = new Padding(0, 0, 10, 0);
            btnObrisi.Margin = new Padding(0, 0, 10, 0);

            btnPotvrdi.Click += (_, _) => PromeniStatus("Potvrđeno");
            btnZavrsi.Click += (_, _) => PromeniStatus("Završeno");
            btnOdbij.Click += (_, _) => PromeniStatus("Odbijeno");
            btnObrisi.Click += (_, _) => ObrisiTermin();
            btnKlijenti.Click += (_, _) => { using var forma = new Form1(); forma.ShowDialog(this); };

            akcije.Controls.AddRange(new Control[] { btnPotvrdi, btnZavrsi, btnOdbij, btnObrisi, btnKlijenti });

            layout.Controls.Add(filteri, 0, 0);
            layout.Controls.Add(tabelaRezervacija, 0, 1);
            layout.Controls.Add(akcije, 0, 2);
            tab.Controls.Add(layout);
        }

        private void SastaviTabZaposleni(TabPage tab)
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = SalonTheme.Krem };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));

            SalonTheme.StilizujTabelu(tabelaZaposlenih);
            tabelaZaposlenih.Dock = DockStyle.Fill;
            tabelaZaposlenih.SelectionChanged += (_, _) => OsveziTermineIzabranogRadnika();

            var akcije = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = SalonTheme.Krem, Padding = new Padding(0, 10, 0, 0), WrapContents = false };
            var btnPovisica = SalonTheme.StilizujPrimarnoDugme("DAJ POVIŠICU", 180, 38);
            btnPovisica.Margin = new Padding(0, 0, 12, 0);
            btnPovisica.Click += (_, _) => DajPovisicu();

            var btnIdiNaOdsustva = SalonTheme.StilizujSekundarnoDugme("ZAHTEVI ZA ODSUSTVO", 200, 38);
            btnIdiNaOdsustva.Margin = new Padding(0, 0, 12, 0);
            btnIdiNaOdsustva.Click += (_, _) => tabs.SelectedIndex = 2;

            var lblSavet = new Label
            {
                Text = "Izaberi zaposlenog da vidiš sve njegove termine, platu i odsustva.",
                ForeColor = SalonTheme.SivaTekst,
                Font = new Font("Segoe UI", 9.2F),
                AutoSize = true,
                Margin = new Padding(4, 10, 0, 0)
            };
            akcije.Controls.AddRange(new Control[] { btnPovisica, btnIdiNaOdsustva, lblSavet });

            lblTerminiRadnikaNaslov.Dock = DockStyle.Fill;
            lblTerminiRadnikaNaslov.ForeColor = SalonTheme.Vino;
            lblTerminiRadnikaNaslov.Font = new Font("Georgia", 11.5F, FontStyle.Bold);
            lblTerminiRadnikaNaslov.TextAlign = ContentAlignment.MiddleLeft;

            SalonTheme.StilizujTabelu(tabelaTerminaRadnika);
            tabelaTerminaRadnika.Dock = DockStyle.Fill;

            layout.Controls.Add(tabelaZaposlenih, 0, 0);
            layout.Controls.Add(akcije, 0, 1);
            layout.Controls.Add(lblTerminiRadnikaNaslov, 0, 2);
            layout.Controls.Add(tabelaTerminaRadnika, 0, 3);
            tab.Controls.Add(layout);
        }

        private void SastaviTabSlobodniDani(TabPage tab)
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = SalonTheme.Krem };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

            var filteri = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 6, 0, 0), BackColor = SalonTheme.Krem };
            filteri.Controls.Add(new Label { Text = "Radnik:", AutoSize = true, ForeColor = SalonTheme.Vino, Margin = new Padding(0, 6, 6, 0) });
            cmbOdsRadnikFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOdsRadnikFilter.Width = 190;
            cmbOdsRadnikFilter.Margin = new Padding(0, 2, 16, 0);
            cmbOdsRadnikFilter.SelectedIndexChanged += (_, _) => OsveziTabeluOdsustava();

            filteri.Controls.Add(new Label { Text = "Status:", AutoSize = true, ForeColor = SalonTheme.Vino, Margin = new Padding(0, 6, 6, 0) });
            cmbOdsStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOdsStatusFilter.Width = 160;
            cmbOdsStatusFilter.Items.AddRange(new object[] { "Svi statusi", "Na čekanju", "Odobreno", "Odbijeno" });
            cmbOdsStatusFilter.SelectedIndex = 0;
            cmbOdsStatusFilter.Margin = new Padding(0, 2, 16, 0);
            cmbOdsStatusFilter.SelectedIndexChanged += (_, _) => OsveziTabeluOdsustava();

            filteri.Controls.Add(cmbOdsRadnikFilter);
            filteri.Controls.Add(cmbOdsStatusFilter);

            SalonTheme.StilizujTabelu(tabelaOdsustava);
            tabelaOdsustava.Dock = DockStyle.Fill;
            tabelaOdsustava.SelectionChanged += (_, _) => AzurirajDetaljOdsustva();

            // Kartica sa punim razlogom + komentarom admina
            var detaljKartica = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 10, 0, 0),
                Padding = new Padding(16, 10, 16, 10)
            };
            var akcent = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = SalonTheme.Zlatna };
            lblOdsDetalj.Location = new Point(18, 10);
            lblOdsDetalj.Size = new Size(760, 44);
            lblOdsDetalj.ForeColor = SalonTheme.Vino;
            lblOdsDetalj.Font = new Font("Segoe UI", 9.5F);
            lblOdsDetalj.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var lblKom = new Label
            {
                Text = "Napomena / odgovor zaposlenom (opciono):",
                Location = new Point(18, 60),
                AutoSize = true,
                ForeColor = SalonTheme.SivaTekst,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold)
            };
            txtOdsKomentar.Location = new Point(18, 80);
            txtOdsKomentar.Size = new Size(740, 26);
            txtOdsKomentar.PlaceholderText = "Npr. Odobreno, zamena obezbeđena... ili Nema dovoljno radnika tog dana...";
            txtOdsKomentar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            detaljKartica.Controls.AddRange(new Control[] { lblOdsDetalj, lblKom, txtOdsKomentar, akcent });

            // Akciona dugmad
            var akcije = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = SalonTheme.Krem, Padding = new Padding(0, 12, 0, 0), WrapContents = false };
            var btnOdobri = SalonTheme.StilizujZelenoDugme("PRIHVATI ZAHTEV", 175, 38);
            var btnOdbij = SalonTheme.StilizujCrvenoDugme("ODBIJ ZAHTEV", 160, 38);
            var btnObrisi = SalonTheme.StilizujSekundarnoDugme("OBRIŠI ZAHTEV", 155, 38);
            var btnOsvezi = SalonTheme.StilizujSekundarnoDugme("Osveži", 110, 38);
            btnOdobri.Margin = new Padding(0, 0, 10, 0);
            btnOdbij.Margin = new Padding(0, 0, 10, 0);
            btnObrisi.Margin = new Padding(0, 0, 10, 0);

            btnOdobri.Click += (_, _) => ResiZahtevOdsustva("Odobreno");
            btnOdbij.Click += (_, _) => ResiZahtevOdsustva("Odbijeno");
            btnObrisi.Click += (_, _) => ObrisiZahtevOdsustva();
            btnOsvezi.Click += (_, _) => OsveziSve();

            akcije.Controls.AddRange(new Control[] { btnOdobri, btnOdbij, btnObrisi, btnOsvezi });

            layout.Controls.Add(filteri, 0, 0);
            layout.Controls.Add(tabelaOdsustava, 0, 1);
            layout.Controls.Add(detaljKartica, 0, 2);
            layout.Controls.Add(akcije, 0, 3);
            tab.Controls.Add(layout);
        }

        private void OsveziSve()
        {
            sviZaposleni = SalonPodaci.UcitajZaposlene();
            var prethodni = cmbRadnikFilter.SelectedItem?.ToString();
            cmbRadnikFilter.Items.Clear();
            cmbRadnikFilter.Items.Add("Svi radnici");
            foreach (var z in sviZaposleni) cmbRadnikFilter.Items.Add(z.Ime);
            cmbRadnikFilter.SelectedItem = prethodni != null && cmbRadnikFilter.Items.Contains(prethodni) ? prethodni : "Svi radnici";

            var prethodniOds = cmbOdsRadnikFilter.SelectedItem?.ToString();
            cmbOdsRadnikFilter.Items.Clear();
            cmbOdsRadnikFilter.Items.Add("Svi radnici");
            foreach (var z in sviZaposleni) cmbOdsRadnikFilter.Items.Add(z.Ime);
            cmbOdsRadnikFilter.SelectedItem = prethodniOds != null && cmbOdsRadnikFilter.Items.Contains(prethodniOds) ? prethodniOds : "Svi radnici";

            OsveziKpi();
            OsveziTabeluRezervacija();
            OsveziTabeluZaposlenih();
            OsveziTabeluOdsustava();
            OsveziTabeluHitnih();
        }

        private void OsveziKpi()
        {
            var sve = SalonPodaci.UcitajRezervacije();
            var svaOds = SalonPodaci.UcitajSlobodneDane();
            int odsCeka = svaOds.Count(o => o.Status == "Na čekanju");

            lblKpiRezUkupno.Text = sve.Count.ToString();
            lblKpiRezCekanje.Text = sve.Count(r => r.Status == "Na čekanju").ToString();
            lblKpiOdsustva.Text = odsCeka == 0 ? "0 na čekanju" : $"{odsCeka} na čekanju";
            lblKpiOdsustva.ForeColor = odsCeka > 0 ? SalonTheme.Amber : SalonTheme.Zelena;

            decimal prihod = sve.Where(r => r.Status != "Odbijeno").Sum(r => r.Cena);
            lblKpiRezPrihod.Text = SalonPodaci.FormatirajCenu(prihod);
            lblKpiUkupnoPlate.Text = SalonPodaci.FormatirajCenu(sviZaposleni.Sum(z => z.Plata));

            tabs.TabPages[2].Text = odsCeka > 0 ? $"Slobodni dani ({odsCeka})" : "Slobodni dani (zahtevi)";
        }

        private void OsveziTabeluRezervacija()
        {
            var sve = SalonPodaci.UcitajRezervacije()
                .OrderBy(r => r.Datum)
                .ThenBy(r => r.Vreme)
                .ToList();

            string radnik = cmbRadnikFilter.SelectedItem?.ToString() ?? "Svi radnici";
            string status = cmbStatusFilter.SelectedItem?.ToString() ?? "Svi statusi";
            string pretraga = txtPretragaRez.Text.Trim();

            prikazaneRezervacije = sve
                .Where(r => radnik == "Svi radnici" || string.Equals(r.Radnik, radnik, StringComparison.OrdinalIgnoreCase))
                .Where(r => status == "Svi statusi" || string.Equals(r.Status, status, StringComparison.OrdinalIgnoreCase))
                .Where(r => string.IsNullOrEmpty(pretraga) ||
                            r.Ime.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            r.Usluga.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            r.Opcija.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            r.Radnik.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            r.Telefon.Contains(pretraga, StringComparison.OrdinalIgnoreCase))
                .ToList();

            tabelaRezervacija.DataSource = null;
            tabelaRezervacija.DataSource = prikazaneRezervacije.Select(r => new
            {
                Klijent = r.Ime,
                r.Telefon,
                Usluga = r.Usluga,
                Opcija = r.Opcija,
                Radnik = r.Radnik,
                Cena = SalonPodaci.FormatirajCenu(r.Cena),
                Datum = r.Datum.ToString("dd.MM.yyyy"),
                Vreme = r.Vreme,
                r.Status
            }).ToList();

            if (tabelaRezervacija.Columns.Contains("Status"))
            {
                foreach (DataGridViewRow red in tabelaRezervacija.Rows)
                    SalonTheme.StilizujStatusCeliju(red.Cells["Status"], red.Cells["Status"].Value?.ToString() ?? "");
            }
        }

        private void OsveziTabeluZaposlenih()
        {
            int sacuvaniIndeks = tabelaZaposlenih.CurrentRow?.Index ?? 0;
            var sveRez = SalonPodaci.UcitajRezervacije();
            var svaOds = SalonPodaci.UcitajSlobodneDane();

            tabelaZaposlenih.DataSource = null;
            tabelaZaposlenih.DataSource = sviZaposleni.Select(z =>
            {
                var rezRadnika = sveRez.Where(r => string.Equals(r.Radnik, z.Ime, StringComparison.OrdinalIgnoreCase)).ToList();
                decimal prihod = rezRadnika.Where(r => r.Status != "Odbijeno").Sum(r => r.Cena);
                string povisica = z.DatumPoslednjePovisice.HasValue
                    ? $"+{SalonPodaci.FormatirajCenu(z.PoslednjaPovisicaIznos)} ({z.DatumPoslednjePovisice.Value:dd.MM.yyyy})"
                    : "—";
                var odobreno = svaOds.FirstOrDefault(o =>
                    o.Status == "Odobreno" &&
                    string.Equals(o.RadnikIme, z.Ime, StringComparison.OrdinalIgnoreCase) &&
                    o.DatumDo.Date >= DateTime.Today);
                var ceka = svaOds.FirstOrDefault(o =>
                    o.Status == "Na čekanju" &&
                    string.Equals(o.RadnikIme, z.Ime, StringComparison.OrdinalIgnoreCase));
                string odsustvo = odobreno != null
                    ? $"Odobreno: {odobreno.PrikazPerioda}"
                    : (ceka != null ? $"Čeka: {ceka.PrikazPerioda}" : "Radi");

                return new
                {
                    Radnik = z.Ime,
                    Usluga = z.Usluga,
                    Pozicija = z.Pozicija,
                    Plata = SalonPodaci.FormatirajCenu(z.Plata),
                    Termina = rezRadnika.Count,
                    Prihod = SalonPodaci.FormatirajCenu(prihod),
                    Odsustvo = odsustvo,
                    PoslednjaPovisica = povisica
                };
            }).ToList();

            if (tabelaZaposlenih.Columns["PoslednjaPovisica"] is { } colPov)
                colPov.HeaderText = "Poslednja povišica";

            if (tabelaZaposlenih.Rows.Count > 0)
            {
                int idx = Math.Clamp(sacuvaniIndeks, 0, tabelaZaposlenih.Rows.Count - 1);
                tabelaZaposlenih.CurrentCell = tabelaZaposlenih.Rows[idx].Cells[0];
            }
            OsveziTermineIzabranogRadnika();
        }

        private void OsveziTermineIzabranogRadnika()
        {
            if (tabelaZaposlenih.CurrentRow == null) return;
            int idx = tabelaZaposlenih.CurrentRow.Index;
            if (idx < 0 || idx >= sviZaposleni.Count) return;

            var radnik = sviZaposleni[idx];
            var termini = SalonPodaci.UcitajRezervacije()
                .Where(r => string.Equals(r.Radnik, radnik.Ime, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.Datum)
                .ThenBy(r => r.Vreme)
                .ToList();

            lblTerminiRadnikaNaslov.Text = $"Termini za: {radnik.Ime} ({radnik.Usluga})  —  ukupno {termini.Count}";

            tabelaTerminaRadnika.DataSource = null;
            tabelaTerminaRadnika.DataSource = termini.Select(r => new
            {
                Dan = $"{SalonPodaci.NazivDanaSrpski(r.Datum)}, {r.Datum:dd.MM.yyyy}",
                Vreme = r.Vreme,
                Klijent = r.Ime,
                r.Telefon,
                Opcija = r.Opcija,
                Cena = SalonPodaci.FormatirajCenu(r.Cena),
                r.Status
            }).ToList();

            if (tabelaTerminaRadnika.Columns.Contains("Status"))
            {
                foreach (DataGridViewRow red in tabelaTerminaRadnika.Rows)
                    SalonTheme.StilizujStatusCeliju(red.Cells["Status"], red.Cells["Status"].Value?.ToString() ?? "");
            }
        }

        private void OsveziTabeluOdsustava()
        {
            int sacuvaniIdx = tabelaOdsustava.CurrentRow?.Index ?? 0;
            var svi = SalonPodaci.UcitajSlobodneDane()
                .OrderBy(z => z.Status == "Na čekanju" ? 0 : (z.Status == "Odobreno" ? 1 : 2))
                .ThenBy(z => z.DatumOd)
                .ToList();

            string radnik = cmbOdsRadnikFilter.SelectedItem?.ToString() ?? "Svi radnici";
            string status = cmbOdsStatusFilter.SelectedItem?.ToString() ?? "Svi statusi";

            prikazanaOdsustva = svi
                .Where(z => radnik == "Svi radnici" || string.Equals(z.RadnikIme, radnik, StringComparison.OrdinalIgnoreCase))
                .Where(z => status == "Svi statusi" || string.Equals(z.Status, status, StringComparison.OrdinalIgnoreCase))
                .ToList();

            tabelaOdsustava.DataSource = null;
            tabelaOdsustava.DataSource = prikazanaOdsustva.Select(z => new
            {
                Radnik = z.RadnikIme,
                z.Usluga,
                Period = z.PrikazPerioda,
                Dana = z.BrojDana,
                z.Razlog,
                z.Status,
                NapomenaAdmina = string.IsNullOrWhiteSpace(z.KomentarAdmina) ? "—" : z.KomentarAdmina,
                Poslato = z.DatumSlanja.ToString("dd.MM.yyyy HH:mm")
            }).ToList();

            if (tabelaOdsustava.Columns["NapomenaAdmina"] is { } cn) cn.HeaderText = "Napomena admina";
            if (tabelaOdsustava.Columns.Contains("Status"))
            {
                foreach (DataGridViewRow red in tabelaOdsustava.Rows)
                    SalonTheme.StilizujStatusCeliju(red.Cells["Status"], red.Cells["Status"].Value?.ToString() ?? "");
            }

            if (tabelaOdsustava.Rows.Count > 0)
            {
                int idx = Math.Clamp(sacuvaniIdx, 0, tabelaOdsustava.Rows.Count - 1);
                tabelaOdsustava.CurrentCell = tabelaOdsustava.Rows[idx].Cells[0];
            }
            AzurirajDetaljOdsustva();
        }

        private void AzurirajDetaljOdsustva()
        {
            if (tabelaOdsustava.CurrentRow == null || tabelaOdsustava.CurrentRow.Index >= prikazanaOdsustva.Count)
            {
                lblOdsDetalj.Text = "Nema izabranog zahteva za slobodne dane.";
                txtOdsKomentar.Text = "";
                return;
            }
            var z = prikazanaOdsustva[tabelaOdsustava.CurrentRow.Index];
            lblOdsDetalj.Text = $"{z.RadnikIme} ({z.Usluga})  ·  Period: {z.PrikazPerioda} ({z.BrojDana} d.)  ·  Status: {z.Status}\nRazlog: {z.Razlog}";
            txtOdsKomentar.Text = z.KomentarAdmina;
        }

        private void ResiZahtevOdsustva(string noviStatus)
        {
            if (tabelaOdsustava.CurrentRow == null) return;
            int idx = tabelaOdsustava.CurrentRow.Index;
            if (idx < 0 || idx >= prikazanaOdsustva.Count) return;

            var izabrani = prikazanaOdsustva[idx];
            var svi = SalonPodaci.UcitajSlobodneDane();
            var target = svi.FirstOrDefault(z => z.Id == izabrani.Id);
            if (target == null) return;

            target.Status = noviStatus;
            target.KomentarAdmina = txtOdsKomentar.Text.Trim();
            SalonPodaci.SacuvajSlobodneDane(svi);

            string poruka = noviStatus == "Odobreno"
                ? $"Zahtev je PRIHVAĆEN!\n\n{target.RadnikIme} neće raditi u periodu {target.PrikazPerioda}. Klijenti neće moći da zakazuju termine kod nje tim danima."
                : $"Zahtev je ODBIJEN.\n\n{target.RadnikIme} — {target.PrikazPerioda}.";
            MessageBox.Show(poruka, "Status zahteva ažuriran", MessageBoxButtons.OK, MessageBoxIcon.Information);

            OsveziKpi();
            OsveziTabeluZaposlenih();
            OsveziTabeluOdsustava();
        }

        private void ObrisiZahtevOdsustva()
        {
            if (tabelaOdsustava.CurrentRow == null) return;
            int idx = tabelaOdsustava.CurrentRow.Index;
            if (idx < 0 || idx >= prikazanaOdsustva.Count) return;

            var izabrani = prikazanaOdsustva[idx];
            if (MessageBox.Show(
                $"Da li želiš da obrišeš zahtev za {izabrani.RadnikIme} ({izabrani.PrikazPerioda})?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var svi = SalonPodaci.UcitajSlobodneDane();
            svi.RemoveAll(z => z.Id == izabrani.Id);
            SalonPodaci.SacuvajSlobodneDane(svi);
            OsveziKpi();
            OsveziTabeluZaposlenih();
            OsveziTabeluOdsustava();
        }

        private void DajPovisicu()
        {
            if (tabelaZaposlenih.CurrentRow == null) return;
            int idx = tabelaZaposlenih.CurrentRow.Index;
            if (idx < 0 || idx >= sviZaposleni.Count) return;

            var radnik = sviZaposleni[idx];
            decimal? iznos = SalonTheme.PrikaziDijalogPovisice(this, radnik);
            if (!iznos.HasValue || iznos.Value <= 0) return;

            radnik.Plata += iznos.Value;
            radnik.PoslednjaPovisicaIznos = iznos.Value;
            radnik.DatumPoslednjePovisice = DateTime.Today;
            SalonPodaci.SacuvajZaposlene(sviZaposleni);

            MessageBox.Show(
                $"Povišica je uspešno odobrena!\n\nRadnik: {radnik.Ime}\nPovišica: +{SalonPodaci.FormatirajCenu(iznos.Value)}\nNova plata: {SalonPodaci.FormatirajCenu(radnik.Plata)}",
                "Povišica sačuvana",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            OsveziKpi();
            OsveziTabeluZaposlenih();
        }

        private void PromeniStatus(string noviStatus)
        {
            if (tabelaRezervacija.CurrentRow == null) return;
            int idx = tabelaRezervacija.CurrentRow.Index;
            if (idx < 0 || idx >= prikazaneRezervacije.Count) return;

            var izabrana = prikazaneRezervacije[idx];
            var sve = SalonPodaci.UcitajRezervacije();
            var target = sve.FirstOrDefault(r => r.Id == izabrana.Id);
            if (target == null) return;

            target.Status = noviStatus;
            SalonPodaci.SacuvajRezervacije(sve);
            OsveziKpi();
            OsveziTabeluRezervacija();
            OsveziTabeluZaposlenih();
        }

        private void ObrisiTermin()
        {
            if (tabelaRezervacija.CurrentRow == null) return;
            int idx = tabelaRezervacija.CurrentRow.Index;
            if (idx < 0 || idx >= prikazaneRezervacije.Count) return;

            var izabrana = prikazaneRezervacije[idx];
            if (MessageBox.Show(
                $"Da li želiš da obrišeš termin za {izabrana.Ime} ({izabrana.Datum:dd.MM.yyyy} u {izabrana.Vreme})?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var sve = SalonPodaci.UcitajRezervacije();
            sve.RemoveAll(r => r.Id == izabrana.Id);
            SalonPodaci.SacuvajRezervacije(sve);
            OsveziKpi();
            OsveziTabeluRezervacija();
            OsveziTabeluZaposlenih();
            OsveziTabeluHitnih();
        }

        private void SastaviTabHitni(TabPage tab)
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = SalonTheme.Krem };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));

            var baner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 8)
            };
            baner.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 5, BackColor = SalonTheme.Crvena });
            baner.Controls.Add(new Label
            {
                Text = "HITNI TERMINI — NAPLAĆUJU SE DUPLO (2× CENA)  ·  Zakazivanje sutra ili prekosutra. Samo administrator može da potvrdi ili odbije.",
                ForeColor = SalonTheme.Crvena,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 15)
            });

            SalonTheme.StilizujTabelu(tabelaHitnih);
            tabelaHitnih.Dock = DockStyle.Fill;
            tabelaHitnih.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaHitnih.RowTemplate.Height = 36;

            var akcije = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0), BackColor = SalonTheme.Krem, WrapContents = false };
            var btnPotvrdi = SalonTheme.StilizujZelenoDugme("POTVRDI HITAN TERMIN", 195, 40);
            var btnZavrsi = SalonTheme.StilizujPrimarnoDugme("OZNAČI ZAVRŠENO", 170, 40);
            var btnOdbij = SalonTheme.StilizujCrvenoDugme("ODBIJ HITAN TERMIN", 185, 40);
            var btnOsvezi = SalonTheme.StilizujSekundarnoDugme("Osveži", 100, 40);
            btnPotvrdi.Margin = new Padding(0, 0, 10, 0);
            btnZavrsi.Margin = new Padding(0, 0, 10, 0);
            btnOdbij.Margin = new Padding(0, 0, 10, 0);

            btnPotvrdi.Click += (_, _) => PromeniStatusHitnog("Potvrđeno");
            btnZavrsi.Click += (_, _) => PromeniStatusHitnog("Završeno");
            btnOdbij.Click += (_, _) => PromeniStatusHitnog("Odbijeno");
            btnOsvezi.Click += (_, _) => OsveziSve();

            akcije.Controls.AddRange(new Control[] { btnPotvrdi, btnZavrsi, btnOdbij, btnOsvezi });

            layout.Controls.Add(baner, 0, 0);
            layout.Controls.Add(tabelaHitnih, 0, 1);
            layout.Controls.Add(akcije, 0, 2);
            tab.Controls.Add(layout);
        }

        private void OsveziTabeluHitnih()
        {
            prikazaniHitni = SalonPodaci.UcitajRezervacije()
                .Where(r => r.JeHitno)
                .OrderBy(r => r.Status == "Na čekanju" ? 0 : 1)
                .ThenBy(r => r.Datum)
                .ThenBy(r => r.Vreme)
                .ToList();

            int ceka = prikazaniHitni.Count(r => r.Status == "Na čekanju");
            if (tabs.TabPages.Count > 3)
                tabs.TabPages[3].Text = ceka > 0 ? $"Hitni termini ({ceka})" : "Hitni termini";

            tabelaHitnih.DataSource = null;
            tabelaHitnih.DataSource = prikazaniHitni.Select(r => new
            {
                Kod = r.KodRezervacije,
                Dan = $"{SalonPodaci.NazivDanaSrpski(r.Datum)}, {r.Datum:dd.MM.yyyy}",
                Vreme = r.Vreme,
                Klijent = r.Ime,
                r.Telefon,
                Usluga = r.PrikazUsluge,
                Radnik = r.Radnik,
                DuplaCena = SalonPodaci.FormatirajCenu(r.Cena),
                r.Status
            }).ToList();

            if (tabelaHitnih.Columns["DuplaCena"] is { } cCena)
                cCena.HeaderText = "Cena (2× hitno)";
            if (tabelaHitnih.Columns.Contains("Status"))
            {
                foreach (DataGridViewRow red in tabelaHitnih.Rows)
                    SalonTheme.StilizujStatusCeliju(red.Cells["Status"], red.Cells["Status"].Value?.ToString() ?? "");
            }
        }

        private void PromeniStatusHitnog(string noviStatus)
        {
            if (tabelaHitnih.CurrentRow == null) return;
            int idx = tabelaHitnih.CurrentRow.Index;
            if (idx < 0 || idx >= prikazaniHitni.Count) return;

            var izabrana = prikazaniHitni[idx];
            var sve = SalonPodaci.UcitajRezervacije();
            var target = sve.FirstOrDefault(r => r.Id == izabrana.Id);
            if (target == null) return;

            target.Status = noviStatus;
            SalonPodaci.SacuvajRezervacije(sve);
            OsveziKpi();
            OsveziTabeluRezervacija();
            OsveziTabeluZaposlenih();
            OsveziTabeluHitnih();
        }
    }
}
