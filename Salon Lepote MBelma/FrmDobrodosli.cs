using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Salon_Lepote_MBelma
{
    public class FrmDobrodosli : Form
    {
        private readonly Panel scrollPanel = new();
        private readonly FlowLayoutPanel stack = new();

        private sealed class KarticaPanel : Panel
        {
            public KarticaPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        public FrmDobrodosli()
        {
            DoubleBuffered = true;
            Text = "Dobrodošli  |  Salon lepote MBelma";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1060, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            NapraviEkran();
        }

        private void OtvoriRezervaciju()
        {
            using var rezervacija = new FrmPrijava();
            Hide();
            var rezultat = rezervacija.ShowDialog(this);
            if (rezultat == DialogResult.Retry)
            {
                Show();
                Activate();
                return;
            }
            Close();
        }

        private static string NapraviInicijale(string ime)
        {
            var delovi = (ime ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (delovi.Length == 0) return "MB";
            if (delovi.Length == 1) return delovi[0].Substring(0, Math.Min(2, delovi[0].Length)).ToUpperInvariant();
            return $"{char.ToUpperInvariant(delovi[0][0])}{char.ToUpperInvariant(delovi[1][0])}";
        }

        private static (string Opis, string Motiv) DohvatiOpisIMotiv(Zaposleni r, int indeks)
        {
            string tekst = $"{r.Ime} {r.Usluga} {r.Pozicija}".ToLowerInvariant();

            if (tekst.Contains("sara") || tekst.Contains("šiš") || tekst.Contains("sis"))
            {
                return (
                    "Majstor preciznog šišanja i oblikovanja kose prema crtima lica. Izuzetno je posvećena svakom detalju — uvek strpljivo sasluša vaše želje, daje iskren savet i stvara frizuru koja se lako održava i izgleda besprekorno svakog dana.",
                    "makaze"
                );
            }
            if (tekst.Contains("mina") || tekst.Contains("pedikir"))
            {
                return (
                    "Specijalista za estetsku negu stopala i opuštajući pedikir. Poznata je po svojoj nežnosti, urednosti i visokim higijenskim standardima. Svaki tretman pretvara u pravi trenutak odmora posle kog izlazite sa savršeno negovanim osećajem lakoće.",
                    "lotos"
                );
            }
            if (tekst.Contains("amina") || tekst.Contains("farb") || tekst.Contains("kolor"))
            {
                return (
                    "Talentovana koloristkinja sa izuzetnim osećajem za nijanse, prelaze i očuvanje zdravlja kose. Posvećena je svakom koraku — od odabira idealnog tona do dubinske nege — kako bi vaša boja bila postojana, prirodna i puna zdravog sjaja.",
                    "cetkica"
                );
            }
            if (tekst.Contains("lejla") || tekst.Contains("fenir"))
            {
                return (
                    "Umetnica volumena, svilenkasto ravne kose i nežnih talasa. Brza, pažljiva i uvek nasmejana, unosi posebnu energiju u salon. Njen cilj je da svaka klijentkinja ode samouverena, sa frizurom koja traje i privlači poglede.",
                    "talasi"
                );
            }
            if (tekst.Contains("ema") || tekst.Contains("manikir"))
            {
                return (
                    "Pedantna i kreativna manikir tehničarka koja voli urednost i suptilnu eleganciju. Strpljivo oblikuje svaki nokat i brine o zdravlju zanoktica, bilo da birate klasičan gel lak, neutralni ton ili nežan detalj koji upotpunjuje vaš stil.",
                    "dijamant"
                );
            }

            string[] fallbackMotivi = { "makaze", "lotos", "cetkica", "talasi", "dijamant" };
            return (
                "Izuzetno posvećena i pažljiva članica našeg tima. Svakom tretmanu pristupa profesionalno, strpljivo i sa puno topline, kako bi se svaka klijentkinja osećala sigurno, negovano i potpuno zadovoljno rezultatom.",
                fallbackMotivi[indeks % fallbackMotivi.Length]
            );
        }

        private static void NacrtajSuptilniUkras(Graphics g, Rectangle bounds, string motiv, int redniBroj)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Vrlo diskretna dekorativna svetlost u desnom uglu (neprimetna, ali daje luksuzan efekat)
            int cx = bounds.Width - 135;
            int cy = bounds.Height / 2;

            using (var glowBrush = new SolidBrush(Color.FromArgb(14, 235, 213, 181)))
            {
                g.FillEllipse(glowBrush, cx - 105, cy - 105, 210, 210);
            }
            using (var ringPen = new Pen(Color.FromArgb(26, 235, 213, 181), 1.2f))
            {
                g.DrawEllipse(ringPen, cx - 78, cy - 78, 156, 156);
            }
            using (var innerRingPen = new Pen(Color.FromArgb(18, 255, 255, 255), 1f))
            {
                g.DrawEllipse(innerRingPen, cx - 58, cy - 58, 116, 116);
            }

            // Diskretna linija ornamenta (zlatno-krem, niska providnost da bude ukrasna i neprimetna)
            using var pen = new Pen(Color.FromArgb(46, 235, 213, 181), 1.8f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using var thinPen = new Pen(Color.FromArgb(28, 255, 255, 255), 1.1f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            switch (motiv)
            {
                case "makaze":
                    // Minimalističke makaze + nežna zvezdica
                    g.DrawEllipse(pen, cx - 34, cy + 8, 22, 22);
                    g.DrawEllipse(pen, cx + 10, cy + 8, 22, 22);
                    g.DrawLine(pen, cx - 16, cy + 12, cx + 22, cy - 34);
                    g.DrawLine(pen, cx + 14, cy + 12, cx - 22, cy - 34);
                    g.DrawEllipse(thinPen, cx - 3, cy - 12, 6, 6);
                    NacrtajZvezdicu(g, pen, cx + 44, cy - 32, 9);
                    NacrtajZvezdicu(g, thinPen, cx - 44, cy - 18, 6);
                    break;

                case "lotos":
                    // Minimalistički lotos cvet (simbol mira i pedikira)
                    g.DrawBezier(pen, cx, cy - 34, cx - 22, cy - 10, cx - 18, cy + 18, cx, cy + 28);
                    g.DrawBezier(pen, cx, cy - 34, cx + 22, cy - 10, cx + 18, cy + 18, cx, cy + 28);
                    g.DrawBezier(pen, cx - 2, cy + 28, cx - 36, cy + 22, cx - 44, cy - 4, cx - 28, cy - 16);
                    g.DrawBezier(pen, cx - 28, cy - 16, cx - 18, cy - 4, cx - 12, cy + 12, cx - 2, cy + 28);
                    g.DrawBezier(pen, cx + 2, cy + 28, cx + 36, cy + 22, cx + 44, cy - 4, cx + 28, cy - 16);
                    g.DrawBezier(pen, cx + 28, cy - 16, cx + 18, cy - 4, cx + 12, cy + 12, cx + 2, cy + 28);
                    g.DrawArc(thinPen, cx - 38, cy + 28, 76, 12, 0, 180);
                    NacrtajZvezdicu(g, thinPen, cx, cy - 48, 7);
                    break;

                case "cetkica":
                    // Minimalistička četkica / pramen boje + talasi
                    g.DrawLine(pen, cx - 26, cy + 28, cx + 16, cy - 16);
                    g.DrawLine(pen, cx - 18, cy + 34, cx + 22, cy - 10);
                    g.DrawBezier(pen, cx + 16, cy - 16, cx + 26, cy - 36, cx + 44, cy - 32, cx + 38, cy - 16);
                    g.DrawBezier(pen, cx + 38, cy - 16, cx + 32, cy - 6, cx + 22, cy - 10, cx + 16, cy - 16);
                    g.DrawBezier(thinPen, cx - 48, cy - 22, cx - 22, cy - 44, cx + 2, cy - 10, cx + 24, cy - 42);
                    NacrtajZvezdicu(g, pen, cx - 38, cy - 6, 8);
                    break;

                case "talasi":
                    // Elegantni talasi kose + zvezdice
                    g.DrawBezier(pen, cx - 48, cy - 22, cx - 20, cy - 46, cx + 10, cy + 2, cx + 44, cy - 26);
                    g.DrawBezier(pen, cx - 50, cy + 0, cx - 18, cy - 24, cx + 12, cy + 24, cx + 46, cy - 4);
                    g.DrawBezier(thinPen, cx - 46, cy + 22, cx - 16, cy - 2, cx + 14, cy + 46, cx + 44, cy + 18);
                    NacrtajZvezdicu(g, pen, cx + 34, cy - 38, 8);
                    NacrtajZvezdicu(g, thinPen, cx - 34, cy + 36, 6);
                    break;

                default:
                    // Minimalistički dijamant / sjaj negovanih noktiju
                    Point[] diamond =
                    {
                        new(cx, cy - 34),
                        new(cx + 30, cy - 4),
                        new(cx, cy + 34),
                        new(cx - 30, cy - 4)
                    };
                    g.DrawPolygon(pen, diamond);
                    g.DrawLine(thinPen, cx - 30, cy - 4, cx + 30, cy - 4);
                    g.DrawLine(thinPen, cx - 14, cy - 18, cx + 14, cy - 18);
                    g.DrawLine(thinPen, cx - 14, cy - 18, cx, cy + 34);
                    g.DrawLine(thinPen, cx + 14, cy - 18, cx, cy + 34);
                    NacrtajZvezdicu(g, pen, cx + 42, cy - 26, 9);
                    NacrtajZvezdicu(g, thinPen, cx - 40, cy + 16, 7);
                    break;
            }

            // Diskretni veliki vodeni broj u donjem desnom ćošku (vrlo providan ukras)
            using var wmFont = new Font("Georgia", 52F, FontStyle.Italic);
            using var wmBrush = new SolidBrush(Color.FromArgb(14, 235, 213, 181));
            string wmText = redniBroj.ToString("00");
            var sz = g.MeasureString(wmText, wmFont);
            g.DrawString(wmText, wmFont, wmBrush, bounds.Width - sz.Width - 18, bounds.Height - sz.Height + 10);

            // Suptilne dekorativne tačkice u pozadini teksta
            using var dotBrush = new SolidBrush(Color.FromArgb(20, 235, 213, 181));
            g.FillEllipse(dotBrush, bounds.Width - 220, 22, 4, 4);
            g.FillEllipse(dotBrush, bounds.Width - 196, 36, 3, 3);
            g.FillEllipse(dotBrush, bounds.Width - 234, bounds.Height - 28, 3, 3);
        }

        private static void NacrtajZvezdicu(Graphics g, Pen pen, int x, int y, int r)
        {
            g.DrawLine(pen, x - r, y, x + r, y);
            g.DrawLine(pen, x, y - r, x, y + r);
            int d = (int)(r * 0.45f);
            g.DrawLine(pen, x - d, y - d, x + d, y + d);
            g.DrawLine(pen, x - d, y + d, x + d, y - d);
        }

        private void NapraviEkran()
        {
            // Gornja fiksna traka (bez dugmeta za rezervaciju — otvara se samo dole desno)
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = SalonTheme.Vino,
                Padding = new Padding(36, 0, 36, 0)
            };
            header.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = SalonTheme.Zlatna });

            var emblem = SalonTheme.NapraviAvatar("MB", SalonTheme.VinoTamno, 44, zlatniOkvir: true);
            emblem.Location = new Point(36, 15);

            var lblBrend = new Label
            {
                Text = "MBELMA  ·  SALON LEPOTE",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Georgia", 11F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(92, 26)
            };

            header.Controls.Add(lblBrend);
            header.Controls.Add(emblem);

            // Glavni skrolabilni sadržaj
            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.AutoScroll = true;
            scrollPanel.BackColor = Color.White;

            stack.FlowDirection = FlowDirection.TopDown;
            stack.WrapContents = false;
            stack.AutoSize = true;
            stack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stack.BackColor = Color.White;
            stack.Margin = Padding.Empty;
            stack.Padding = Padding.Empty;

            // --- SEKCIJA 1: Editorial Hero / Motivacija ---
            var hero = new Panel
            {
                Height = 250,
                BackColor = SalonTheme.Krem,
                Margin = Padding.Empty
            };
            var lblItalic = new Label
            {
                Text = "dobrodošli u",
                ForeColor = SalonTheme.Zlatna,
                Font = new Font("Georgia", 18F, FontStyle.Italic),
                Dock = DockStyle.Top,
                Height = 46,
                TextAlign = ContentAlignment.BottomCenter
            };
            var lblHero = new Label
            {
                Text = "SALON LEPOTE MBELMA",
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 28F, FontStyle.Regular),
                Dock = DockStyle.Top,
                Height = 58,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblMotiv = new Label
            {
                Text = "„Tvoja lepota zaslužuje trenutak pažnje. Negovanje nije luksuz — to je tvoje vreme za mir, samopouzdanje i sjaj.“",
                ForeColor = SalonTheme.SivaTekst,
                Font = new Font("Georgia", 11.8F, FontStyle.Italic),
                Dock = DockStyle.Top,
                Height = 62,
                TextAlign = ContentAlignment.TopCenter,
                Padding = new Padding(120, 12, 120, 0)
            };
            var lblScrollHint = new Label
            {
                Text = "✦   SKROLUJ DOLE ZA O NAMA, NAŠ TIM I ZAKAZIVANJE   ↓",
                ForeColor = SalonTheme.VinoSvetlo,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleCenter
            };
            hero.Controls.Add(lblScrollHint);
            hero.Controls.Add(lblMotiv);
            hero.Controls.Add(lblHero);
            hero.Controls.Add(lblItalic);
            hero.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 26, BackColor = SalonTheme.Krem });

            // --- SEKCIJA 2: 4 informativne kartice usluga ---
            var sekcijaUsluge = new Panel
            {
                Height = 292,
                BackColor = Color.White,
                Padding = new Padding(56, 32, 56, 20),
                Margin = Padding.Empty
            };
            var mrezaUsluga = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.White
            };
            for (int i = 0; i < 4; i++)
                mrezaUsluga.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            (string Broj, string Naziv, string Opis, string Cena, Color Boja)[] usluge =
            {
                ("01", "Šišanje i oblikovanje", "Pranje kose, šišanje po obliku lica i feniranje", "Od 1.800 RSD", SalonTheme.Vino),
                ("02", "Feniranje", "Savršen volumen, ravno ili nežni talasi", "Od 1.200 RSD", SalonTheme.VinoSvetlo),
                ("03", "Farbanje kose", "Farba, izrastak ili pramenovi uz negu", "Od 4.500 RSD", SalonTheme.VinoTamno),
                ("04", "Manikir & Pedikir", "Uredni nokti, gel lak i estetska nega", "Od 1.800 RSD", Color.FromArgb(128, 36, 54))
            };

            for (int i = 0; i < usluge.Length; i++)
            {
                var u = usluge[i];
                var wrap = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(i == 0 ? 0 : 10, 0, i == 3 ? 0 : 10, 0),
                    BackColor = Color.White
                };
                var kartica = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                var gornjiBlok = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 140,
                    BackColor = u.Boja
                };
                gornjiBlok.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = SalonTheme.Zlatna });
                gornjiBlok.Controls.Add(new Label
                {
                    Text = u.Opis,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8.8F),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.TopCenter,
                    Padding = new Padding(14, 10, 14, 0)
                });
                gornjiBlok.Controls.Add(new Label
                {
                    Text = u.Broj,
                    ForeColor = SalonTheme.ZlatnaSvetla,
                    Font = new Font("Georgia", 28F, FontStyle.Italic),
                    Dock = DockStyle.Top,
                    Height = 62,
                    TextAlign = ContentAlignment.BottomCenter
                });

                var donjiTekst = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    Padding = new Padding(10, 12, 10, 8)
                };
                donjiTekst.Controls.Add(new Label
                {
                    Text = u.Cena,
                    ForeColor = SalonTheme.SivaTekst,
                    Font = new Font("Segoe UI", 9.2F),
                    Dock = DockStyle.Top,
                    Height = 24,
                    TextAlign = ContentAlignment.MiddleCenter
                });
                donjiTekst.Controls.Add(new Label
                {
                    Text = u.Naziv,
                    ForeColor = SalonTheme.Vino,
                    Font = new Font("Georgia", 11F, FontStyle.Bold),
                    Dock = DockStyle.Top,
                    Height = 26,
                    TextAlign = ContentAlignment.MiddleCenter
                });

                kartica.Controls.Add(donjiTekst);
                kartica.Controls.Add(gornjiBlok);
                wrap.Controls.Add(kartica);
                mrezaUsluga.Controls.Add(wrap, i, 0);
            }
            sekcijaUsluge.Controls.Add(mrezaUsluga);

            // --- SEKCIJA 3: Talasasta bordo sekcija (O nama + 5 velikih kartica radnica jedna ispod druge) ---
            List<Zaposleni> radnici;
            try
            {
                SalonPodaci.OsigurajPocetnePodatke();
                radnici = SalonPodaci.UcitajZaposlene();
            }
            catch
            {
                radnici = new List<Zaposleni>();
            }

            if (radnici.Count == 0)
            {
                radnici = new List<Zaposleni>
                {
                    new() { Ime = "Sara Petrović", Usluga = "Šišanje", Pozicija = "Frizerka — šišanje" },
                    new() { Ime = "Mina Jovanović", Usluga = "Pedikir", Pozicija = "Estetičarka — pedikir" },
                    new() { Ime = "Amina Hadžić", Usluga = "Farbanje kose", Pozicija = "Koloristkinja — farbanje" },
                    new() { Ime = "Lejla Kovačević", Usluga = "Feniranje", Pozicija = "Frizerka — feniranje" },
                    new() { Ime = "Ema Nikolić", Usluga = "Manikir", Pozicija = "Manikir tehničar" }
                };
            }

            const int karticaVisina = 162;
            const int karticaRazmak = 16;
            int visinaTima = radnici.Count * (karticaVisina + karticaRazmak) + 38;

            var talas = new KarticaPanel
            {
                Height = 326 + visinaTima + 36,
                BackColor = Color.White,
                Margin = Padding.Empty
            };
            talas.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int w = talas.Width;
                int h = talas.Height;
                using var path = new GraphicsPath();
                path.StartFigure();
                path.AddBezier(0, 42, w * 0.22f, 4, w * 0.36f, 68, w * 0.54f, 36);
                path.AddBezier(w * 0.54f, 36, w * 0.72f, 8, w * 0.86f, 60, w, 34);
                path.AddLine(w, 34, w, h);
                path.AddLine(w, h, 0, h);
                path.CloseFigure();
                using var brush = new SolidBrush(SalonTheme.Vino);
                e.Graphics.FillPath(brush, path);
            };

            var lblStar = new Label
            {
                Text = "✦",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Georgia", 16F),
                Dock = DockStyle.Top,
                Height = 70,
                TextAlign = ContentAlignment.BottomCenter,
                BackColor = Color.Transparent
            };
            var lblSekcijaItalic = new Label
            {
                Text = "o nama",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Georgia", 18F, FontStyle.Italic),
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.BottomCenter,
                BackColor = Color.Transparent
            };
            var lblSekcijaNaslov = new Label
            {
                Text = "SALON LEPOTE MBELMA",
                ForeColor = Color.White,
                Font = new Font("Georgia", 22F, FontStyle.Regular),
                Dock = DockStyle.Top,
                Height = 42,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            var lblONamaTekst = new Label
            {
                Text = "Salon lepote MBelma nastao je iz želje da svaka žena ima svoje mirno, elegantno mesto gde se oseća viđeno, paženo i potpuno opušteno. Verujemo da prava lepota počinje negom i samopouzdanjem, zato svakom tretmanu pristupamo individualno, strpljivo i sa puno ljubavi prema detaljima.\n\nKoristimo proverene, kvalitetne proizvode i savremene tehnike za negu kose i noktiju, bilo da dolaziš na brzo osveženje, svakodnevno feniranje, promenu boje ili potpunu transformaciju. Naš cilj je da iz salona uvek izađeš nasmejana, sigurna u sebe i sa osećajem da si zaista odvojila vreme samo za sebe.",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.2F),
                Dock = DockStyle.Top,
                Height = 136,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(96, 6, 96, 0),
                BackColor = Color.Transparent
            };

            var lblTimNaslov = new Label
            {
                Text = $"KO RADI U NAŠEM SALONU  ·  {radnici.Count} POSVEĆENIH RADNICA",
                ForeColor = SalonTheme.ZlatnaSvetla,
                Font = new Font("Georgia", 11.5F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 46,
                TextAlign = ContentAlignment.BottomCenter,
                BackColor = Color.Transparent
            };

            var timKontejner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            var timKolona = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = false,
                BackColor = Color.Transparent,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };

            var karticeTim = new List<Panel>();

            for (int i = 0; i < radnici.Count; i++)
            {
                var r = radnici[i];
                int redniBroj = i + 1;
                var (opis, motiv) = DohvatiOpisIMotiv(r, i);

                var karticaRad = new KarticaPanel
                {
                    Size = new Size(920, karticaVisina),
                    BackColor = Color.Transparent,
                    Margin = new Padding(0, 0, 0, karticaRazmak)
                };

                karticaRad.Paint += (_, e) =>
                {
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    // Samo suptilna pozadinska ukrasna slika — bez spoljnog okvira i bez linija
                    NacrtajSuptilniUkras(g, karticaRad.ClientRectangle, motiv, redniBroj);
                };

                // Elegantan nepravilni oblik (asimetrični zaobljeni oblik / pločica) — SAMO ime radnice unutra
                var imePlocica = new KarticaPanel
                {
                    Location = new Point(28, 12),
                    Size = new Size(340, 48),
                    BackColor = Color.Transparent
                };
                imePlocica.Paint += (_, e) =>
                {
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    int w = imePlocica.Width - 2;
                    int h = imePlocica.Height - 2;
                    int rVeliki = 22;
                    int rMali = 6;

                    using var oblik = new GraphicsPath();
                    oblik.StartFigure();
                    // Gornji levi — veliko zaobljenje
                    oblik.AddArc(1, 1, rVeliki * 2, rVeliki * 2, 180, 90);
                    // Gornji desni — blago zaobljenje
                    oblik.AddArc(w - rMali * 2 + 1, 1, rMali * 2, rMali * 2, 270, 90);
                    // Donji desni — veliko zaobljenje
                    oblik.AddArc(w - rVeliki * 2 + 1, h - rVeliki * 2 + 1, rVeliki * 2, rVeliki * 2, 0, 90);
                    // Donji levi — blago zaobljenje
                    oblik.AddArc(1, h - rMali * 2 + 1, rMali * 2, rMali * 2, 90, 90);
                    oblik.CloseFigure();

                    using var fillBrush = new SolidBrush(Color.FromArgb(225, SalonTheme.VinoTamno.R, SalonTheme.VinoTamno.G, SalonTheme.VinoTamno.B));
                    g.FillPath(fillBrush, oblik);

                    using var outlinePen = new Pen(SalonTheme.Zlatna, 1.4f);
                    g.DrawPath(outlinePen, oblik);
                };

                var lblIme = new Label
                {
                    Text = r.Ime,
                    ForeColor = Color.White,
                    Font = new Font("Georgia", 15.5F, FontStyle.Bold),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent
                };
                imePlocica.Controls.Add(lblIme);

                // Bez ikakvih linija i okvira — odmah ispod ide čime se bavi i opis
                var lblPozicija = new Label
                {
                    Text = $"{r.Pozicija}   ·   {r.Usluga}",
                    ForeColor = SalonTheme.ZlatnaSvetla,
                    Font = new Font("Georgia", 10.5F, FontStyle.Italic),
                    Location = new Point(36, 68),
                    Size = new Size(640, 24),
                    TextAlign = ContentAlignment.MiddleLeft,
                    BackColor = Color.Transparent
                };

                var lblOpis = new Label
                {
                    Text = opis,
                    ForeColor = Color.FromArgb(242, 234, 224),
                    Font = new Font("Segoe UI", 9.9F),
                    Location = new Point(36, 94),
                    Size = new Size(640, 62),
                    TextAlign = ContentAlignment.TopLeft,
                    BackColor = Color.Transparent
                };

                karticaRad.Resize += (_, _) =>
                {
                    int maxTekstSirina = Math.Max(340, karticaRad.Width - 36 - 230);
                    lblPozicija.Width = maxTekstSirina;
                    lblOpis.Width = maxTekstSirina;
                };

                karticaRad.Controls.Add(lblOpis);
                karticaRad.Controls.Add(lblPozicija);
                karticaRad.Controls.Add(imePlocica);

                karticeTim.Add(karticaRad);
                timKolona.Controls.Add(karticaRad);
            }

            void PrilagodiTimKolonu()
            {
                int dostupno = timKontejner.ClientSize.Width;
                int sirinaKartice = Math.Min(980, Math.Max(680, dostupno - 120));
                int visinaKolone = radnici.Count * (karticaVisina + karticaRazmak);
                foreach (var k in karticeTim)
                    k.Width = sirinaKartice;
                timKolona.Size = new Size(sirinaKartice, visinaKolone);
                timKolona.Location = new Point(Math.Max(20, (dostupno - sirinaKartice) / 2), 18);
            }

            timKontejner.Controls.Add(timKolona);
            timKontejner.SizeChanged += (_, _) => PrilagodiTimKolonu();

            talas.Controls.Add(timKontejner);
            talas.Controls.Add(lblTimNaslov);
            talas.Controls.Add(lblONamaTekst);
            talas.Controls.Add(lblSekcijaNaslov);
            talas.Controls.Add(lblSekcijaItalic);
            talas.Controls.Add(lblStar);

            // --- SEKCIJA 4: Kontakt + jedino dugme "ZAKAŽI REZERVACIJU" skroz dole u desnom uglu ---
            var kontakt = new Panel
            {
                Height = 148,
                BackColor = SalonTheme.Krem,
                Margin = Padding.Empty,
                Padding = new Padding(44, 24, 44, 24)
            };
            kontakt.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = SalonTheme.Zlatna });

            var levoKontakt = new Panel
            {
                Dock = DockStyle.Left,
                Width = 560,
                BackColor = SalonTheme.Krem,
                Padding = new Padding(0, 14, 0, 0)
            };
            levoKontakt.Controls.Add(new Label
            {
                Text = "E-mail: belmamahmutovic162@gmail.com   ·   Radno vreme: svakog dana 09:00 – 19:00",
                ForeColor = SalonTheme.SivaTekst,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Top,
                Height = 28
            });
            levoKontakt.Controls.Add(new Label
            {
                Text = "KONTAKT & INFORMACIJE",
                ForeColor = SalonTheme.Vino,
                Font = new Font("Georgia", 11.5F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 26
            });

            var btnKopiraj = SalonTheme.StilizujSekundarnoDugme("Kopiraj e-mail", 150, 34);
            btnKopiraj.Location = new Point(0, 74);
            btnKopiraj.Click += (_, _) =>
            {
                Clipboard.SetText("belmamahmutovic162@gmail.com");
                MessageBox.Show("E-mail adresa je kopirana:\nbelmamahmutovic162@gmail.com", "Kopirano", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            levoKontakt.Controls.Add(btnKopiraj);

            var desnoDugmeWrap = new Panel
            {
                Dock = DockStyle.Right,
                Width = 300,
                BackColor = SalonTheme.Krem
            };
            var btnZakaziDole = SalonTheme.StilizujPrimarnoDugme("ZAKAŽI REZERVACIJU   →", 268, 48);
            btnZakaziDole.Font = new Font("Georgia", 11.5F, FontStyle.Bold);
            btnZakaziDole.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnZakaziDole.Location = new Point(desnoDugmeWrap.Width - btnZakaziDole.Width, desnoDugmeWrap.Height - btnZakaziDole.Height - 6);
            btnZakaziDole.Click += (_, _) => OtvoriRezervaciju();
            desnoDugmeWrap.Resize += (_, _) =>
                btnZakaziDole.Location = new Point(desnoDugmeWrap.Width - btnZakaziDole.Width, desnoDugmeWrap.Height - btnZakaziDole.Height - 6);
            desnoDugmeWrap.Controls.Add(btnZakaziDole);

            kontakt.Controls.Add(desnoDugmeWrap);
            kontakt.Controls.Add(levoKontakt);

            stack.Controls.Add(hero);
            stack.Controls.Add(sekcijaUsluge);
            stack.Controls.Add(talas);
            stack.Controls.Add(kontakt);

            void PrilagodiSirinu()
            {
                int w = Math.Max(980, scrollPanel.ClientSize.Width - (scrollPanel.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0));
                foreach (Control c in stack.Controls)
                    c.Width = w;
                PrilagodiTimKolonu();
                talas.Invalidate();
            }

            scrollPanel.Controls.Add(stack);
            scrollPanel.SizeChanged += (_, _) => PrilagodiSirinu();
            Shown += (_, _) => PrilagodiSirinu();

            Controls.Add(scrollPanel);
            Controls.Add(header);
            SalonTheme.DodajStrelicuNavigacije(this, jeNapred: true, OtvoriRezervaciju);
        }
    }
}
