using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Salon_Lepote_MBelma
{
    public partial class FrmPrijava : Form
    {
        private readonly Panel panelUslugaKartice = new();
        private readonly Panel panelOpcijaKontejner = new();
        private readonly FlowLayoutPanel listaOpcija = new();
        private readonly Label lblOpcijeNaslov = new();
        private readonly TableLayoutPanel levaKolona = new();
        private readonly TableLayoutPanel mrezaTermina = new();
        private readonly DateTimePicker izborDatuma = new();
        private readonly Label lblInfoRadnikCena = new();
        private readonly Label lblStatistikaTermina = new();
        private readonly Label lblIzborRezime = new();
        private readonly Button btnDanas = new();
        private readonly Button btnSutra = new();
        private readonly Button btnPrekosutra = new();

        private readonly List<KarticaUslugeRef> karticeUsluga = new();
        private readonly List<StilizovanaOpcijaKontrola> karticeOpcija = new();
        private readonly TableLayoutPanel tabelaKartica = new();

        private sealed class StilizovanaOpcijaKontrola : Control
        {
            public OpcijaUsluge Opcija { get; }
            private bool _izabrana;
            private bool _hover;

            public bool Izabrana
            {
                get => _izabrana;
                set { if (_izabrana != value) { _izabrana = value; Invalidate(); } }
            }

            public StilizovanaOpcijaKontrola(OpcijaUsluge opcija)
            {
                Opcija = opcija;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                Cursor = Cursors.Hand;
                Height = 52;
                Margin = new Padding(0, 0, 0, 7);
                BackColor = Color.White;
            }

            protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                g.Clear(Parent?.BackColor ?? Color.White);

                var rect = new Rectangle(1, 1, Width - 3, Height - 3);
                using var path = SalonTheme.NapraviZaobljenPutanju(rect, 11);

                Color pozadina = _izabrana
                    ? SalonTheme.Vino
                    : (_hover ? Color.FromArgb(245, 236, 224) : Color.FromArgb(252, 248, 243));
                Color ivica = _izabrana
                    ? SalonTheme.Zlatna
                    : (_hover ? SalonTheme.Zlatna : Color.FromArgb(224, 207, 185));

                using (var bgBrush = new SolidBrush(pozadina))
                    g.FillPath(bgBrush, path);
                using (var pen = new Pen(ivica, _izabrana ? 1.8f : 1.1f))
                    g.DrawPath(pen, path);

                // Radio kružić levo
                int rx = 16;
                int ry = (Height - 18) / 2;
                var radioRect = new Rectangle(rx, ry, 18, 18);
                using (var rPen = new Pen(_izabrana ? SalonTheme.ZlatnaSvetla : SalonTheme.Zlatna, 1.6f))
                    g.DrawEllipse(rPen, radioRect);
                if (_izabrana)
                {
                    using var rBrush = new SolidBrush(SalonTheme.ZlatnaSvetla);
                    g.FillEllipse(rBrush, rx + 4, ry + 4, 10, 10);
                }

                // Cena pill desno
                string cenaTekst = Opcija.PrikazCena;
                using var cenaFont = new Font("Segoe UI", 9.0F, FontStyle.Bold);
                var cenaVel = TextRenderer.MeasureText(cenaTekst, cenaFont);
                int pillW = cenaVel.Width + 18;
                int pillH = 26;
                var pillRect = new Rectangle(Width - pillW - 14, (Height - pillH) / 2, pillW, pillH);
                using (var pillPath = SalonTheme.NapraviZaobljenPutanju(pillRect, 12))
                {
                    using var pBrush = new SolidBrush(_izabrana ? SalonTheme.ZlatnaSvetla : Color.FromArgb(240, 229, 214));
                    g.FillPath(pBrush, pillPath);
                }
                TextRenderer.DrawText(g, cenaTekst, cenaFont, pillRect,
                    _izabrana ? SalonTheme.VinoTamno : SalonTheme.Vino,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                // Naziv + kratak opis u sredini
                int tx = 44;
                int maxTw = Math.Max(60, pillRect.Left - tx - 10);
                using var naslovFont = new Font("Georgia", 10.2F, FontStyle.Bold);
                using var opisFont = new Font("Segoe UI", 8.1F);

                var naslovRect = new Rectangle(tx, 7, maxTw, 20);
                var opisRect = new Rectangle(tx, 26, maxTw, 18);

                TextRenderer.DrawText(g, Opcija.Naziv, naslovFont, naslovRect,
                    _izabrana ? Color.White : SalonTheme.Vino,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

                TextRenderer.DrawText(g, Opcija.Opis, opisFont, opisRect,
                    _izabrana ? Color.FromArgb(236, 221, 200) : SalonTheme.SivaTekst,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }

        private sealed class KarticaUslugeRef
        {
            public required Panel SpoljniOkvir { get; init; }
            public required Panel Zaglavlje { get; init; }
            public required Panel DetaljiPanel { get; init; }
            public required Label LblNaslov { get; init; }
            public required Label LblRadnik { get; init; }
            public required Label LblCena { get; init; }
            public required Label LblStrelica { get; init; }
            public required Label LblUkljucenoNaslov { get; init; }
            public required Label LblUkljucenoTekst { get; init; }
            public required Label LblOpisTekst { get; init; }
            public required RowStyle StilReda { get; init; }
            public required UslugaDefinicija Usluga { get; init; }
        }

        private UslugaDefinicija izabranaUsluga;
        private OpcijaUsluge izabranaOpcija;
        private string izabranoVreme = "";
        private string _poslednjiKod = "";
        private string _poslednjiTelefon = "";

        public FrmPrijava()
        {
            DoubleBuffered = true;
            SalonPodaci.OsigurajPocetnePodatke();
            izabranaUsluga = SalonPodaci.KatalogUsluga[0];
            izabranaOpcija = izabranaUsluga.Opcije[0];
            NapraviJavniEkran();
        }

        private void NapraviJavniEkran()
        {
            Text = "Salon lepote  |  MBelma";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1060, 740);
            Size = new Size(1220, 820);
            WindowState = FormWindowState.Maximized;
            BackColor = SalonTheme.Krem;
            Font = new Font("Segoe UI", 10F);

            // --- ZAGLAVLJE (bez slike) ---
            var zaglavlje = new Panel
            {
                Dock = DockStyle.Top,
                Height = 104,
                BackColor = SalonTheme.Vino,
                Padding = new Padding(32, 16, 32, 16)
            };

            var linijaZlatna = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 3,
                BackColor = SalonTheme.Zlatna
            };

            var brend = new Label
            {
                Text = "MBELMA  ·  SALON LEPOTE",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Georgia", 9.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(34, 18)
            };

            var naslov = new Label
            {
                Text = "Lepota počinje trenutkom za sebe.",
                ForeColor = Color.White,
                Font = new Font("Georgia", 22F),
                AutoSize = true,
                Location = new Point(30, 42)
            };

            var panelNav = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 14, 0, 0),
                WrapContents = false
            };

            var btnAdmin = SalonTheme.StilizujHeaderDugme("ADMINISTRACIJA", 168, 42);
            btnAdmin.Margin = new Padding(12, 0, 0, 0);
            btnAdmin.Click += (_, _) => PrikaziAdministraciju();

            var btnZaposleni = SalonTheme.StilizujHeaderDugme("ZAPOSLENI", 142, 42);
            btnZaposleni.Margin = new Padding(12, 0, 0, 0);
            btnZaposleni.Click += (_, _) => PrikaziZaposlene();

            var btnStatusTermina = SalonTheme.StilizujHeaderDugme("STATUS TERMINA", 164, 42);
            btnStatusTermina.Margin = new Padding(12, 0, 0, 0);
            btnStatusTermina.Click += (_, _) => SalonTheme.PrikaziStatusKlijenta(this, _poslednjiKod, _poslednjiTelefon);

            var btnHitniTermini = SalonTheme.StilizujHeaderDugme("HITNI TERMINI", 158, 42);
            btnHitniTermini.Margin = new Padding(0, 0, 0, 0);
            btnHitniTermini.ForeColor = Color.FromArgb(255, 195, 195);
            btnHitniTermini.Click += (_, _) =>
            {
                var hitna = SalonTheme.PrikaziHitneTermine(this);
                if (hitna != null)
                {
                    _poslednjiKod = hitna.KodRezervacije;
                    _poslednjiTelefon = hitna.Telefon;
                    OsveziTermine();
                }
            };

            panelNav.Controls.Add(btnAdmin);
            panelNav.Controls.Add(btnZaposleni);
            panelNav.Controls.Add(btnStatusTermina);
            panelNav.Controls.Add(btnHitniTermini);

            zaglavlje.Controls.Add(panelNav);
            zaglavlje.Controls.Add(brend);
            zaglavlje.Controls.Add(naslov);
            zaglavlje.Controls.Add(linijaZlatna);

            // --- GLAVNI SADRŽAJ ---
            var glavniWrap = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 18, 30, 22),
                BackColor = SalonTheme.Krem,
                AutoScroll = true
            };

            var podnaslov = new Label
            {
                Text = "Izaberite uslugu, opciju (ako je dostupna), datum i slobodan termin. Vaš zahtev stiže salonu na potvrdu.",
                ForeColor = SalonTheme.SivaTekst,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Top,
                Height = 28
            };

            var raspored = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = SalonTheme.Krem,
                Margin = new Padding(0, 8, 0, 0)
            };
            raspored.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            raspored.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            raspored.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // --- LEVA KOLONA: USLUGE + OPCIJE ---
            levaKolona.Dock = DockStyle.Fill;
            levaKolona.ColumnCount = 1;
            levaKolona.RowCount = 3;
            levaKolona.Padding = new Padding(0, 0, 18, 0);
            levaKolona.BackColor = SalonTheme.Krem;
            levaKolona.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            levaKolona.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            levaKolona.RowStyles.Add(new RowStyle(SizeType.Absolute, 226F));

            var lblUslugeNaslov = new Label
            {
                Text = "1. IZABERITE USLUGU",
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 13F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            panelUslugaKartice.Dock = DockStyle.Fill;
            panelUslugaKartice.BackColor = SalonTheme.Krem;
            panelUslugaKartice.AutoScroll = true;
            panelUslugaKartice.Resize += (_, _) => PrilagodiVisineKartica();

            tabelaKartica.Dock = DockStyle.Top;
            tabelaKartica.AutoSize = true;
            tabelaKartica.ColumnCount = 1;
            tabelaKartica.BackColor = SalonTheme.Krem;
            tabelaKartica.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            foreach (var usluga in SalonPodaci.KatalogUsluga)
            {
                var rowStyle = new RowStyle(SizeType.Absolute, 68F);
                var kartica = NapraviKarticuUsluge(usluga, rowStyle);
                tabelaKartica.RowStyles.Add(rowStyle);
                tabelaKartica.Controls.Add(kartica);
            }
            panelUslugaKartice.Controls.Add(tabelaKartica);

            // Zaobljena elegantna kartica za opcije (Manikir: Gel lak / Korekcija / Izlivanje, Farbanje: Farba / Pramenovi)
            panelOpcijaKontejner.Dock = DockStyle.Fill;
            panelOpcijaKontejner.BackColor = SalonTheme.Krem;
            panelOpcijaKontejner.BorderStyle = BorderStyle.None;
            panelOpcijaKontejner.Padding = new Padding(18, 14, 18, 12);
            panelOpcijaKontejner.Margin = new Padding(0, 10, 0, 0);
            panelOpcijaKontejner.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var rect = new Rectangle(1, 1, panelOpcijaKontejner.Width - 3, panelOpcijaKontejner.Height - 3);
                using var path = SalonTheme.NapraviZaobljenPutanju(rect, 14);
                using (var bg = new SolidBrush(Color.White))
                    g.FillPath(bg, path);
                using (var pen = new Pen(Color.FromArgb(214, 190, 155), 1.3f))
                    g.DrawPath(pen, path);
                using (var topBar = new SolidBrush(SalonTheme.Zlatna))
                    g.FillRectangle(topBar, 22, 1, Math.Max(40, panelOpcijaKontejner.Width - 44), 3);
            };
            panelOpcijaKontejner.Resize += (_, _) =>
            {
                panelOpcijaKontejner.Invalidate();
                PrilagodiSirinuOpcija();
            };

            lblOpcijeNaslov.Dock = DockStyle.Top;
            lblOpcijeNaslov.Height = 28;
            lblOpcijeNaslov.ForeColor = SalonTheme.Vino;
            lblOpcijeNaslov.Font = new Font("Georgia", 10.2F, FontStyle.Bold);
            lblOpcijeNaslov.BackColor = Color.White;
            lblOpcijeNaslov.TextAlign = ContentAlignment.MiddleLeft;

            listaOpcija.Dock = DockStyle.Fill;
            listaOpcija.BackColor = Color.White;
            listaOpcija.FlowDirection = FlowDirection.TopDown;
            listaOpcija.WrapContents = false;
            listaOpcija.AutoScroll = false;
            listaOpcija.Padding = new Padding(0, 6, 0, 0);

            panelOpcijaKontejner.Controls.Add(listaOpcija);
            panelOpcijaKontejner.Controls.Add(lblOpcijeNaslov);

            levaKolona.Controls.Add(lblUslugeNaslov, 0, 0);
            levaKolona.Controls.Add(panelUslugaKartice, 0, 1);
            levaKolona.Controls.Add(panelOpcijaKontejner, 0, 2);

            // --- DESNA KOLONA: UREĐENA KARTICA "SLOBODNI TERMINI" ---
            var desnaKartica = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SalonTheme.Krem,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(22, 16, 22, 18),
                Margin = new Padding(6, 0, 0, 0)
            };
            desnaKartica.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var rect = new Rectangle(1, 1, desnaKartica.Width - 3, desnaKartica.Height - 3);
                using var path = SalonTheme.NapraviZaobljenPutanju(rect, 14);
                using (var bg = new SolidBrush(Color.White))
                    g.FillPath(bg, path);
                using (var pen = new Pen(Color.FromArgb(214, 190, 155), 1.3f))
                    g.DrawPath(pen, path);
                using (var topBar = new SolidBrush(SalonTheme.Zlatna))
                    g.FillRectangle(topBar, 24, 1, Math.Max(40, desnaKartica.Width - 48), 4);
            };
            desnaKartica.Resize += (_, _) => desnaKartica.Invalidate();

            var desniLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = Color.White,
                Padding = new Padding(0, 8, 0, 0)
            };
            desniLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));   // Naslov + brojač
            desniLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));   // Radnik / usluga / cena traka
            desniLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));   // Datum + brzi dugmići
            desniLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // Mreža termina 4x5
            desniLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));   // Legenda
            desniLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));   // Rezime + dugme

            // Row 0: Naslov + statistika
            var redNaslov = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var lblTerminiNaslov = new Label
            {
                Text = "2. SLOBODNI TERMINI",
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 6)
            };
            lblStatistikaTermina.Dock = DockStyle.Right;
            lblStatistikaTermina.AutoSize = true;
            lblStatistikaTermina.ForeColor = SalonTheme.Zelena;
            lblStatistikaTermina.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatistikaTermina.TextAlign = ContentAlignment.MiddleRight;
            lblStatistikaTermina.Padding = new Padding(0, 8, 2, 0);
            redNaslov.Controls.Add(lblTerminiNaslov);
            redNaslov.Controls.Add(lblStatistikaTermina);

            // Row 1: Traka sa radnikom i cenom
            var trakaInfo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SalonTheme.Krem,
                Padding = new Padding(12, 0, 12, 0),
                Margin = new Padding(0, 2, 0, 4)
            };
            lblInfoRadnikCena.Dock = DockStyle.Fill;
            lblInfoRadnikCena.ForeColor = SalonTheme.Vino;
            lblInfoRadnikCena.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblInfoRadnikCena.TextAlign = ContentAlignment.MiddleLeft;
            trakaInfo.Controls.Add(lblInfoRadnikCena);

            // Row 2: Izbor datuma + brzi izbor dana
            var redDatum = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                WrapContents = false,
                Padding = new Padding(0, 7, 0, 0)
            };
            izborDatuma.Format = DateTimePickerFormat.Long;
            izborDatuma.MinDate = DateTime.Today;
            izborDatuma.Value = DateTime.Today;
            izborDatuma.Width = 250;
            izborDatuma.Font = new Font("Segoe UI", 9.5F);
            izborDatuma.CalendarTitleBackColor = SalonTheme.Vino;
            izborDatuma.Margin = new Padding(0, 3, 12, 0);
            izborDatuma.ValueChanged += (_, _) =>
            {
                izabranoVreme = "";
                OznaciBrziDatum();
                OsveziTermine();
                AzurirajRezime();
            };

            StilizujBrziDatumDugme(btnDanas, "Danas", 0);
            StilizujBrziDatumDugme(btnSutra, "Sutra", 1);
            StilizujBrziDatumDugme(btnPrekosutra, "+2 dana", 2);

            redDatum.Controls.AddRange(new Control[] { izborDatuma, btnDanas, btnSutra, btnPrekosutra });

            // Row 3: Mreža termina (4 kolone x 5 redova = 20 ujednačenih termina 09:00 - 18:30)
            mrezaTermina.Dock = DockStyle.Fill;
            mrezaTermina.ColumnCount = 4;
            mrezaTermina.RowCount = 5;
            mrezaTermina.BackColor = Color.White;
            mrezaTermina.Padding = new Padding(0, 6, 0, 4);
            for (int c = 0; c < 4; c++) mrezaTermina.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            for (int r = 0; r < 5; r++) mrezaTermina.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));

            // Row 4: Legenda
            var legenda = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(2, 6, 0, 0),
                WrapContents = false
            };
            DodajStavkuLegende(legenda, Color.White, SalonTheme.Zlatna, "Slobodan termin");
            DodajStavkuLegende(legenda, SalonTheme.Vino, SalonTheme.Zlatna, "Izabran termin");
            DodajStavkuLegende(legenda, SalonTheme.ZauzetoBg, SalonTheme.ZauzetoIvica, "Zauzeto / na čekanju");

            // Row 5: Rezime i dugme za rezervaciju
            var donjaTraka = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SalonTheme.Krem,
                Padding = new Padding(14, 8, 14, 8),
                Margin = new Padding(0, 4, 0, 0)
            };

            lblIzborRezime.Dock = DockStyle.Fill;
            lblIzborRezime.ForeColor = SalonTheme.Vino;
            lblIzborRezime.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblIzborRezime.TextAlign = ContentAlignment.MiddleLeft;

            var btnZakazi = SalonTheme.StilizujPrimarnoDugme("ZATRAŽI REZERVACIJU", 220, 46);
            btnZakazi.Dock = DockStyle.Right;
            btnZakazi.Click += (_, _) => PodnesiRezervaciju();

            donjaTraka.Controls.Add(lblIzborRezime);
            donjaTraka.Controls.Add(btnZakazi);

            desniLayout.Controls.Add(redNaslov, 0, 0);
            desniLayout.Controls.Add(trakaInfo, 0, 1);
            desniLayout.Controls.Add(redDatum, 0, 2);
            desniLayout.Controls.Add(mrezaTermina, 0, 3);
            desniLayout.Controls.Add(legenda, 0, 4);
            desniLayout.Controls.Add(donjaTraka, 0, 5);

            desnaKartica.Controls.Add(desniLayout);

            raspored.Controls.Add(levaKolona, 0, 0);
            raspored.Controls.Add(desnaKartica, 1, 0);

            glavniWrap.Controls.Add(raspored);
            glavniWrap.Controls.Add(podnaslov);

            Controls.Add(glavniWrap);
            Controls.Add(zaglavlje);

            OznaciUslugu();
            OsveziOpcije();
            OznaciBrziDatum();
            OsveziTermine();
            AzurirajRezime();
            SalonTheme.DodajStrelicuNavigacije(this, jeNapred: false, () =>
            {
                DialogResult = DialogResult.Retry;
                Close();
            });
            Shown += (_, _) => { PrilagodiVisineKartica(); PrilagodiSirinuOpcija(); };
        }

        private Panel NapraviKarticuUsluge(UslugaDefinicija usluga, RowStyle rowStyle)
        {
            var spoljniOkvir = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 4, 8),
                Padding = new Padding(2),
                BackColor = SalonTheme.Krem,
                BorderStyle = BorderStyle.None,
                Cursor = Cursors.Hand
            };

            spoljniOkvir.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                bool aktivna = usluga.Naziv == izabranaUsluga.Naziv;
                var rect = new Rectangle(1, 1, spoljniOkvir.Width - 3, spoljniOkvir.Height - 3);
                using var path = SalonTheme.NapraviZaobljenPutanju(rect, 11);
                using (var bg = new SolidBrush(aktivna ? Color.FromArgb(253, 249, 244) : Color.White))
                    g.FillPath(bg, path);
                using (var pen = new Pen(aktivna ? SalonTheme.Zlatna : Color.FromArgb(224, 211, 195), aktivna ? 1.6f : 1.1f))
                    g.DrawPath(pen, path);
            };
            spoljniOkvir.Resize += (_, _) => spoljniOkvir.Invalidate();

            // Gornji deo kartice (uvek vidljiv)
            var zaglavlje = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                Padding = new Padding(14, 8, 12, 6),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            zaglavlje.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                bool aktivna = usluga.Naziv == izabranaUsluga.Naziv;
                if (aktivna)
                {
                    var rect = new Rectangle(0, 0, zaglavlje.Width, zaglavlje.Height + 10);
                    using var path = SalonTheme.NapraviZaobljenPutanju(rect, 9);
                    using var bg = new SolidBrush(SalonTheme.Vino);
                    g.FillPath(bg, path);
                }
                // Suptilna obojena tačkica levo pored naziva
                using var dot = new SolidBrush(aktivna ? SalonTheme.ZlatnaSvetla : SalonTheme.BojaRadnika(usluga.Naziv));
                g.FillEllipse(dot, 13, 15, 9, 9);
            };
            zaglavlje.Resize += (_, _) => zaglavlje.Invalidate();

            var lblStrelica = new Label
            {
                Text = "▾",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = SalonTheme.Zlatna,
                BackColor = Color.Transparent,
                Dock = DockStyle.Right,
                Width = 24,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            var lblCena = new Label
            {
                Text = usluga.PrikazRasponaCene,
                Font = new Font("Segoe UI", 9.3F, FontStyle.Bold),
                ForeColor = SalonTheme.Vino,
                BackColor = Color.Transparent,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(6, 0, 6, 0),
                Cursor = Cursors.Hand
            };

            var lblNaslov = new Label
            {
                Text = usluga.Naziv,
                Font = new Font("Georgia", 11.4F, FontStyle.Bold),
                ForeColor = SalonTheme.Vino,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(28, 9),
                Cursor = Cursors.Hand
            };

            string radnik = SalonPodaci.PronadjiRadnikaZaUslugu(usluga.Naziv);
            var lblRadnik = new Label
            {
                Text = $"Radnik: {radnik}",
                Font = new Font("Segoe UI", 8.6F),
                ForeColor = SalonTheme.SivaTekst,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(29, 34),
                Cursor = Cursors.Hand
            };

            zaglavlje.Controls.Add(lblNaslov);
            zaglavlje.Controls.Add(lblRadnik);
            zaglavlje.Controls.Add(lblCena);
            zaglavlje.Controls.Add(lblStrelica);

            // Prošireni panel ispod naziva (vidljiv samo kada je ova usluga izabrana)
            var detaljiPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(253, 249, 244),
                Padding = new Padding(14, 10, 14, 8),
                Visible = false,
                Cursor = Cursors.Hand
            };

            var zlatnaLinijaLevo = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = SalonTheme.Zlatna
            };

            var detaljiStack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 0, 4, 0)
            };
            detaljiStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detaljiStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detaljiStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblUkljucenoNaslov = new Label
            {
                Text = "✦  Uključeno u uslugu:",
                Font = new Font("Segoe UI", 8.6F, FontStyle.Bold),
                ForeColor = SalonTheme.Vino,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 2),
                Cursor = Cursors.Hand
            };

            var lblUkljucenoTekst = new Label
            {
                Text = usluga.Ukljuceno,
                Font = new Font("Segoe UI", 8.9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(62, 42, 38),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6),
                Cursor = Cursors.Hand
            };

            var lblOpisTekst = new Label
            {
                Text = usluga.DetaljanOpis,
                Font = new Font("Segoe UI", 8.7F, FontStyle.Italic),
                ForeColor = SalonTheme.SivaTekst,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 0),
                Cursor = Cursors.Hand
            };

            detaljiStack.Controls.Add(lblUkljucenoNaslov, 0, 0);
            detaljiStack.Controls.Add(lblUkljucenoTekst, 0, 1);
            detaljiStack.Controls.Add(lblOpisTekst, 0, 2);

            detaljiPanel.Controls.Add(detaljiStack);
            detaljiPanel.Controls.Add(zlatnaLinijaLevo);

            spoljniOkvir.Controls.Add(detaljiPanel);
            spoljniOkvir.Controls.Add(zaglavlje);

            void KlikNaKarticu(object? sender, EventArgs e)
            {
                izabranaUsluga = usluga;
                izabranaOpcija = usluga.Opcije[0];
                izabranoVreme = "";
                OznaciUslugu();
                OsveziOpcije();
                OsveziTermine();
                AzurirajRezime();
            }

            foreach (Control c in new Control[]
            {
                spoljniOkvir, zaglavlje, lblNaslov, lblRadnik, lblCena, lblStrelica,
                detaljiPanel, detaljiStack, lblUkljucenoNaslov, lblUkljucenoTekst, lblOpisTekst
            })
            {
                c.Click += KlikNaKarticu;
            }

            karticeUsluga.Add(new KarticaUslugeRef
            {
                SpoljniOkvir = spoljniOkvir,
                Zaglavlje = zaglavlje,
                DetaljiPanel = detaljiPanel,
                LblNaslov = lblNaslov,
                LblRadnik = lblRadnik,
                LblCena = lblCena,
                LblStrelica = lblStrelica,
                LblUkljucenoNaslov = lblUkljucenoNaslov,
                LblUkljucenoTekst = lblUkljucenoTekst,
                LblOpisTekst = lblOpisTekst,
                StilReda = rowStyle,
                Usluga = usluga
            });
            return spoljniOkvir;
        }

        private void StilizujBrziDatumDugme(Button btn, string tekst, int offsetDana)
        {
            btn.Text = tekst;
            btn.Size = new Size(78, 30);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            btn.Margin = new Padding(0, 1, 6, 0);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderColor = SalonTheme.Zlatna;
            btn.Click += (_, _) =>
            {
                izborDatuma.Value = DateTime.Today.AddDays(offsetDana);
            };
        }

        private void OznaciBrziDatum()
        {
            void Primeni(Button b, bool aktivan)
            {
                b.BackColor = aktivan ? SalonTheme.Vino : Color.White;
                b.ForeColor = aktivan ? Color.White : SalonTheme.Vino;
            }
            DateTime d = izborDatuma.Value.Date;
            Primeni(btnDanas, d == DateTime.Today);
            Primeni(btnSutra, d == DateTime.Today.AddDays(1));
            Primeni(btnPrekosutra, d == DateTime.Today.AddDays(2));
        }

        private static void DodajStavkuLegende(FlowLayoutPanel panel, Color boja, Color ivica, string tekst)
        {
            var kutija = new Panel
            {
                Size = new Size(16, 16),
                BackColor = boja,
                Margin = new Padding(0, 2, 6, 0),
                BorderStyle = BorderStyle.FixedSingle
            };
            kutija.Paint += (_, e) =>
            {
                using var pen = new Pen(ivica);
                e.Graphics.DrawRectangle(pen, 0, 0, kutija.Width - 1, kutija.Height - 1);
            };
            var lbl = new Label
            {
                Text = tekst,
                AutoSize = true,
                ForeColor = SalonTheme.SivaTekst,
                Font = new Font("Segoe UI", 8.8F),
                Margin = new Padding(0, 1, 18, 0)
            };
            panel.Controls.Add(kutija);
            panel.Controls.Add(lbl);
        }

        private void OznaciUslugu()
        {
            tabelaKartica.SuspendLayout();
            foreach (var k in karticeUsluga)
            {
                bool aktivna = k.Usluga.Naziv == izabranaUsluga.Naziv;
                k.Zaglavlje.BackColor = aktivna ? SalonTheme.Vino : Color.White;
                k.LblNaslov.ForeColor = aktivna ? Color.White : SalonTheme.Vino;
                k.LblRadnik.ForeColor = aktivna ? SalonTheme.ZlatnaSvetla : SalonTheme.SivaTekst;
                k.LblCena.ForeColor = aktivna ? SalonTheme.ZlatnaSvetla : SalonTheme.Vino;
                k.LblStrelica.Text = aktivna ? "▴" : "▾";
                k.LblStrelica.ForeColor = aktivna ? SalonTheme.ZlatnaSvetla : SalonTheme.Zlatna;
                k.LblRadnik.Text = $"Radnik: {SalonPodaci.PronadjiRadnikaZaUslugu(k.Usluga.Naziv)}";
                k.DetaljiPanel.Visible = aktivna;
                k.SpoljniOkvir.Invalidate();
                k.Zaglavlje.Invalidate();
            }
            tabelaKartica.ResumeLayout();
            PrilagodiVisineKartica();
        }

        private void PrilagodiVisineKartica()
        {
            int dostupnaSirina = Math.Max(260, panelUslugaKartice.ClientSize.Width - 68);
            tabelaKartica.SuspendLayout();
            foreach (var k in karticeUsluga)
            {
                bool aktivna = k.Usluga.Naziv == izabranaUsluga.Naziv;
                if (!aktivna)
                {
                    k.StilReda.Height = 68F;
                    continue;
                }

                k.LblUkljucenoNaslov.MaximumSize = new Size(dostupnaSirina, 0);
                k.LblUkljucenoTekst.MaximumSize = new Size(dostupnaSirina, 0);
                k.LblOpisTekst.MaximumSize = new Size(dostupnaSirina, 0);

                int h1 = k.LblUkljucenoNaslov.GetPreferredSize(new Size(dostupnaSirina, 0)).Height;
                int h2 = k.LblUkljucenoTekst.GetPreferredSize(new Size(dostupnaSirina, 0)).Height;
                int h3 = k.LblOpisTekst.GetPreferredSize(new Size(dostupnaSirina, 0)).Height;

                int ukupnaVisina = 58 + 20 + h1 + h2 + h3 + 30;
                k.StilReda.Height = Math.Max(156F, ukupnaVisina);
            }
            tabelaKartica.ResumeLayout(true);
        }

        private void OsveziOpcije()
        {
            listaOpcija.SuspendLayout();
            listaOpcija.Controls.Clear();
            karticeOpcija.Clear();

            lblOpcijeNaslov.Text = izabranaUsluga.ImaViseOpcija
                ? $"✦  IZABERITE VARIJANTU — {izabranaUsluga.Naziv.ToUpperInvariant()}"
                : $"✦  IZABRANI TRETMAN — {izabranaUsluga.Naziv.ToUpperInvariant()}";

            // Dinamički prilagodi visinu donje kartice da sve opcije lepo stanu bez praznine
            int zelenaVisina = izabranaUsluga.Opcije.Count switch
            {
                1 => 122,
                2 => 182,
                _ => 240
            };
            levaKolona.RowStyles[2].Height = zelenaVisina;

            foreach (var opcija in izabranaUsluga.Opcije)
            {
                var stavka = new StilizovanaOpcijaKontrola(opcija)
                {
                    Width = Math.Max(220, listaOpcija.ClientSize.Width - 4)
                };
                stavka.Click += (_, _) =>
                {
                    izabranaOpcija = opcija;
                    OznaciOpciju();
                    AzurirajRezime();
                };
                listaOpcija.Controls.Add(stavka);
                karticeOpcija.Add(stavka);
            }
            listaOpcija.ResumeLayout();
            OznaciOpciju();
            PrilagodiSirinuOpcija();
        }

        private void PrilagodiSirinuOpcija()
        {
            int sirina = Math.Max(220, listaOpcija.ClientSize.Width - 4);
            foreach (var stavka in karticeOpcija)
                stavka.Width = sirina;
        }

        private void OznaciOpciju()
        {
            foreach (var stavka in karticeOpcija)
                stavka.Izabrana = stavka.Opcija.Naziv == izabranaOpcija.Naziv;
        }

        private static bool JeTerminProsao(DateTime datum, string vreme)
        {
            if (datum.Date < DateTime.Today) return true;
            if (datum.Date > DateTime.Today) return false;
            if (!TimeSpan.TryParse(vreme, out var satiMinuti)) return false;
            return datum.Date.Add(satiMinuti) <= DateTime.Now;
        }

        private void OsveziTermine()
        {
            mrezaTermina.SuspendLayout();
            mrezaTermina.Controls.Clear();

            string radnik = SalonPodaci.PronadjiRadnikaZaUslugu(izabranaUsluga.Naziv);
            bool naOdsustvu = SalonPodaci.JeRadnikNaOdsustvu(radnik, izborDatuma.Value.Date, out var odsustvo);
            var sveRezervacije = SalonPodaci.UcitajRezervacije();
            var zauzeti = sveRezervacije
                .Where(r =>
                    r.Datum.Date == izborDatuma.Value.Date &&
                    r.Status != "Odbijeno" &&
                    string.Equals(r.Radnik, radnik, StringComparison.OrdinalIgnoreCase))
                .Select(r => r.Vreme)
                .ToHashSet();

            var vremena = new List<string>();
            for (int sat = 9; sat <= 18; sat++)
            {
                vremena.Add($"{sat:00}:00");
                vremena.Add($"{sat:00}:30");
            }

            if (!string.IsNullOrWhiteSpace(izabranoVreme) && JeTerminProsao(izborDatuma.Value.Date, izabranoVreme))
                izabranoVreme = "";

            int slobodnih = 0;
            int zauzetih = 0;
            int proslih = 0;

            for (int i = 0; i < vremena.Count; i++)
            {
                string vreme = vremena[i];
                bool prosao = JeTerminProsao(izborDatuma.Value.Date, vreme);
                bool zauzet = !prosao && (naOdsustvu || zauzeti.Contains(vreme));
                bool nedostupan = prosao || zauzet;

                if (prosao) proslih++;
                else if (zauzet) zauzetih++;
                else slobodnih++;

                bool izabran = !nedostupan && izabranoVreme == vreme;
                string tekst = prosao
                    ? $"{vreme}\nProšlo"
                    : (naOdsustvu
                        ? $"{vreme}\nNe radi"
                        : (zauzet ? $"{vreme}\nZauzeto" : (izabran ? $"{vreme}\nIzabrano" : $"{vreme}\nSlobodno")));

                var dugme = new Button
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(4),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Text = tekst,
                    BackColor = nedostupan ? SalonTheme.ZauzetoBg : (izabran ? SalonTheme.Vino : Color.White),
                    ForeColor = nedostupan ? SalonTheme.ZauzetoTekst : (izabran ? Color.White : SalonTheme.Vino),
                    Enabled = !nedostupan,
                    Cursor = nedostupan ? Cursors.Default : Cursors.Hand,
                    Tag = vreme
                };
                dugme.FlatAppearance.BorderColor = nedostupan ? SalonTheme.ZauzetoIvica : SalonTheme.Zlatna;
                dugme.FlatAppearance.BorderSize = izabran ? 2 : 1;
                if (!nedostupan)
                {
                    dugme.FlatAppearance.MouseOverBackColor = SalonTheme.KremTamniji;
                    dugme.Click += (_, _) =>
                    {
                        izabranoVreme = vreme;
                        OznaciIzabraniTermin();
                        AzurirajRezime();
                    };
                }

                mrezaTermina.Controls.Add(dugme, i % 4, i / 4);
            }

            if (naOdsustvu && odsustvo != null)
            {
                lblStatistikaTermina.Text = $"{radnik} ne radi ({odsustvo.PrikazPerioda})";
                lblStatistikaTermina.ForeColor = SalonTheme.Crvena;
            }
            else
            {
                lblStatistikaTermina.Text = proslih > 0
                    ? $"{slobodnih} slobodnih  ·  {zauzetih} zauzetih  ·  {proslih} prošlo"
                    : $"{slobodnih} slobodnih  ·  {zauzetih} zauzetih";
                lblStatistikaTermina.ForeColor = slobodnih > 0 ? SalonTheme.Zelena : SalonTheme.Crvena;
            }
            mrezaTermina.ResumeLayout();
        }

        private void OznaciIzabraniTermin()
        {
            foreach (Control c in mrezaTermina.Controls)
            {
                if (c is not Button b || !b.Enabled || b.Tag is not string vreme) continue;
                bool izabran = vreme == izabranoVreme;
                b.BackColor = izabran ? SalonTheme.Vino : Color.White;
                b.ForeColor = izabran ? Color.White : SalonTheme.Vino;
                b.Text = izabran ? $"{vreme}\nIzabrano" : $"{vreme}\nSlobodno";
                b.FlatAppearance.BorderSize = izabran ? 2 : 1;
            }
        }

        private void AzurirajRezime()
        {
            string radnik = SalonPodaci.PronadjiRadnikaZaUslugu(izabranaUsluga.Naziv);
            lblInfoRadnikCena.Text = $"Radnik: {radnik}   ·   {izabranaOpcija.Naziv}   ·   Cena: {izabranaOpcija.PrikazCena}";

            if (string.IsNullOrWhiteSpace(izabranoVreme))
            {
                lblIzborRezime.Text = $"{izabranaUsluga.Naziv} ({izabranaOpcija.Naziv})  ·  {izabranaOpcija.PrikazCena}\nIzaberite slobodan termin iz tabele iznad.";
            }
            else
            {
                lblIzborRezime.Text = $"{izabranaUsluga.Naziv} — {izabranaOpcija.Naziv}  ·  {radnik}\n{izborDatuma.Value:dd.MM.yyyy} u {izabranoVreme}  ·  {izabranaOpcija.PrikazCena}";
            }
        }

        private void PodnesiRezervaciju()
        {
            if (string.IsNullOrWhiteSpace(izabranoVreme))
            {
                MessageBox.Show("Prvo izaberite slobodan termin.", "Izaberite termin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (JeTerminProsao(izborDatuma.Value.Date, izabranoVreme))
            {
                MessageBox.Show("Ovaj termin je već prošao. Izaberite neki od narednih slobodnih termina.", "Termin je prošao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                izabranoVreme = "";
                OsveziTermine();
                AzurirajRezime();
                return;
            }

            string radnik = SalonPodaci.PronadjiRadnikaZaUslugu(izabranaUsluga.Naziv);
            if (SalonPodaci.JeRadnikNaOdsustvu(radnik, izborDatuma.Value.Date, out var odsustvo))
            {
                MessageBox.Show($"{radnik} ne radi izabranog datuma ({odsustvo?.PrikazPerioda}). Izaberite drugi dan.", "Radnik nije dostupan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var forma = new Form
            {
                Text = "Podaci za rezervaciju",
                ClientSize = new Size(560, 496),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = SalonTheme.Krem,
                Font = Font
            };

            var traka = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = SalonTheme.Vino };
            traka.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = SalonTheme.Zlatna });
            traka.Controls.Add(new Label
            {
                Text = "MBELMA  ·  ZAHTEV ZA REZERVACIJU",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Georgia", 8.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(26, 13)
            });
            traka.Controls.Add(new Label
            {
                Text = "Potvrda zahteva za termin",
                ForeColor = Color.White,
                Font = new Font("Georgia", 14.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 30)
            });

            // Uputstvo u 4 koraka direktno unutar dijaloga za rezervaciju
            var lblKoraciNaslov = new Label
            {
                Text = "Kako funkcioniše zakazivanje:",
                Location = new Point(26, 82),
                AutoSize = true,
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 9.6F, FontStyle.Bold)
            };

            var tabelaKoraka = new TableLayoutPanel
            {
                Location = new Point(26, 106),
                Size = new Size(508, 124),
                ColumnCount = 2,
                RowCount = 2,
                BackColor = SalonTheme.Krem
            };
            tabelaKoraka.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabelaKoraka.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabelaKoraka.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tabelaKoraka.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            (string Role, string Naslov, string Opis, Color Akcent)[] koraci =
            {
                ("KLIJENT", "1. Zakazuje termin", "Bira uslugu, datum, vreme i ostavlja kontakt.", SalonTheme.Zlatna),
                ("KLIJENT", "2. Čeka potvrdu", "Dobija šifru i status „Na čekanju“.", SalonTheme.Amber),
                ("ADMIN", "3. Pregleda zahtev", "Prihvata ili odbija zakazivanje.", SalonTheme.Vino),
                ("KLIJENT", "4. Dobija obaveštenje", "Saznaje status pod „STATUS TERMINA“.", SalonTheme.Zelena)
            };

            for (int i = 0; i < koraci.Length; i++)
            {
                var k = koraci[i];
                var karticaKorak = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(i % 2 == 0 ? 0 : 5, i < 2 ? 0 : 5, i % 2 == 0 ? 5 : 0, i < 2 ? 5 : 0)
                };
                karticaKorak.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 3, BackColor = k.Akcent });
                karticaKorak.Controls.Add(new Label
                {
                    Text = $"{k.Role}  ·  {k.Naslov}",
                    ForeColor = SalonTheme.Vino,
                    Font = new Font("Georgia", 8.6F, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(10, 9)
                });
                karticaKorak.Controls.Add(new Label
                {
                    Text = k.Opis,
                    ForeColor = SalonTheme.SivaTekst,
                    Font = new Font("Segoe UI", 8F),
                    AutoSize = true,
                    Location = new Point(10, 29)
                });
                tabelaKoraka.Controls.Add(karticaKorak, i % 2, i / 2);
            }

            var imeLabel = new Label { Text = "Ime i prezime:", Location = new Point(26, 244), AutoSize = true, ForeColor = SalonTheme.Vino, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var ime = new TextBox { Location = new Point(26, 268), Width = 508, BorderStyle = BorderStyle.FixedSingle };
            var telLabel = new Label { Text = "Broj telefona:", Location = new Point(26, 306), AutoSize = true, ForeColor = SalonTheme.Vino, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            var telefon = new TextBox { Location = new Point(26, 330), Width = 508, BorderStyle = BorderStyle.FixedSingle };

            var detaljiPanel = new Panel { Location = new Point(26, 370), Size = new Size(508, 58), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            detaljiPanel.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 4, BackColor = SalonTheme.Zlatna });
            detaljiPanel.Controls.Add(new Label
            {
                Text = $"{izabranaUsluga.Naziv} — {izabranaOpcija.Naziv}  ·  {izabranaOpcija.PrikazCena}\nRadnik: {radnik}  ·  {izborDatuma.Value:dd.MM.yyyy} u {izabranoVreme}",
                Location = new Point(14, 10),
                AutoSize = true,
                ForeColor = SalonTheme.Vino,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold)
            });

            var btnOtkazi = SalonTheme.StilizujSekundarnoDugme("Otkaži", 118, 40);
            btnOtkazi.Location = new Point(226, 442);
            btnOtkazi.DialogResult = DialogResult.Cancel;

            var potvrdi = SalonTheme.StilizujPrimarnoDugme("POŠALJI ZAHTEV", 180, 40);
            potvrdi.Location = new Point(354, 442);
            potvrdi.DialogResult = DialogResult.OK;

            forma.Controls.AddRange(new Control[]
            {
                traka, lblKoraciNaslov, tabelaKoraka,
                imeLabel, ime, telLabel, telefon, detaljiPanel, btnOtkazi, potvrdi
            });
            forma.AcceptButton = potvrdi;
            forma.CancelButton = btnOtkazi;

            if (forma.ShowDialog(this) != DialogResult.OK) return;
            if (string.IsNullOrWhiteSpace(ime.Text) || string.IsNullOrWhiteSpace(telefon.Text))
            {
                MessageBox.Show("Unesite ime i broj telefona.", "Nedostaju podaci", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sve = SalonPodaci.UcitajRezervacije();
            if (sve.Any(r =>
                r.Datum.Date == izborDatuma.Value.Date &&
                r.Vreme == izabranoVreme &&
                string.Equals(r.Radnik, radnik, StringComparison.OrdinalIgnoreCase) &&
                r.Status != "Odbijeno"))
            {
                MessageBox.Show("Ovaj termin kod izabranog radnika je upravo zauzet. Izaberite drugi.", "Termin zauzet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                OsveziTermine();
                return;
            }

            var nova = new Rezervacija
            {
                Id = Guid.NewGuid().ToString("N"),
                Ime = ime.Text.Trim(),
                Telefon = telefon.Text.Trim(),
                Usluga = izabranaUsluga.Naziv,
                Opcija = izabranaOpcija.Naziv,
                Cena = izabranaOpcija.Cena,
                Radnik = radnik,
                Datum = izborDatuma.Value.Date,
                Vreme = izabranoVreme,
                Status = "Na čekanju"
            };
            sve.Add(nova);
            SalonPodaci.SacuvajRezervacije(sve);
            _poslednjiKod = nova.KodRezervacije;
            _poslednjiTelefon = nova.Telefon;

            MessageBox.Show(
                $"Vaš zahtev za termin je poslat!\n\n" +
                $"Šifra rezervacije: {nova.KodRezervacije}  (sačuvajte ovu šifru!)\n" +
                $"Usluga: {izabranaUsluga.Naziv} — {izabranaOpcija.Naziv}\n" +
                $"Radnik: {radnik}\n" +
                $"Datum: {izborDatuma.Value:dd.MM.yyyy} u {izabranoVreme}\n" +
                $"Cena: {izabranaOpcija.PrikazCena}\n" +
                $"Status: Na čekanju\n\n" +
                $"Kada admin pregleda zahtev, potvrdu ili obaveštenje možete proveriti klikom na „STATUS TERMINA“ koristeći šifru {nova.KodRezervacije} i svoj broj telefona.",
                "Zahtev primljen — sačuvajte šifru",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            izabranoVreme = "";
            OsveziTermine();
            AzurirajRezime();
        }

        private void PrikaziAdministraciju()
        {
            if (!SalonTheme.PrikaziPrijavu(this, "Prijava administratora", "admin", "1707005", "Unesite administratorski nalog za pristup panelu."))
                return;

            using var panel = new FrmAdministracija();
            panel.ShowDialog(this);
            OznaciUslugu();
            OsveziTermine();
            AzurirajRezime();
        }

        private void PrikaziZaposlene()
        {
            SalonPodaci.OsigurajPocetnePodatke();
            var zaposleni = SalonPodaci.UcitajZaposlene();
            var ulogovani = SalonTheme.PrikaziPrijavuZaposlenog(this, zaposleni);
            if (ulogovani == null)
                return;

            using var panel = new FrmZaposleni(ulogovani);
            panel.ShowDialog(this);
            OsveziTermine();
        }

        // Zadržane su prazne metode koje postojeće WinForms dizajner veze očekuju.
        private void FrmPrijava_Load(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { PrikaziAdministraciju(); }
        private void label2_Click(object sender, EventArgs e) { }
        private void lblKorisnickoIme_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void txtLozinka_TextChanged(object sender, EventArgs e) { }
        private void chkPrikaziLozinku_CheckedChanged(object sender, EventArgs e) { }
    }
}
