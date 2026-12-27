using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Salon_Lepote_MBelma
{
    public class FrmZaposleni : Form
    {
        private readonly FlowLayoutPanel listaRadnika = new();
        private readonly TabControl tabs = new();
        private readonly Label lblHeaderBadge = new();

        // Tab 1: Raspored izabranog radnika (sebe ili koleginice)
        private readonly Panel profilKartica = new();
        private readonly DataGridView tabelaTermina = new();
        private readonly ComboBox cmbPeriod = new();
        private readonly ComboBox cmbStatus = new();
        private readonly TextBox txtPretraga = new();
        private readonly Label lblKpiUkupno = new();
        private readonly Label lblKpiDanas = new();
        private readonly Label lblKpiCekanje = new();
        private readonly Label lblKpiPlata = new();

        // Tab 2: Pregled celog tima (ko šta radi i kad)
        private readonly DataGridView tabelaTima = new();
        private readonly DataGridView tabelaTimRaspored = new();
        private readonly CheckBox chkSamoDatumTim = new();
        private readonly DateTimePicker dtpTimDatum = new();

        // Tab 3: Slobodni dani (zahtevi)
        private readonly ComboBox cmbZahtevRadnik = new();
        private readonly DateTimePicker dtpOd = new();
        private readonly DateTimePicker dtpDo = new();
        private readonly Label lblBrojDana = new();
        private readonly TextBox txtRazlog = new();
        private readonly CheckBox chkSamoIzabraniZahtevi = new();
        private readonly DataGridView tabelaZahteva = new();
        private readonly Label lblPuniRazlog = new();

        private readonly Zaposleni? _ulogovaniRadnik;
        private List<Zaposleni> sviZaposleni = new();
        private List<Rezervacija> prikazaneRezervacije = new();
        private List<ZahtevZaSlobodneDane> prikazaniZahtevi = new();
        private Zaposleni? izabraniRadnik;

        public FrmZaposleni() : this(null) { }

        public FrmZaposleni(Zaposleni? ulogovaniRadnik)
        {
            _ulogovaniRadnik = ulogovaniRadnik;
            DoubleBuffered = true;
            Text = ulogovaniRadnik != null
                ? $"MBelma  |  {ulogovaniRadnik.Ime}"
                : "MBelma  |  Portal zaposlenih";
            Size = new Size(1280, 790);
            MinimumSize = new Size(1060, 660);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = SalonTheme.Krem;
            Font = new Font("Segoe UI", 9.5F);

            SalonPodaci.OsigurajPocetnePodatke();
            var svi = SalonPodaci.UcitajZaposlene();
            if (_ulogovaniRadnik != null)
            {
                var pronadjeni = svi.FirstOrDefault(z => z.Id == _ulogovaniRadnik.Id) ?? _ulogovaniRadnik;
                sviZaposleni = new List<Zaposleni> { pronadjeni };
                izabraniRadnik = pronadjeni;
            }
            else
            {
                sviZaposleni = svi;
                izabraniRadnik = sviZaposleni.FirstOrDefault();
            }

            NapraviEkran();
            OsveziSve();
        }

        private void NapraviEkran()
        {
            // Dekorativno zaglavlje
            var zaglavlje = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = SalonTheme.Vino,
                Padding = new Padding(26, 12, 26, 10)
            };
            var zlatnaLinija = new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = SalonTheme.Zlatna };

            var emblem = SalonTheme.NapraviAvatar("MB", SalonTheme.VinoTamno, 54, zlatniOkvir: true);
            emblem.Location = new Point(26, 16);

            zaglavlje.Controls.Add(emblem);
            zaglavlje.Controls.Add(new Label
            {
                Text = "MBELMA  ·  PORTAL ZAPOSLENIH",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Georgia", 9F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(94, 18)
            });
            zaglavlje.Controls.Add(new Label
            {
                Text = "Tim salona, raspored termina i zahtevi za slobodne dane",
                ForeColor = Color.White,
                Font = new Font("Georgia", 17F),
                AutoSize = true,
                Location = new Point(92, 40)
            });

            var desnaNav = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 18, 0, 0),
                WrapContents = false
            };

            var btnOdjava = SalonTheme.StilizujHeaderDugme("ODJAVI SE", 122, 38);
            btnOdjava.Margin = new Padding(10, 0, 0, 0);
            btnOdjava.Click += (_, _) => Close();

            lblHeaderBadge.AutoSize = false;
            lblHeaderBadge.Size = new Size(275, 38);
            lblHeaderBadge.TextAlign = ContentAlignment.MiddleCenter;
            lblHeaderBadge.BackColor = SalonTheme.VinoTamno;
            lblHeaderBadge.ForeColor = SalonTheme.ZlatnaSvetla;
            lblHeaderBadge.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            lblHeaderBadge.BorderStyle = BorderStyle.FixedSingle;

            desnaNav.Controls.Add(btnOdjava);
            desnaNav.Controls.Add(lblHeaderBadge);

            zaglavlje.Controls.Add(desnaNav);
            zaglavlje.Controls.Add(zlatnaLinija);

            // Glavni 2-kolonski raspored
            var glavni = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(22, 14, 22, 16),
                BackColor = SalonTheme.Krem
            };
            glavni.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, _ulogovaniRadnik != null ? 0F : 316F));
            glavni.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // Leva kolona: samo u admin/zbirnom režimu (kada je ulogovan jedan radnik, ne dupliramo karticu)
            var leviPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 0, 14, 0),
                BackColor = SalonTheme.Krem,
                Visible = _ulogovaniRadnik == null
            };
            var lblTimNaslov = new Label
            {
                Text = _ulogovaniRadnik != null ? "MOJ PROFIL" : $"TIM SALONA  ({sviZaposleni.Count})",
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 11.5F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 30
            };
            var lblTimPodnaslov = new Label
            {
                Text = _ulogovaniRadnik != null
                    ? "Uvid u tvoje termine, platu i odsustva"
                    : "Klikni na sebe ili koleginicu za pregled termina",
                ForeColor = SalonTheme.SivaTekst,
                Font = new Font("Segoe UI", 8.5F),
                Dock = DockStyle.Top,
                Height = 22
            };

            listaRadnika.Dock = DockStyle.Fill;
            listaRadnika.FlowDirection = FlowDirection.TopDown;
            listaRadnika.WrapContents = false;
            listaRadnika.AutoScroll = true;
            listaRadnika.BackColor = SalonTheme.Krem;
            listaRadnika.Padding = new Padding(0, 6, 0, 0);

            leviPanel.Controls.Add(listaRadnika);
            leviPanel.Controls.Add(lblTimPodnaslov);
            leviPanel.Controls.Add(lblTimNaslov);

            // Desna kolona: uredni tabovi
            tabs.Dock = DockStyle.Fill;
            tabs.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold);
            tabs.Padding = new Point(16, 7);

            var tabMojRaspored = new TabPage("Moj raspored i termini") { BackColor = SalonTheme.Krem, Padding = new Padding(14) };
            var tabTim = new TabPage("Pregled celog tima") { BackColor = SalonTheme.Krem, Padding = new Padding(14) };
            var tabOdsustva = new TabPage("Slobodni dani (zahtevi)") { BackColor = SalonTheme.Krem, Padding = new Padding(14) };

            SastaviTabRaspored(tabMojRaspored);
            if (_ulogovaniRadnik == null)
                SastaviTabPregledTima(tabTim);
            SastaviTabSlobodniDani(tabOdsustva);

            tabs.TabPages.Add(tabMojRaspored);
            if (_ulogovaniRadnik == null)
                tabs.TabPages.Add(tabTim);
            tabs.TabPages.Add(tabOdsustva);

            glavni.Controls.Add(leviPanel, 0, 0);
            glavni.Controls.Add(tabs, 1, 0);

            Controls.Add(glavni);
            Controls.Add(zaglavlje);
        }

        private void SastaviTabRaspored(TabPage tab)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = SalonTheme.Krem
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));

            profilKartica.Dock = DockStyle.Fill;
            profilKartica.BackColor = Color.White;
            profilKartica.BorderStyle = BorderStyle.FixedSingle;
            profilKartica.Margin = new Padding(0, 0, 0, 10);

            var kpiRed = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                BackColor = SalonTheme.Krem,
                Padding = new Padding(0, 2, 0, 2)
            };
            kpiRed.Controls.Add(SalonTheme.NapraviKpiKarticu("Ukupno termina", lblKpiUkupno, 175));
            kpiRed.Controls.Add(SalonTheme.NapraviKpiKarticu("Termini danas", lblKpiDanas, 165));
            kpiRed.Controls.Add(SalonTheme.NapraviKpiKarticu("Na čekanju", lblKpiCekanje, 160));
            kpiRed.Controls.Add(SalonTheme.NapraviKpiKarticu("Mesečna plata", lblKpiPlata, 210));

            var filterRed = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                BackColor = SalonTheme.Krem,
                Padding = new Padding(0, 10, 0, 6)
            };
            filterRed.Controls.Add(new Label { Text = "Period:", AutoSize = true, ForeColor = SalonTheme.Vino, Font = new Font("Segoe UI", 9.3F, FontStyle.Bold), Margin = new Padding(0, 6, 6, 0) });
            cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriod.Width = 154;
            cmbPeriod.Items.AddRange(new object[] { "Svi dani", "Danas", "Sutra", "Narednih 7 dana" });
            cmbPeriod.SelectedIndex = 0;
            cmbPeriod.Margin = new Padding(0, 2, 18, 0);
            cmbPeriod.SelectedIndexChanged += (_, _) => OsveziTabeluTermina();
            filterRed.Controls.Add(cmbPeriod);

            filterRed.Controls.Add(new Label { Text = "Status:", AutoSize = true, ForeColor = SalonTheme.Vino, Font = new Font("Segoe UI", 9.3F, FontStyle.Bold), Margin = new Padding(0, 6, 6, 0) });
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Width = 144;
            cmbStatus.Items.AddRange(new object[] { "Svi statusi", "Na čekanju", "Potvrđeno", "Završeno", "Odbijeno" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.Margin = new Padding(0, 2, 18, 0);
            cmbStatus.SelectedIndexChanged += (_, _) => OsveziTabeluTermina();
            filterRed.Controls.Add(cmbStatus);

            filterRed.Controls.Add(new Label { Text = "Klijent:", AutoSize = true, ForeColor = SalonTheme.Vino, Font = new Font("Segoe UI", 9.3F, FontStyle.Bold), Margin = new Padding(0, 6, 6, 0) });
            txtPretraga.Width = 230;
            txtPretraga.PlaceholderText = "Ime, opcija ili telefon...";
            txtPretraga.BorderStyle = BorderStyle.FixedSingle;
            txtPretraga.Margin = new Padding(0, 2, 0, 0);
            txtPretraga.TextChanged += (_, _) => OsveziTabeluTermina();
            filterRed.Controls.Add(txtPretraga);

            SalonTheme.StilizujTabelu(tabelaTermina);
            tabelaTermina.Dock = DockStyle.Fill;
            tabelaTermina.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaTermina.RowTemplate.Height = 36;

            var akcije = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = SalonTheme.Krem,
                Padding = new Padding(0, 12, 0, 0),
                WrapContents = false
            };
            var btnPotvrdi = SalonTheme.StilizujZelenoDugme("POTVRDI TERMIN", 168, 40);
            var btnZavrsi = SalonTheme.StilizujPrimarnoDugme("OZNAČI ZAVRŠENO", 176, 40);
            var btnOdbij = SalonTheme.StilizujCrvenoDugme("ODBIJ TERMIN", 150, 40);
            var btnOsvezi = SalonTheme.StilizujSekundarnoDugme("Osveži", 104, 40);
            btnPotvrdi.Margin = new Padding(0, 0, 12, 0);
            btnZavrsi.Margin = new Padding(0, 0, 10, 0);
            btnOdbij.Margin = new Padding(0, 0, 10, 0);

            btnPotvrdi.Click += (_, _) => PromeniStatusTermina("Potvrđeno");
            btnZavrsi.Click += (_, _) => PromeniStatusTermina("Završeno");
            btnOdbij.Click += (_, _) => PromeniStatusTermina("Odbijeno");
            btnOsvezi.Click += (_, _) => OsveziSve();

            akcije.Controls.AddRange(new Control[] { btnPotvrdi, btnZavrsi, btnOdbij, btnOsvezi });

            layout.Controls.Add(profilKartica, 0, 0);
            layout.Controls.Add(kpiRed, 0, 1);
            layout.Controls.Add(filterRed, 0, 2);
            layout.Controls.Add(tabelaTermina, 0, 3);
            layout.Controls.Add(akcije, 0, 4);
            tab.Controls.Add(layout);
        }

        private void SastaviTabPregledTima(TabPage tab)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = SalonTheme.Krem
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblGornji = new Label
            {
                Text = "KO ŠTA RADI — pregled svih koleginica, plata i statusa odsustva",
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 10.5F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            SalonTheme.StilizujTabelu(tabelaTima);
            tabelaTima.Dock = DockStyle.Fill;

            var trakaDatum = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = SalonTheme.Krem,
                Padding = new Padding(0, 8, 0, 0),
                WrapContents = false
            };
            trakaDatum.Controls.Add(new Label
            {
                Text = "KADA KO RADI:",
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 5, 16, 0)
            });

            chkSamoDatumTim.Text = "Prikaži samo datum:";
            chkSamoDatumTim.AutoSize = true;
            chkSamoDatumTim.ForeColor = SalonTheme.Vino;
            chkSamoDatumTim.Checked = true;
            chkSamoDatumTim.Margin = new Padding(0, 4, 8, 0);
            chkSamoDatumTim.CheckedChanged += (_, _) => OsveziPregledTima();

            dtpTimDatum.Format = DateTimePickerFormat.Short;
            dtpTimDatum.Width = 135;
            dtpTimDatum.Value = DateTime.Today;
            dtpTimDatum.Margin = new Padding(0, 2, 10, 0);
            dtpTimDatum.ValueChanged += (_, _) => OsveziPregledTima();

            var btnTimDanas = SalonTheme.StilizujSekundarnoDugme("Danas", 82, 29);
            btnTimDanas.Margin = new Padding(0, 1, 6, 0);
            btnTimDanas.Click += (_, _) => { chkSamoDatumTim.Checked = true; dtpTimDatum.Value = DateTime.Today; OsveziPregledTima(); };

            var btnTimSutra = SalonTheme.StilizujSekundarnoDugme("Sutra", 82, 29);
            btnTimSutra.Margin = new Padding(0, 1, 0, 0);
            btnTimSutra.Click += (_, _) => { chkSamoDatumTim.Checked = true; dtpTimDatum.Value = DateTime.Today.AddDays(1); OsveziPregledTima(); };

            trakaDatum.Controls.AddRange(new Control[] { chkSamoDatumTim, dtpTimDatum, btnTimDanas, btnTimSutra });

            SalonTheme.StilizujTabelu(tabelaTimRaspored);
            tabelaTimRaspored.Dock = DockStyle.Fill;

            layout.Controls.Add(lblGornji, 0, 0);
            layout.Controls.Add(tabelaTima, 0, 1);
            layout.Controls.Add(trakaDatum, 0, 2);
            layout.Controls.Add(tabelaTimRaspored, 0, 3);
            tab.Controls.Add(layout);
        }

        private void SastaviTabSlobodniDani(TabPage tab)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = SalonTheme.Krem
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 212F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));

            var formaKartica = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(18, 12, 18, 12),
                Margin = new Padding(0, 0, 0, 10)
            };
            var akcent = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = SalonTheme.Zlatna };
            formaKartica.Controls.Add(akcent);

            var lblNaslovForme = new Label
            {
                Text = "Zatraži slobodne dane (zahtev ide administratoru na odobrenje)",
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 11F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 14)
            };

            var lblRad = new Label { Text = "Zaposleni:", Location = new Point(18, 48), AutoSize = true, ForeColor = SalonTheme.Vino };
            cmbZahtevRadnik.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbZahtevRadnik.Location = new Point(18, 70);
            cmbZahtevRadnik.Width = 220;

            var lblOd = new Label { Text = "Ne radim od:", Location = new Point(256, 48), AutoSize = true, ForeColor = SalonTheme.Vino };
            dtpOd.Format = DateTimePickerFormat.Short;
            dtpOd.MinDate = DateTime.Today;
            dtpOd.Value = DateTime.Today.AddDays(1);
            dtpOd.Location = new Point(256, 70);
            dtpOd.Width = 140;

            var lblDo = new Label { Text = "Do datuma:", Location = new Point(414, 48), AutoSize = true, ForeColor = SalonTheme.Vino };
            dtpDo.Format = DateTimePickerFormat.Short;
            dtpDo.MinDate = DateTime.Today;
            dtpDo.Value = DateTime.Today.AddDays(1);
            dtpDo.Location = new Point(414, 70);
            dtpDo.Width = 140;

            lblBrojDana.Location = new Point(570, 72);
            lblBrojDana.AutoSize = true;
            lblBrojDana.ForeColor = SalonTheme.Vino;
            lblBrojDana.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBrojDana.BackColor = SalonTheme.Krem;
            lblBrojDana.Padding = new Padding(8, 3, 8, 3);

            void AzurirajBrojDana()
            {
                if (dtpDo.Value.Date < dtpOd.Value.Date)
                    dtpDo.Value = dtpOd.Value.Date;
                int dana = (dtpDo.Value.Date - dtpOd.Value.Date).Days + 1;
                lblBrojDana.Text = dana == 1 ? "Ukupno: 1 dan" : $"Ukupno: {dana} dana";
            }
            dtpOd.ValueChanged += (_, _) => AzurirajBrojDana();
            dtpDo.ValueChanged += (_, _) => AzurirajBrojDana();
            AzurirajBrojDana();

            var lblRaz = new Label { Text = "Razlog zašto ne radiš (obavezno):", Location = new Point(18, 106), AutoSize = true, ForeColor = SalonTheme.Vino };

            var brziRazlozi = new FlowLayoutPanel
            {
                Location = new Point(250, 102),
                Size = new Size(560, 26),
                BackColor = Color.White,
                WrapContents = false
            };
            foreach (string predlog in new[] { "Godišnji odmor", "Lekarski pregled", "Porodične obaveze", "Lični razlozi" })
            {
                var chip = new Button
                {
                    Text = predlog,
                    AutoSize = true,
                    Height = 23,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = SalonTheme.Krem,
                    ForeColor = SalonTheme.Vino,
                    Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
                    Margin = new Padding(0, 0, 6, 0),
                    Cursor = Cursors.Hand
                };
                chip.FlatAppearance.BorderColor = SalonTheme.Zlatna;
                chip.Click += (_, _) => txtRazlog.Text = predlog;
                brziRazlozi.Controls.Add(chip);
            }

            txtRazlog.Location = new Point(18, 132);
            txtRazlog.Size = new Size(585, 58);
            txtRazlog.Multiline = true;
            txtRazlog.ScrollBars = ScrollBars.Vertical;
            txtRazlog.PlaceholderText = "Npr. zakazan lekarski pregled, porodična proslava, putovanje...";
            txtRazlog.Font = new Font("Segoe UI", 9.5F);

            var btnPosalji = SalonTheme.StilizujPrimarnoDugme("POŠALJI ZAHTEV", 185, 52);
            btnPosalji.Location = new Point(622, 136);
            btnPosalji.Click += (_, _) => PosaljiZahtevOdsustva();

            formaKartica.Controls.AddRange(new Control[]
            {
                lblNaslovForme, lblRad, cmbZahtevRadnik, lblOd, dtpOd, lblDo, dtpDo,
                lblBrojDana, lblRaz, brziRazlozi, txtRazlog, btnPosalji
            });

            var trakaZahteva = new Panel { Dock = DockStyle.Fill, BackColor = SalonTheme.Krem };
            trakaZahteva.Controls.Add(new Label
            {
                Text = "POSLATI ZAHTEVI ZA SLOBODNE DANE",
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 8)
            });
            chkSamoIzabraniZahtevi.Text = "Samo za izabranog zaposlenog";
            chkSamoIzabraniZahtevi.AutoSize = true;
            chkSamoIzabraniZahtevi.ForeColor = SalonTheme.Vino;
            chkSamoIzabraniZahtevi.Dock = DockStyle.Right;
            chkSamoIzabraniZahtevi.Padding = new Padding(0, 6, 4, 0);
            chkSamoIzabraniZahtevi.CheckedChanged += (_, _) => OsveziTabeluZahteva();
            trakaZahteva.Controls.Add(chkSamoIzabraniZahtevi);

            SalonTheme.StilizujTabelu(tabelaZahteva);
            tabelaZahteva.Dock = DockStyle.Fill;
            tabelaZahteva.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaZahteva.RowTemplate.Height = 36;
            tabelaZahteva.SelectionChanged += (_, _) => AzurirajPuniRazlog();

            var donjaTraka = new Panel { Dock = DockStyle.Fill, BackColor = SalonTheme.Krem, Padding = new Padding(0, 8, 0, 0) };
            lblPuniRazlog.Dock = DockStyle.Fill;
            lblPuniRazlog.BackColor = Color.White;
            lblPuniRazlog.ForeColor = SalonTheme.Vino;
            lblPuniRazlog.Font = new Font("Segoe UI", 9F);
            lblPuniRazlog.Padding = new Padding(10, 6, 10, 6);
            lblPuniRazlog.BorderStyle = BorderStyle.FixedSingle;

            var btnOtkaziZahtev = SalonTheme.StilizujSekundarnoDugme("OTKAŽI ZAHTEV", 160, 42);
            btnOtkaziZahtev.Dock = DockStyle.Right;
            btnOtkaziZahtev.Click += (_, _) => OtkaziZahtevOdsustva();

            var sepPanel = new Panel { Dock = DockStyle.Right, Width = 10, BackColor = SalonTheme.Krem };
            donjaTraka.Controls.Add(lblPuniRazlog);
            donjaTraka.Controls.Add(sepPanel);
            donjaTraka.Controls.Add(btnOtkaziZahtev);

            layout.Controls.Add(formaKartica, 0, 0);
            layout.Controls.Add(trakaZahteva, 0, 1);
            layout.Controls.Add(tabelaZahteva, 0, 2);
            layout.Controls.Add(donjaTraka, 0, 3);
            tab.Controls.Add(layout);
        }

        private void OsveziSve()
        {
            var svi = SalonPodaci.UcitajZaposlene();
            if (_ulogovaniRadnik != null)
            {
                var pronadjeni = svi.FirstOrDefault(z => z.Id == _ulogovaniRadnik.Id) ?? _ulogovaniRadnik;
                sviZaposleni = new List<Zaposleni> { pronadjeni };
                izabraniRadnik = pronadjeni;
                cmbZahtevRadnik.Enabled = false;
                chkSamoIzabraniZahtevi.Checked = true;
                chkSamoIzabraniZahtevi.Visible = false;
            }
            else
            {
                sviZaposleni = svi;
                if (izabraniRadnik == null || !sviZaposleni.Any(z => z.Id == izabraniRadnik.Id))
                    izabraniRadnik = sviZaposleni.FirstOrDefault();
                else
                    izabraniRadnik = sviZaposleni.First(z => z.Id == izabraniRadnik.Id);
            }

            var prethodno = cmbZahtevRadnik.SelectedValue?.ToString() ?? izabraniRadnik?.Id;
            cmbZahtevRadnik.DataSource = null;
            cmbZahtevRadnik.DisplayMember = "Ime";
            cmbZahtevRadnik.ValueMember = "Id";
            cmbZahtevRadnik.DataSource = sviZaposleni.Select(z => new { z.Id, Ime = $"{z.Ime}  ({z.Usluga})" }).ToList();
            if (prethodno != null && sviZaposleni.Any(z => z.Id == prethodno))
                cmbZahtevRadnik.SelectedValue = prethodno;

            var zahtevi = SalonPodaci.UcitajSlobodneDane();
            if (_ulogovaniRadnik != null && izabraniRadnik != null)
                zahtevi = zahtevi.Where(z => string.Equals(z.RadnikIme, izabraniRadnik.Ime, StringComparison.OrdinalIgnoreCase)).ToList();

            int naCekanju = zahtevi.Count(z => z.Status == "Na čekanju");
            string naslovHeader = _ulogovaniRadnik != null && izabraniRadnik != null
                ? izabraniRadnik.Ime
                : $"{sviZaposleni.Count} radnika";
            lblHeaderBadge.Text = naCekanju > 0
                ? $"{naslovHeader}  ·  {naCekanju} zahtev(a) čeka"
                : $"{naslovHeader}  ·  Svi zahtevi obrađeni";

            int odsTabIdx = tabs.TabPages.Count - 1;
            if (odsTabIdx >= 0)
                tabs.TabPages[odsTabIdx].Text = naCekanju > 0 ? $"Slobodni dani ({naCekanju})" : "Slobodni dani (zahtevi)";

            OsveziKarticeRadnika();
            OsveziProfilBaner();
            OsveziTabeluTermina();
            if (_ulogovaniRadnik == null)
                OsveziPregledTima();
            OsveziTabeluZahteva();
        }

        private void OsveziKarticeRadnika()
        {
            listaRadnika.SuspendLayout();
            listaRadnika.Controls.Clear();
            var sveRez = SalonPodaci.UcitajRezervacije();
            var sveOds = SalonPodaci.UcitajSlobodneDane();

            foreach (var radnik in sviZaposleni)
            {
                bool aktivan = izabraniRadnik != null && izabraniRadnik.Id == radnik.Id;
                var rezRadnika = sveRez.Where(r => string.Equals(r.Radnik, radnik.Ime, StringComparison.OrdinalIgnoreCase)).ToList();
                int danasCount = rezRadnika.Count(r => r.Datum.Date == DateTime.Today && r.Status != "Odbijeno");
                int cekaOds = sveOds.Count(o => o.Status == "Na čekanju" && string.Equals(o.RadnikIme, radnik.Ime, StringComparison.OrdinalIgnoreCase));
                bool odsustvoDanas = sveOds.Any(o => o.Status == "Odobreno" && string.Equals(o.RadnikIme, radnik.Ime, StringComparison.OrdinalIgnoreCase) && DateTime.Today >= o.DatumOd.Date && DateTime.Today <= o.DatumDo.Date);

                Color accent = SalonTheme.BojaRadnika(radnik.Usluga);
                var kartica = new Panel
                {
                    Size = new Size(280, 108),
                    Margin = new Padding(0, 0, 0, 10),
                    BackColor = aktivan ? SalonTheme.Vino : Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Cursor = Cursors.Hand
                };

                var linija = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = aktivan ? SalonTheme.Zlatna : accent };
                var avatar = SalonTheme.NapraviAvatar(SalonTheme.Inicijali(radnik.Ime), accent, 42, zlatniOkvir: aktivan);
                avatar.Location = new Point(14, 15);
                avatar.Cursor = Cursors.Hand;

                var lblIme = new Label
                {
                    Text = radnik.Ime,
                    Font = new Font("Georgia", 11F, FontStyle.Bold),
                    ForeColor = aktivan ? Color.White : SalonTheme.Vino,
                    AutoSize = true,
                    Location = new Point(66, 13),
                    Cursor = Cursors.Hand
                };

                var lblUsluga = new Label
                {
                    Text = $"{radnik.Usluga.ToUpperInvariant()}  ·  {rezRadnika.Count} termina",
                    Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                    ForeColor = aktivan ? SalonTheme.ZlatnaSvetla : accent,
                    AutoSize = true,
                    Location = new Point(67, 36),
                    Cursor = Cursors.Hand
                };

                var lblPlata = new Label
                {
                    Text = $"Plata: {SalonPodaci.FormatirajCenu(radnik.Plata)}",
                    Font = new Font("Segoe UI", 8.6F),
                    ForeColor = aktivan ? Color.White : SalonTheme.SivaTekst,
                    AutoSize = true,
                    Location = new Point(67, 56),
                    Cursor = Cursors.Hand
                };

                string statusTekst = odsustvoDanas
                    ? "● Danas ne radi (odsustvo)"
                    : (cekaOds > 0 ? $"● Danas: {danasCount}  ·  zahtev za odsustvo" : $"● Danas: {danasCount} termina");
                Color statusBoja = aktivan
                    ? SalonTheme.ZlatnaSvetla
                    : (odsustvoDanas ? SalonTheme.Crvena : (cekaOds > 0 ? SalonTheme.Amber : SalonTheme.Zelena));

                var lblStatus = new Label
                {
                    Text = statusTekst,
                    Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                    ForeColor = statusBoja,
                    AutoSize = true,
                    Location = new Point(16, 80),
                    Cursor = Cursors.Hand
                };

                void Klik(object? s, EventArgs e)
                {
                    izabraniRadnik = radnik;
                    cmbZahtevRadnik.SelectedValue = radnik.Id;
                    OsveziKarticeRadnika();
                    OsveziProfilBaner();
                    OsveziTabeluTermina();
                    if (chkSamoIzabraniZahtevi.Checked) OsveziTabeluZahteva();
                }

                foreach (Control c in new Control[] { kartica, avatar, lblIme, lblUsluga, lblPlata, lblStatus })
                    c.Click += Klik;

                kartica.Controls.Add(lblStatus);
                kartica.Controls.Add(lblPlata);
                kartica.Controls.Add(lblUsluga);
                kartica.Controls.Add(lblIme);
                kartica.Controls.Add(avatar);
                kartica.Controls.Add(linija);
                listaRadnika.Controls.Add(kartica);
            }
            listaRadnika.ResumeLayout();
        }

        private void OsveziProfilBaner()
        {
            profilKartica.Controls.Clear();
            if (izabraniRadnik == null) return;

            var akcent = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = SalonTheme.BojaRadnika(izabraniRadnik.Usluga) };
            var avatar = SalonTheme.NapraviAvatar(SalonTheme.Inicijali(izabraniRadnik.Ime), SalonTheme.BojaRadnika(izabraniRadnik.Usluga), 54, zlatniOkvir: true);
            avatar.Location = new Point(18, 15);

            var lblIme = new Label
            {
                Text = izabraniRadnik.Ime,
                Font = new Font("Georgia", 15F, FontStyle.Bold),
                ForeColor = SalonTheme.Vino,
                AutoSize = true,
                Location = new Point(86, 13)
            };

            var lblPoz = new Label
            {
                Text = $"Radi: {izabraniRadnik.Pozicija}   ·   Usluga: {izabraniRadnik.Usluga}",
                Font = new Font("Segoe UI", 9.3F),
                ForeColor = SalonTheme.SivaTekst,
                AutoSize = true,
                Location = new Point(88, 42)
            };

            var odsustva = SalonPodaci.UcitajSlobodneDane()
                .Where(o => string.Equals(o.RadnikIme, izabraniRadnik.Ime, StringComparison.OrdinalIgnoreCase) && o.DatumDo.Date >= DateTime.Today)
                .OrderBy(o => o.DatumOd)
                .ToList();

            var najnovije = odsustva.FirstOrDefault(o => o.Status == "Odobreno") ?? odsustva.FirstOrDefault(o => o.Status == "Na čekanju");
            var lblOdsustvo = new Label
            {
                Dock = DockStyle.Right,
                AutoSize = false,
                Width = 310,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 18, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            if (najnovije != null)
            {
                lblOdsustvo.Text = najnovije.Status == "Odobreno"
                    ? $"Odobreno odsustvo:\n{najnovije.PrikazPerioda} ({najnovije.BrojDana} d.)"
                    : $"Zahtev na čekanju:\n{najnovije.PrikazPerioda} ({najnovije.BrojDana} d.)";
                lblOdsustvo.ForeColor = najnovije.Status == "Odobreno" ? SalonTheme.Crvena : SalonTheme.Amber;
            }
            else
            {
                lblOdsustvo.Text = "Status:\n✓ Dostupna za rad";
                lblOdsustvo.ForeColor = SalonTheme.Zelena;
            }

            profilKartica.Controls.Add(lblOdsustvo);
            profilKartica.Controls.Add(lblPoz);
            profilKartica.Controls.Add(lblIme);
            profilKartica.Controls.Add(avatar);
            profilKartica.Controls.Add(akcent);
        }

        private void OsveziTabeluTermina()
        {
            if (izabraniRadnik == null) return;

            var sveRezRadnika = SalonPodaci.UcitajRezervacije()
                .Where(r => string.Equals(r.Radnik, izabraniRadnik.Ime, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.Datum)
                .ThenBy(r => r.Vreme)
                .ToList();

            lblKpiUkupno.Text = sveRezRadnika.Count.ToString();
            lblKpiDanas.Text = sveRezRadnika.Count(r => r.Datum.Date == DateTime.Today && r.Status != "Odbijeno").ToString();
            lblKpiCekanje.Text = sveRezRadnika.Count(r => r.Status == "Na čekanju").ToString();
            lblKpiPlata.Text = SalonPodaci.FormatirajCenu(izabraniRadnik.Plata);

            string period = cmbPeriod.SelectedItem?.ToString() ?? "Svi dani";
            string statusFilter = cmbStatus.SelectedItem?.ToString() ?? "Svi statusi";
            string pretraga = txtPretraga.Text.Trim();

            prikazaneRezervacije = sveRezRadnika
                .Where(r => period switch
                {
                    "Danas" => r.Datum.Date == DateTime.Today,
                    "Sutra" => r.Datum.Date == DateTime.Today.AddDays(1),
                    "Narednih 7 dana" => r.Datum.Date >= DateTime.Today && r.Datum.Date <= DateTime.Today.AddDays(7),
                    _ => true
                })
                .Where(r => statusFilter == "Svi statusi" || string.Equals(r.Status, statusFilter, StringComparison.OrdinalIgnoreCase))
                .Where(r => string.IsNullOrEmpty(pretraga) ||
                            r.Ime.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            r.Telefon.Contains(pretraga, StringComparison.OrdinalIgnoreCase) ||
                            r.Opcija.Contains(pretraga, StringComparison.OrdinalIgnoreCase))
                .ToList();

            tabelaTermina.DataSource = null;
            tabelaTermina.DataSource = prikazaneRezervacije.Select(r => new
            {
                Dan = $"{SalonPodaci.NazivDanaSrpski(r.Datum)}, {r.Datum:dd.MM.yyyy}",
                Vreme = r.Vreme,
                Klijent = r.Ime,
                UslugaOpcija = r.PrikazUsluge,
                Cena = SalonPodaci.FormatirajCenu(r.Cena),
                r.Telefon,
                r.Status
            }).ToList();

            if (tabelaTermina.Columns["UslugaOpcija"] is { } colU) colU.HeaderText = "Šta radi (usluga / opcija)";
            if (tabelaTermina.Columns.Contains("Status"))
            {
                foreach (DataGridViewRow red in tabelaTermina.Rows)
                    SalonTheme.StilizujStatusCeliju(red.Cells["Status"], red.Cells["Status"].Value?.ToString() ?? "");
            }
        }

        private void OsveziPregledTima()
        {
            if (_ulogovaniRadnik != null) return;
            var sveRez = SalonPodaci.UcitajRezervacije();
            var svaOdsustva = SalonPodaci.UcitajSlobodneDane();

            tabelaTima.DataSource = null;
            tabelaTima.DataSource = sviZaposleni.Select(z =>
            {
                var radnikRez = sveRez
                    .Where(r => string.Equals(r.Radnik, z.Ime, StringComparison.OrdinalIgnoreCase) && r.Status != "Odbijeno")
                    .OrderBy(r => r.Datum)
                    .ThenBy(r => r.Vreme)
                    .ToList();
                int danas = radnikRez.Count(r => r.Datum.Date == DateTime.Today);
                var sledeci = radnikRez.FirstOrDefault(r => r.Datum.Date >= DateTime.Today);
                var odobreno = svaOdsustva.FirstOrDefault(o =>
                    o.Status == "Odobreno" &&
                    string.Equals(o.RadnikIme, z.Ime, StringComparison.OrdinalIgnoreCase) &&
                    o.DatumDo.Date >= DateTime.Today);
                var ceka = svaOdsustva.FirstOrDefault(o =>
                    o.Status == "Na čekanju" &&
                    string.Equals(o.RadnikIme, z.Ime, StringComparison.OrdinalIgnoreCase));

                string odsTekst = odobreno != null
                    ? $"Ne radi: {odobreno.PrikazPerioda}"
                    : (ceka != null ? $"Zahtev: {ceka.PrikazPerioda}" : "Radi normalno");

                return new
                {
                    Radnik = z.Ime,
                    StaRadi = z.Pozicija,
                    Plata = SalonPodaci.FormatirajCenu(z.Plata),
                    Danas = danas,
                    SledeciTermin = sledeci != null ? $"{sledeci.Datum:dd.MM} u {sledeci.Vreme}" : "—",
                    Ukupno = radnikRez.Count,
                    Odsustvo = odsTekst
                };
            }).ToList();

            if (tabelaTima.Columns["StaRadi"] is { } c1) c1.HeaderText = "Šta radi";
            if (tabelaTima.Columns["SledeciTermin"] is { } c2) c2.HeaderText = "Sledeći termin";
            if (tabelaTima.Columns["Danas"] is { } c3) c3.HeaderText = "Danas termina";
            if (tabelaTima.Columns["Odsustvo"] is { } c4) c4.HeaderText = "Status / odsustvo";

            var raspored = sveRez
                .Where(r => !chkSamoDatumTim.Checked || r.Datum.Date == dtpTimDatum.Value.Date)
                .OrderBy(r => r.Datum)
                .ThenBy(r => r.Vreme)
                .ThenBy(r => r.Radnik)
                .ToList();

            tabelaTimRaspored.DataSource = null;
            tabelaTimRaspored.DataSource = raspored.Select(r => new
            {
                Dan = $"{SalonPodaci.NazivDanaSrpski(r.Datum)}, {r.Datum:dd.MM.yyyy}",
                Vreme = r.Vreme,
                Radnik = r.Radnik,
                StaRadi = r.PrikazUsluge,
                Klijent = r.Ime,
                Cena = SalonPodaci.FormatirajCenu(r.Cena),
                r.Status
            }).ToList();

            if (tabelaTimRaspored.Columns["StaRadi"] is { } cr) cr.HeaderText = "Šta radi";
            if (tabelaTimRaspored.Columns.Contains("Status"))
            {
                foreach (DataGridViewRow red in tabelaTimRaspored.Rows)
                    SalonTheme.StilizujStatusCeliju(red.Cells["Status"], red.Cells["Status"].Value?.ToString() ?? "");
            }
        }

        private void OsveziTabeluZahteva()
        {
            var svi = SalonPodaci.UcitajSlobodneDane()
                .OrderBy(z => z.Status == "Na čekanju" ? 0 : (z.Status == "Odobreno" ? 1 : 2))
                .ThenBy(z => z.DatumOd)
                .ToList();

            prikazaniZahtevi = (_ulogovaniRadnik == null && (!chkSamoIzabraniZahtevi.Checked || izabraniRadnik == null))
                ? svi
                : svi.Where(z => izabraniRadnik != null && string.Equals(z.RadnikIme, izabraniRadnik.Ime, StringComparison.OrdinalIgnoreCase)).ToList();

            tabelaZahteva.DataSource = null;
            tabelaZahteva.DataSource = prikazaniZahtevi.Select(z => new
            {
                Radnik = z.RadnikIme,
                z.Usluga,
                Period = z.PrikazPerioda,
                Dana = z.BrojDana,
                z.Razlog,
                z.Status,
                NapomenaAdmina = string.IsNullOrWhiteSpace(z.KomentarAdmina) ? "—" : z.KomentarAdmina
            }).ToList();

            if (tabelaZahteva.Columns["NapomenaAdmina"] is { } cn) cn.HeaderText = "Odgovor administratora";
            if (tabelaZahteva.Columns.Contains("Status"))
            {
                foreach (DataGridViewRow red in tabelaZahteva.Rows)
                    SalonTheme.StilizujStatusCeliju(red.Cells["Status"], red.Cells["Status"].Value?.ToString() ?? "");
            }
            AzurirajPuniRazlog();
        }

        private void AzurirajPuniRazlog()
        {
            if (tabelaZahteva.CurrentRow == null || tabelaZahteva.CurrentRow.Index >= prikazaniZahtevi.Count)
            {
                lblPuniRazlog.Text = "Izaberi zahtev u tabeli da vidiš ceo razlog i odgovor administratora.";
                return;
            }
            var z = prikazaniZahtevi[tabelaZahteva.CurrentRow.Index];
            string odp = string.IsNullOrWhiteSpace(z.KomentarAdmina) ? "Nema napomene administratora." : z.KomentarAdmina;
            lblPuniRazlog.Text = $"Razlog ({z.RadnikIme}, {z.PrikazPerioda}): {z.Razlog}   |   Admin: {odp}";
        }

        private void PosaljiZahtevOdsustva()
        {
            string? radnikId = cmbZahtevRadnik.SelectedValue?.ToString();
            var radnik = sviZaposleni.FirstOrDefault(z => z.Id == radnikId) ?? izabraniRadnik;
            if (radnik == null) return;

            if (dtpDo.Value.Date < dtpOd.Value.Date)
            {
                MessageBox.Show("Datum završetka ne može biti pre datuma početka.", "Neispravan period", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRazlog.Text))
            {
                MessageBox.Show("Molimo napiši razlog zašto ne možeš da radiš izabranih datuma.", "Nedostaje razlog", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRazlog.Focus();
                return;
            }

            var svi = SalonPodaci.UcitajSlobodneDane();
            var novi = new ZahtevZaSlobodneDane
            {
                Id = Guid.NewGuid().ToString("N"),
                RadnikId = radnik.Id,
                RadnikIme = radnik.Ime,
                Usluga = radnik.Usluga,
                DatumOd = dtpOd.Value.Date,
                DatumDo = dtpDo.Value.Date,
                Razlog = txtRazlog.Text.Trim(),
                Status = "Na čekanju",
                DatumSlanja = DateTime.Now
            };
            svi.Add(novi);
            SalonPodaci.SacuvajSlobodneDane(svi);

            txtRazlog.Clear();
            MessageBox.Show(
                $"Zahtev za slobodne dane je poslat administratoru!\n\nRadnik: {novi.RadnikIme}\nPeriod: {novi.PrikazPerioda} ({novi.BrojDana} d.)\nRazlog: {novi.Razlog}",
                "Zahtev poslat",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            OsveziSve();
        }

        private void OtkaziZahtevOdsustva()
        {
            if (tabelaZahteva.CurrentRow == null) return;
            int idx = tabelaZahteva.CurrentRow.Index;
            if (idx < 0 || idx >= prikazaniZahtevi.Count) return;

            var izabrani = prikazaniZahtevi[idx];
            if (izabrani.Status != "Na čekanju")
            {
                MessageBox.Show("Moguće je otkazati samo zahtev koji je još uvek 'Na čekanju'.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                $"Da li želiš da otkažeš zahtev za {izabrani.RadnikIme} ({izabrani.PrikazPerioda})?",
                "Potvrda otkazivanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var svi = SalonPodaci.UcitajSlobodneDane();
            svi.RemoveAll(z => z.Id == izabrani.Id);
            SalonPodaci.SacuvajSlobodneDane(svi);
            OsveziSve();
        }

        private void InitializeComponent()
        {

        }

        private void PromeniStatusTermina(string noviStatus)
        {
            if (tabelaTermina.CurrentRow == null) return;
            int indeks = tabelaTermina.CurrentRow.Index;
            if (indeks < 0 || indeks >= prikazaneRezervacije.Count) return;

            var izabrana = prikazaneRezervacije[indeks];
            var sve = SalonPodaci.UcitajRezervacije();
            var target = sve.FirstOrDefault(r => r.Id == izabrana.Id);
            if (target == null) return;

            if (target.JeHitno)
            {
                MessageBox.Show(
                    "Hitne termine (dupla cena) potvrđuje ili odbija isključivo administrator.",
                    "Potrebno odobrenje administratora",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            target.Status = noviStatus;
            SalonPodaci.SacuvajRezervacije(sve);
            OsveziKarticeRadnika();
            OsveziTabeluTermina();
            OsveziPregledTima();
        }
    }
}
