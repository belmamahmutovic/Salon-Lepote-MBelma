using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Salon_Lepote_MBelma
{
    internal static class SalonTheme
    {
        public static readonly Color Vino = Color.FromArgb(83, 18, 34);
        public static readonly Color VinoTamno = Color.FromArgb(62, 12, 25);
        public static readonly Color VinoSvetlo = Color.FromArgb(115, 34, 54);
        public static readonly Color Krem = Color.FromArgb(248, 241, 232);
        public static readonly Color KremTamniji = Color.FromArgb(238, 227, 213);
        public static readonly Color Zlatna = Color.FromArgb(180, 143, 91);
        public static readonly Color ZlatnaSvetla = Color.FromArgb(235, 213, 181);
        public static readonly Color ZauzetoBg = Color.FromArgb(234, 219, 214);
        public static readonly Color ZauzetoIvica = Color.FromArgb(210, 190, 183);
        public static readonly Color ZauzetoTekst = Color.FromArgb(135, 112, 108);
        public static readonly Color Zelena = Color.FromArgb(38, 112, 71);
        public static readonly Color Crvena = Color.FromArgb(160, 44, 52);
        public static readonly Color Amber = Color.FromArgb(166, 108, 18);
        public static readonly Color SivaTekst = Color.FromArgb(105, 95, 92);

        public static Button StilizujPrimarnoDugme(string tekst, int sirina = 170, int visina = 38)
        {
            var btn = new Button
            {
                Text = tekst,
                Size = new Size(sirina, visina),
                BackColor = Vino,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Zlatna;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = VinoSvetlo;
            return btn;
        }

        public static Button StilizujSekundarnoDugme(string tekst, int sirina = 160, int visina = 38)
        {
            var btn = new Button
            {
                Text = tekst,
                Size = new Size(sirina, visina),
                BackColor = Color.White,
                ForeColor = Vino,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Zlatna;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = KremTamniji;
            return btn;
        }

        public static Button StilizujHeaderDugme(string tekst, int sirina = 158, int visina = 40)
        {
            var btn = new Button
            {
                Text = tekst,
                Size = new Size(sirina, visina),
                BackColor = Vino,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Zlatna;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = VinoSvetlo;
            return btn;
        }

        public static void StilizujTabelu(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(234, 224, 214);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Vino;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            grid.ColumnHeadersHeight = 38;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(42, 32, 30);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 212, 185);
            grid.DefaultCellStyle.SelectionForeColor = VinoTamno;
            grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 248, 243);
            grid.RowTemplate.Height = 34;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static Panel NapraviKpiKarticu(string naslov, Label vrednostLabela, int sirina = 190)
        {
            var kartica = new Panel
            {
                Size = new Size(sirina, 72),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(14, 10, 12, 8),
                BorderStyle = BorderStyle.FixedSingle
            };

            var linija = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = Zlatna
            };

            var lblNaslov = new Label
            {
                Text = naslov.ToUpperInvariant(),
                ForeColor = SivaTekst,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 10)
            };

            vrednostLabela.ForeColor = Vino;
            vrednostLabela.Font = new Font("Georgia", 15F, FontStyle.Bold);
            vrednostLabela.AutoSize = true;
            vrednostLabela.Location = new Point(15, 30);

            kartica.Controls.Add(lblNaslov);
            kartica.Controls.Add(vrednostLabela);
            kartica.Controls.Add(linija);
            return kartica;
        }

        public static Color BojaRadnika(string usluga)
        {
            string u = (usluga ?? "").ToLowerInvariant();
            if (u.Contains("šiš") || u.Contains("sis")) return Color.FromArgb(128, 42, 62);    // bordo
            if (u.Contains("pedik")) return Color.FromArgb(62, 108, 104);                       // žalfija/teal
            if (u.Contains("farb")) return Color.FromArgb(156, 104, 48);                        // bronza/zlato
            if (u.Contains("fen")) return Color.FromArgb(118, 74, 114);                         // šljiva/lavanda
            if (u.Contains("manik")) return Color.FromArgb(166, 78, 96);                        // ružičasto vino
            return Vino;
        }

        public static string Inicijali(string ime)
        {
            var delovi = (ime ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (delovi.Length == 0) return "MB";
            if (delovi.Length == 1) return delovi[0].Substring(0, Math.Min(2, delovi[0].Length)).ToUpperInvariant();
            return $"{char.ToUpperInvariant(delovi[0][0])}{char.ToUpperInvariant(delovi[^1][0])}";
        }

        public static Control NapraviAvatar(string tekst, Color bojaPozadine, int velicina = 48, bool zlatniOkvir = false)
        {
            var p = new Panel
            {
                Size = new Size(velicina, velicina),
                BackColor = Color.Transparent
            };
            p.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(1, 1, p.Width - 3, p.Height - 3);
                using var brush = new SolidBrush(bojaPozadine);
                e.Graphics.FillEllipse(brush, rect);
                if (zlatniOkvir)
                {
                    using var pen = new Pen(Zlatna, 2f);
                    e.Graphics.DrawEllipse(pen, rect);
                }
                using var font = new Font("Georgia", Math.Max(9.5f, velicina * 0.28f), FontStyle.Bold);
                using var textBrush = new SolidBrush(Color.White);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(tekst, font, textBrush, rect, sf);
            };
            return p;
        }

        public static Button StilizujZelenoDugme(string tekst, int sirina = 170, int visina = 38)
        {
            var btn = new Button
            {
                Text = tekst,
                Size = new Size(sirina, visina),
                BackColor = Zelena,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(26, 86, 53);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 132, 84);
            return btn;
        }

        public static Button StilizujCrvenoDugme(string tekst, int sirina = 155, int visina = 38)
        {
            var btn = new Button
            {
                Text = tekst,
                Size = new Size(sirina, visina),
                BackColor = Crvena,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(124, 30, 38);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(182, 56, 66);
            return btn;
        }

        public static GraphicsPath NapraviZaobljenPutanju(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void StilizujStatusCeliju(DataGridViewCell? celija, string status)
        {
            if (celija == null) return;
            celija.Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            celija.Style.ForeColor = status switch
            {
                "Potvrđeno" or "Odobreno" => Zelena,
                "Završeno" => Vino,
                "Odbijeno" => Crvena,
                _ => Amber
            };
        }

        public static bool PrikaziPrijavu(IWin32Window vlasnik, string naslov, string ocekivanoKorisnicko, string ocekivanaLozinka, string opis)
        {
            using var prijava = new Form
            {
                Text = naslov,
                ClientSize = new Size(400, 275),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Krem,
                Font = new Font("Segoe UI", 10F)
            };

            var traka = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Vino };
            traka.Controls.Add(new Label
            {
                Text = naslov,
                ForeColor = Color.White,
                Font = new Font("Georgia", 13.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(22, 16)
            });

            var lblOpis = new Label
            {
                Text = opis,
                ForeColor = SivaTekst,
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Location = new Point(24, 72)
            };

            var lblKor = new Label { Text = "Korisničko ime", Location = new Point(24, 102), AutoSize = true, ForeColor = Vino };
            var txtKor = new TextBox { Location = new Point(24, 125), Width = 350, Font = new Font("Segoe UI", 10F) };

            var lblLoz = new Label { Text = "Lozinka", Location = new Point(24, 158), AutoSize = true, ForeColor = Vino };
            var txtLoz = new TextBox { Location = new Point(24, 181), Width = 240, UseSystemPasswordChar = true, Font = new Font("Segoe UI", 10F) };

            var chk = new CheckBox
            {
                Text = "Prikaži",
                Location = new Point(276, 183),
                AutoSize = true,
                ForeColor = Vino
            };
            chk.CheckedChanged += (_, _) => txtLoz.UseSystemPasswordChar = !chk.Checked;

            var btnUlaz = StilizujPrimarnoDugme("PRIJAVI SE", 150, 38);
            btnUlaz.Location = new Point(224, 222);
            btnUlaz.DialogResult = DialogResult.OK;

            var btnOtkazi = StilizujSekundarnoDugme("Otkaži", 110, 38);
            btnOtkazi.Location = new Point(104, 222);
            btnOtkazi.DialogResult = DialogResult.Cancel;

            prijava.Controls.AddRange(new Control[] { traka, lblOpis, lblKor, txtKor, lblLoz, txtLoz, chk, btnOtkazi, btnUlaz });
            prijava.AcceptButton = btnUlaz;
            prijava.CancelButton = btnOtkazi;

            if (prijava.ShowDialog(vlasnik) != DialogResult.OK) return false;

            if (!string.Equals(txtKor.Text.Trim(), ocekivanoKorisnicko, StringComparison.OrdinalIgnoreCase) ||
                txtLoz.Text != ocekivanaLozinka)
            {
                MessageBox.Show("Korisničko ime ili lozinka nisu tačni.", "Prijava nije uspela",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        public static Zaposleni? PrikaziPrijavuZaposlenog(IWin32Window vlasnik, List<Zaposleni> zaposleni)
        {
            using var prijava = new Form
            {
                Text = "Prijava zaposlenih",
                ClientSize = new Size(460, 520),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Krem,
                Font = new Font("Segoe UI", 9.8F)
            };

            var traka = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Vino };
            var zlatnaLinija = new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = Zlatna };
            traka.Controls.Add(new Label
            {
                Text = "MBELMA  ·  PORTAL ZAPOSLENIH",
                ForeColor = ZlatnaSvetla,
                Font = new Font("Georgia", 8.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(26, 15)
            });
            traka.Controls.Add(new Label
            {
                Text = "Prijava zaposlenih",
                ForeColor = Color.White,
                Font = new Font("Georgia", 15.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 34)
            });
            traka.Controls.Add(zlatnaLinija);

            var lblIzbor = new Label
            {
                Text = "Izaberi svoj profil",
                ForeColor = Vino,
                Font = new Font("Georgia", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(26, 92)
            };
            var lblHint = new Label
            {
                Text = "Klikni na svoje ime i unesi lozinku",
                ForeColor = SivaTekst,
                Font = new Font("Segoe UI", 8.6F),
                AutoSize = true,
                Location = new Point(27, 114)
            };

            int visinaListe = Math.Min(232, Math.Max(46, zaposleni.Count * 42 + 4));
            var panelProfili = new FlowLayoutPanel
            {
                Location = new Point(26, 138),
                Size = new Size(408, visinaListe),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = zaposleni.Count > 5,
                BackColor = Krem
            };

            int yPosleListe = 138 + visinaListe + 10;
            var razdelnik = new Panel
            {
                Location = new Point(26, yPosleListe),
                Size = new Size(408, 1),
                BackColor = Zlatna
            };

            int yKor = yPosleListe + 14;
            var lblKor = new Label
            {
                Text = "Korisničko ime",
                Location = new Point(26, yKor),
                AutoSize = true,
                ForeColor = Vino,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold)
            };
            var txtKor = new TextBox
            {
                Location = new Point(26, yKor + 22),
                Width = 408,
                Font = new Font("Segoe UI", 10.2F),
                BorderStyle = BorderStyle.FixedSingle
            };

            int yLoz = yKor + 56;
            var lblLoz = new Label
            {
                Text = "Lozinka",
                Location = new Point(26, yLoz),
                AutoSize = true,
                ForeColor = Vino,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold)
            };
            var txtLoz = new TextBox
            {
                Location = new Point(26, yLoz + 22),
                Width = 312,
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 10.2F),
                BorderStyle = BorderStyle.FixedSingle
            };

            var chk = new CheckBox
            {
                Text = "Prikaži",
                Location = new Point(350, yLoz + 24),
                AutoSize = true,
                ForeColor = Vino,
                Cursor = Cursors.Hand
            };
            chk.CheckedChanged += (_, _) => txtLoz.UseSystemPasswordChar = !chk.Checked;

            int btnSirina = zaposleni.Count > 5 ? 386 : 404;
            Zaposleni? izabrani = null;
            var dugmadProfila = new List<Button>();

            foreach (var radnik in zaposleni)
            {
                var btnProfil = new Button
                {
                    Text = radnik.Ime,
                    ForeColor = Vino,
                    BackColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Georgia", 11F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(btnSirina, 36),
                    Margin = new Padding(0, 0, 0, 6),
                    Cursor = Cursors.Hand,
                    Tag = radnik
                };
                btnProfil.FlatAppearance.BorderColor = Zlatna;
                btnProfil.FlatAppearance.BorderSize = 1;
                btnProfil.FlatAppearance.MouseOverBackColor = KremTamniji;

                btnProfil.Click += (_, _) =>
                {
                    izabrani = radnik;
                    txtKor.Text = string.IsNullOrWhiteSpace(radnik.KorisnickoIme)
                        ? (radnik.Ime.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? radnik.Ime)
                        : radnik.KorisnickoIme;
                    foreach (var b in dugmadProfila)
                    {
                        bool selektovan = ReferenceEquals(b, btnProfil);
                        b.BackColor = selektovan ? KremTamniji : Color.White;
                        b.ForeColor = Vino;
                        b.FlatAppearance.BorderColor = selektovan ? Vino : Zlatna;
                        b.FlatAppearance.BorderSize = selektovan ? 2 : 1;
                    }
                    txtLoz.Clear();
                    txtLoz.Focus();
                };

                dugmadProfila.Add(btnProfil);
                panelProfili.Controls.Add(btnProfil);
            }

            int yDugmad = yLoz + 64;
            var btnUlaz = StilizujPrimarnoDugme("PRIJAVI SE", 156, 40);
            btnUlaz.Location = new Point(278, yDugmad);
            btnUlaz.DialogResult = DialogResult.OK;

            var btnOtkazi = StilizujSekundarnoDugme("Otkaži", 112, 40);
            btnOtkazi.Location = new Point(156, yDugmad);
            btnOtkazi.DialogResult = DialogResult.Cancel;

            prijava.ClientSize = new Size(460, yDugmad + 62);
            prijava.Controls.AddRange(new Control[]
            {
                traka, lblIzbor, lblHint, panelProfili, razdelnik,
                lblKor, txtKor, lblLoz, txtLoz, chk, btnOtkazi, btnUlaz
            });
            prijava.AcceptButton = btnUlaz;
            prijava.CancelButton = btnOtkazi;

            if (prijava.ShowDialog(vlasnik) != DialogResult.OK) return null;

            string unetoIme = txtKor.Text.Trim();
            string unetaLozinka = txtLoz.Text.Trim();

            var pronadjeni = izabrani;
            if (pronadjeni == null ||
                (!string.Equals(pronadjeni.KorisnickoIme, unetoIme, StringComparison.OrdinalIgnoreCase) &&
                 !string.Equals(pronadjeni.Ime, unetoIme, StringComparison.OrdinalIgnoreCase)))
            {
                pronadjeni = zaposleni.FirstOrDefault(z =>
                    string.Equals(z.KorisnickoIme, unetoIme, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(z.Ime, unetoIme, StringComparison.OrdinalIgnoreCase));
            }

            if (pronadjeni == null || unetaLozinka != pronadjeni.Lozinka.Trim())
            {
                MessageBox.Show("Korisničko ime ili lozinka nisu tačni.", "Prijava nije uspela",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return pronadjeni;
        }

        public static void PrikaziStatusKlijenta(IWin32Window vlasnik, string? pocetniKod = null, string? pocetniTelefon = null)
        {
            using var forma = new Form
            {
                Text = "MBelma  |  Status rezervacije",
                ClientSize = new Size(560, 470),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Krem,
                Font = new Font("Segoe UI", 9.6F)
            };

            var traka = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Vino };
            traka.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = Zlatna });
            traka.Controls.Add(new Label
            {
                Text = "MBELMA  ·  PROVERA TERMINA",
                ForeColor = ZlatnaSvetla,
                Font = new Font("Georgia", 8.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(26, 14)
            });
            traka.Controls.Add(new Label
            {
                Text = "Status moje rezervacije",
                ForeColor = Color.White,
                Font = new Font("Georgia", 15F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 33)
            });

            var lblOpis = new Label
            {
                Text = "Unesi šifru koju si dobila pri zakazivanju i svoj broj telefona. Samo ti možeš da vidiš status svog termina.",
                ForeColor = SivaTekst,
                Font = new Font("Segoe UI", 8.8F),
                Location = new Point(26, 88),
                Size = new Size(508, 36)
            };

            var lblKod = new Label
            {
                Text = "Šifra rezervacije",
                Location = new Point(26, 130),
                AutoSize = true,
                ForeColor = Vino,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold)
            };
            var txtKod = new TextBox
            {
                Location = new Point(26, 152),
                Width = 220,
                Font = new Font("Segoe UI", 10.2F),
                BorderStyle = BorderStyle.FixedSingle,
                CharacterCasing = CharacterCasing.Upper,
                PlaceholderText = "npr. MB-A1B2C3",
                Text = pocetniKod?.Trim().ToUpperInvariant() ?? ""
            };

            var lblTel = new Label
            {
                Text = "Broj telefona",
                Location = new Point(264, 130),
                AutoSize = true,
                ForeColor = Vino,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold)
            };
            var txtTel = new TextBox
            {
                Location = new Point(264, 152),
                Width = 270,
                Font = new Font("Segoe UI", 10.2F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "npr. 0641234567",
                Text = pocetniTelefon?.Trim() ?? ""
            };

            var btnProveri = StilizujPrimarnoDugme("PROVERI STATUS", 190, 38);
            btnProveri.Location = new Point(344, 192);

            var kartica = new Panel
            {
                Location = new Point(26, 246),
                Size = new Size(508, 196),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            var karticaLinija = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = Zlatna };
            var lblStatusNaslov = new Label
            {
                Text = "Unesi podatke iznad da proveriš svoj termin",
                ForeColor = Vino,
                Font = new Font("Georgia", 11.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 22)
            };
            var lblPoruka = new Label
            {
                Text = "Nakon što administrator pregleda zahtev, ovde ćeš odmah dobiti obaveštenje da li je termin potvrđen ili odbijen.",
                ForeColor = SivaTekst,
                Font = new Font("Segoe UI", 9.3F),
                Location = new Point(18, 52),
                Size = new Size(470, 44)
            };
            var razdelnik = new Panel
            {
                Location = new Point(18, 102),
                Size = new Size(470, 1),
                BackColor = KremTamniji
            };
            var lblDetalji = new Label
            {
                Text = "",
                ForeColor = Vino,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(18, 114),
                Size = new Size(470, 70)
            };
            kartica.Controls.AddRange(new Control[] { karticaLinija, lblStatusNaslov, lblPoruka, razdelnik, lblDetalji });

            void Proveri()
            {
                string kod = txtKod.Text.Trim().ToUpperInvariant();
                string tel = txtTel.Text.Trim();
                string samoCifre = new string(tel.Where(char.IsDigit).ToArray());

                if (string.IsNullOrWhiteSpace(kod) || string.IsNullOrWhiteSpace(tel))
                {
                    karticaLinija.BackColor = Amber;
                    lblStatusNaslov.Text = "Nedostaju podaci";
                    lblStatusNaslov.ForeColor = Amber;
                    lblPoruka.Text = "Unesi i šifru rezervacije (npr. MB-A1B2C3) i broj telefona sa kojim si zakazala termin.";
                    lblDetalji.Text = "";
                    return;
                }

                var nadjena = SalonPodaci.UcitajRezervacije().FirstOrDefault(r =>
                {
                    string rTel = r.Telefon.Trim();
                    string rCifre = new string(rTel.Where(char.IsDigit).ToArray());
                    bool kodOk = string.Equals(r.KodRezervacije, kod, StringComparison.OrdinalIgnoreCase);
                    bool telOk = string.Equals(rTel, tel, StringComparison.OrdinalIgnoreCase) ||
                                 (!string.IsNullOrEmpty(samoCifre) && rCifre == samoCifre);
                    return kodOk && telOk;
                });

                if (nadjena == null)
                {
                    karticaLinija.BackColor = Crvena;
                    lblStatusNaslov.Text = "Rezervacija nije pronađena";
                    lblStatusNaslov.ForeColor = Crvena;
                    lblPoruka.Text = "Proveri da li su šifra rezervacije i broj telefona tačno uneti. Iz razloga privatnosti prikazuje se samo tvoj termin.";
                    lblDetalji.Text = "";
                    return;
                }

                Color boja = nadjena.Status switch
                {
                    "Potvrđeno" or "Odobreno" => Zelena,
                    "Završeno" => Vino,
                    "Odbijeno" => Crvena,
                    _ => Amber
                };

                karticaLinija.BackColor = boja;
                lblStatusNaslov.ForeColor = boja;
                lblStatusNaslov.Text = nadjena.Status switch
                {
                    "Potvrđeno" => "✓  Termin je potvrđen",
                    "Odbijeno" => "✕  Termin je odbijen",
                    "Završeno" => "✓  Termin je završen",
                    _ => "●  Status: Na čekanju"
                };
                lblPoruka.Text = nadjena.Status switch
                {
                    "Potvrđeno" => "Administrator je odobrio tvoj zahtev. Vidimo se u salonu u izabranom terminu!",
                    "Odbijeno" => "Administrator nije mogao da prihvati ovaj termin. Slobodno izaberi drugi datum ili vreme.",
                    "Završeno" => "Hvala što si posetila Salon lepote MBelma!",
                    _ => "Tvoj zahtev je primljen i čeka da ga administrator pregleda i potvrdi."
                };
                lblDetalji.Text =
                    $"Šifra: {nadjena.KodRezervacije}\n" +
                    $"Usluga: {nadjena.PrikazUsluge}  ·  Radnik: {nadjena.Radnik}\n" +
                    $"Termin: {SalonPodaci.NazivDanaSrpski(nadjena.Datum)}, {nadjena.Datum:dd.MM.yyyy} u {nadjena.Vreme}  ·  Cena: {SalonPodaci.FormatirajCenu(nadjena.Cena)}";
            }

            btnProveri.Click += (_, _) => Proveri();
            forma.AcceptButton = btnProveri;
            if (!string.IsNullOrWhiteSpace(pocetniKod) && !string.IsNullOrWhiteSpace(pocetniTelefon))
                forma.Shown += (_, _) => Proveri();

            forma.Controls.AddRange(new Control[] { traka, lblOpis, lblKod, txtKod, lblTel, txtTel, btnProveri, kartica });
            forma.ShowDialog(vlasnik);
        }

        public static Rezervacija? PrikaziHitneTermine(IWin32Window vlasnik)
        {
            using var forma = new Form
            {
                Text = "MBelma  |  Hitni termini (dupla cena)",
                ClientSize = new Size(560, 560),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Krem,
                Font = new Font("Segoe UI", 9.6F)
            };

            var traka = new Panel { Dock = DockStyle.Top, Height = 74, BackColor = Vino };
            traka.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = Crvena });
            traka.Controls.Add(new Label
            {
                Text = "MBELMA  ·  HITNI TERMINI",
                ForeColor = ZlatnaSvetla,
                Font = new Font("Georgia", 8.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(26, 14)
            });
            traka.Controls.Add(new Label
            {
                Text = "Zakazivanje za sutra ili prekosutra",
                ForeColor = Color.White,
                Font = new Font("Georgia", 15F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 33)
            });

            var upozorenjePanel = new Panel
            {
                Location = new Point(26, 88),
                Size = new Size(508, 62),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            upozorenjePanel.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 5, BackColor = Crvena });
            upozorenjePanel.Controls.Add(new Label
            {
                Text = "HITNI TERMINI SE NAPLAĆUJU DUPLO (2× CENA)!",
                ForeColor = Crvena,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 10)
            });
            upozorenjePanel.Controls.Add(new Label
            {
                Text = "Važi za zakazivanje dan ili dva unapred.",
                ForeColor = Crvena,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(16, 33),
                AutoSize = true
            });

            var lblUsluga = new Label { Text = "Usluga", Location = new Point(26, 162), AutoSize = true, ForeColor = Vino, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold) };
            var cmbUsluga = new ComboBox { Location = new Point(26, 184), Width = 246, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var u in SalonPodaci.KatalogUsluga) cmbUsluga.Items.Add(u.Naziv);
            cmbUsluga.SelectedIndex = 0;

            var lblOpcija = new Label { Text = "Opcija", Location = new Point(288, 162), AutoSize = true, ForeColor = Vino, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold) };
            var cmbOpcija = new ComboBox { Location = new Point(288, 184), Width = 246, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblDatum = new Label { Text = "Datum (sutra / prekosutra)", Location = new Point(26, 224), AutoSize = true, ForeColor = Vino, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold) };
            var cmbDatum = new ComboBox { Location = new Point(26, 246), Width = 246, DropDownStyle = ComboBoxStyle.DropDownList };
            DateTime sutra = DateTime.Today.AddDays(1);
            DateTime prekosutra = DateTime.Today.AddDays(2);
            cmbDatum.Items.Add($"Sutra — {SalonPodaci.NazivDanaSrpski(sutra)}, {sutra:dd.MM.yyyy}");
            cmbDatum.Items.Add($"Prekosutra — {SalonPodaci.NazivDanaSrpski(prekosutra)}, {prekosutra:dd.MM.yyyy}");
            cmbDatum.SelectedIndex = 0;

            var lblVreme = new Label { Text = "Slobodno vreme", Location = new Point(288, 224), AutoSize = true, ForeColor = Vino, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold) };
            var cmbVreme = new ComboBox { Location = new Point(288, 246), Width = 246, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblCenaInfo = new Label
            {
                Location = new Point(26, 284),
                Size = new Size(508, 48),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 12, 0),
                ForeColor = Crvena,
                Font = new Font("Segoe UI", 9.3F, FontStyle.Bold)
            };

            var lblIme = new Label { Text = "Ime i prezime:", Location = new Point(26, 340), AutoSize = true, ForeColor = Vino, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold) };
            var txtIme = new TextBox { Location = new Point(26, 362), Width = 508, BorderStyle = BorderStyle.FixedSingle };

            var lblTel = new Label { Text = "Broj telefona:", Location = new Point(26, 400), AutoSize = true, ForeColor = Vino, Font = new Font("Segoe UI", 9.2F, FontStyle.Bold) };
            var txtTel = new TextBox { Location = new Point(26, 422), Width = 508, BorderStyle = BorderStyle.FixedSingle };

            DateTime IzabraniDatum() => cmbDatum.SelectedIndex == 0 ? sutra : prekosutra;
            UslugaDefinicija IzabranaUsluga() => SalonPodaci.KatalogUsluga[Math.Max(0, cmbUsluga.SelectedIndex)];
            OpcijaUsluge IzabranaOpcija()
            {
                var u = IzabranaUsluga();
                return u.Opcije[Math.Clamp(cmbOpcija.SelectedIndex, 0, u.Opcije.Count - 1)];
            }

            void OsveziOpcije()
            {
                var u = IzabranaUsluga();
                cmbOpcija.Items.Clear();
                foreach (var o in u.Opcije) cmbOpcija.Items.Add(o.Naziv);
                cmbOpcija.SelectedIndex = 0;
            }

            void OsveziCenuIVreme()
            {
                var u = IzabranaUsluga();
                var o = IzabranaOpcija();
                string radnik = SalonPodaci.PronadjiRadnikaZaUslugu(u.Naziv);
                DateTime datum = IzabraniDatum();
                decimal duplaCena = o.Cena * 2;
                lblCenaInfo.Text = $"Redovna cena: {SalonPodaci.FormatirajCenu(o.Cena)}   →   HITNA CENA (2×): {SalonPodaci.FormatirajCenu(duplaCena)}\nRadnik: {radnik}";

                cmbVreme.Items.Clear();
                if (SalonPodaci.JeRadnikNaOdsustvu(radnik, datum, out _))
                {
                    cmbVreme.Items.Add("Radnik ne radi tog dana");
                    cmbVreme.SelectedIndex = 0;
                    return;
                }

                var zauzeti = SalonPodaci.UcitajRezervacije()
                    .Where(r => r.Datum.Date == datum.Date && r.Status != "Odbijeno" &&
                                string.Equals(r.Radnik, radnik, StringComparison.OrdinalIgnoreCase))
                    .Select(r => (r.Vreme ?? "").Trim())
                    .ToHashSet();

                for (int sat = 9; sat <= 18; sat++)
                {
                    foreach (string v in new[] { $"{sat:00}:00", $"{sat:00}:30" })
                    {
                        if (!zauzeti.Contains(v))
                            cmbVreme.Items.Add(v);
                    }
                }
                if (cmbVreme.Items.Count > 0) cmbVreme.SelectedIndex = 0;
                else
                {
                    cmbVreme.Items.Add("Nema slobodnih termina");
                    cmbVreme.SelectedIndex = 0;
                }
            }

            cmbUsluga.SelectedIndexChanged += (_, _) => { OsveziOpcije(); OsveziCenuIVreme(); };
            cmbOpcija.SelectedIndexChanged += (_, _) => OsveziCenuIVreme();
            cmbDatum.SelectedIndexChanged += (_, _) => OsveziCenuIVreme();
            OsveziOpcije();
            OsveziCenuIVreme();

            var btnOtkazi = SalonTheme.StilizujSekundarnoDugme("Otkaži", 118, 42);
            btnOtkazi.Location = new Point(206, 480);
            btnOtkazi.DialogResult = DialogResult.Cancel;

            var btnPosalji = SalonTheme.StilizujCrvenoDugme("POŠALJI HITAN ZAHTEV", 200, 42);
            btnPosalji.Location = new Point(334, 480);
            btnPosalji.DialogResult = DialogResult.OK;

            forma.Controls.AddRange(new Control[]
            {
                traka, upozorenjePanel,
                lblUsluga, cmbUsluga, lblOpcija, cmbOpcija,
                lblDatum, cmbDatum, lblVreme, cmbVreme,
                lblCenaInfo, lblIme, txtIme, lblTel, txtTel,
                btnOtkazi, btnPosalji
            });
            forma.AcceptButton = btnPosalji;
            forma.CancelButton = btnOtkazi;

            if (forma.ShowDialog(vlasnik) != DialogResult.OK) return null;

            string vreme = cmbVreme.SelectedItem?.ToString() ?? "";
            if (!TimeSpan.TryParse(vreme, out _))
            {
                MessageBox.Show("Nema slobodnog termina za izabranog radnika i dan.", "Termin nedostupan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (string.IsNullOrWhiteSpace(txtIme.Text) || string.IsNullOrWhiteSpace(txtTel.Text))
            {
                MessageBox.Show("Unesite ime i broj telefona.", "Nedostaju podaci", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            var usluga = IzabranaUsluga();
            var opcija = IzabranaOpcija();
            string radnikFinal = SalonPodaci.PronadjiRadnikaZaUslugu(usluga.Naziv);
            DateTime datumFinal = IzabraniDatum();

            var sve = SalonPodaci.UcitajRezervacije();
            if (sve.Any(r => r.Datum.Date == datumFinal.Date && r.Vreme == vreme &&
                             string.Equals(r.Radnik, radnikFinal, StringComparison.OrdinalIgnoreCase) &&
                             r.Status != "Odbijeno"))
            {
                MessageBox.Show("Ovaj hitan termin je upravo zauzet.", "Termin zauzet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            var hitna = new Rezervacija
            {
                Id = Guid.NewGuid().ToString("N"),
                Ime = txtIme.Text.Trim(),
                Telefon = txtTel.Text.Trim(),
                Usluga = usluga.Naziv,
                Opcija = $"{opcija.Naziv} [HITNO]",
                Cena = opcija.Cena * 2,
                Radnik = radnikFinal,
                Datum = datumFinal.Date,
                Vreme = vreme,
                Status = "Na čekanju"
            };
            sve.Add(hitna);
            SalonPodaci.SacuvajRezervacije(sve);

            MessageBox.Show(
                $"Vaš HITAN zahtev je poslat!\n\n" +
                $"Šifra rezervacije: {hitna.KodRezervacije}  (sačuvajte ovu šifru!)\n" +
                $"Usluga: {usluga.Naziv} — {opcija.Naziv}\n" +
                $"Radnik: {hitna.Radnik}\n" +
                $"Datum: {hitna.Datum:dd.MM.yyyy} u {hitna.Vreme}\n" +
                $"DUPLA CENA (2×): {SalonPodaci.FormatirajCenu(hitna.Cena)}\n" +
                $"Status: Na čekanju\n\n" +
                $"Hitne termine potvrđuje isključivo administrator. Status možete proveriti pod „STATUS TERMINA“.",
                "Hitan zahtev primljen — 2× cena",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return hitna;
        }

        public static decimal? PrikaziDijalogPovisice(IWin32Window vlasnik, Zaposleni radnik)
        {
            using var forma = new Form
            {
                Text = "Daj povišicu",
                ClientSize = new Size(440, 320),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Krem,
                Font = new Font("Segoe UI", 10F)
            };

            var traka = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Vino };
            traka.Controls.Add(new Label
            {
                Text = "Povišica plate",
                ForeColor = Color.White,
                Font = new Font("Georgia", 13.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(22, 11)
            });
            traka.Controls.Add(new Label
            {
                Text = $"{radnik.Ime}  ·  {radnik.Pozicija}",
                ForeColor = ZlatnaSvetla,
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = true,
                Location = new Point(24, 37)
            });

            var lblTrenutna = new Label
            {
                Text = $"Trenutna plata:  {SalonPodaci.FormatirajCenu(radnik.Plata)}",
                Location = new Point(24, 80),
                AutoSize = true,
                ForeColor = Vino,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
            };

            var rbIznos = new RadioButton { Text = "Fiksni iznos (RSD)", Location = new Point(24, 116), AutoSize = true, Checked = true, ForeColor = Vino };
            var rbProcenat = new RadioButton { Text = "Procenat (%)", Location = new Point(205, 116), AutoSize = true, ForeColor = Vino };

            var lblUnos = new Label { Text = "Iznos povišice (RSD):", Location = new Point(24, 152), AutoSize = true, ForeColor = Vino };
            var numUnos = new NumericUpDown
            {
                Location = new Point(24, 177),
                Width = 388,
                Minimum = 500,
                Maximum = 500000,
                Increment = 1000,
                Value = 5000,
                ThousandsSeparator = true,
                Font = new Font("Segoe UI", 11F)
            };

            var lblNova = new Label
            {
                Location = new Point(24, 218),
                AutoSize = true,
                ForeColor = Zelena,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            void AzurirajPregled()
            {
                decimal povecanje = rbIznos.Checked
                    ? numUnos.Value
                    : Math.Round(radnik.Plata * numUnos.Value / 100m, 0);
                decimal nova = radnik.Plata + povecanje;
                lblNova.Text = $"Nova plata: {SalonPodaci.FormatirajCenu(nova)}  (+{SalonPodaci.FormatirajCenu(povecanje)})";
            }

            rbIznos.CheckedChanged += (_, _) =>
            {
                if (rbIznos.Checked)
                {
                    lblUnos.Text = "Iznos povišice (RSD):";
                    numUnos.DecimalPlaces = 0;
                    numUnos.Minimum = 500;
                    numUnos.Maximum = 500000;
                    numUnos.Increment = 1000;
                    numUnos.Value = 5000;
                }
                else
                {
                    lblUnos.Text = "Procenat povišice (%):";
                    numUnos.DecimalPlaces = 0;
                    numUnos.Minimum = 1;
                    numUnos.Maximum = 100;
                    numUnos.Increment = 1;
                    numUnos.Value = 10;
                }
                AzurirajPregled();
            };
            numUnos.ValueChanged += (_, _) => AzurirajPregled();
            AzurirajPregled();

            var btnSacuvaj = StilizujPrimarnoDugme("ODOBRI POVIŠICU", 175, 40);
            btnSacuvaj.Location = new Point(237, 260);
            btnSacuvaj.DialogResult = DialogResult.OK;

            var btnOtkazi = StilizujSekundarnoDugme("Otkaži", 110, 40);
            btnOtkazi.Location = new Point(115, 260);
            btnOtkazi.DialogResult = DialogResult.Cancel;

            forma.Controls.AddRange(new Control[] { traka, lblTrenutna, rbIznos, rbProcenat, lblUnos, numUnos, lblNova, btnOtkazi, btnSacuvaj });
            forma.AcceptButton = btnSacuvaj;
            forma.CancelButton = btnOtkazi;

            if (forma.ShowDialog(vlasnik) != DialogResult.OK) return null;

            return rbIznos.Checked
                ? numUnos.Value
                : Math.Round(radnik.Plata * numUnos.Value / 100m, 0);
        }

        private sealed class StrelicaNavigacije : Control
        {
            private readonly bool _jeNapred;
            private bool _hover;
            private readonly Action _onClick;
            private readonly ToolTip _tip = new();

            public StrelicaNavigacije(bool jeNapred, Action onClick)
            {
                _jeNapred = jeNapred;
                _onClick = onClick;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
                BackColor = Color.Transparent;
                Cursor = Cursors.Hand;
                Size = new Size(46, 68);
                _tip.SetToolTip(this, jeNapred ? "Napred" : "Nazad");
            }

            public void Pozicioniraj(Form forma)
            {
                int w = _hover ? 124 : 46;
                int h = 68;
                Size = new Size(w, h);
                int y = Math.Max(80, (forma.ClientSize.Height - h) / 2);
                int x = _jeNapred
                    ? Math.Max(0, forma.ClientSize.Width - w - 18)
                    : 18;
                Location = new Point(x, y);
                BringToFront();
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                _hover = true;
                if (FindForm() is Form f) Pozicioniraj(f);
                Invalidate();
                base.OnMouseEnter(e);
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                _hover = false;
                if (FindForm() is Form f) Pozicioniraj(f);
                Invalidate();
                base.OnMouseLeave(e);
            }

            protected override void OnClick(EventArgs e)
            {
                base.OnClick(e);
                _onClick?.Invoke();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                var rect = new Rectangle(1, 1, Width - 3, Height - 3);
                using var path = NapraviZaobljenPutanju(rect, 20);

                Color pozadina = _hover
                    ? Color.FromArgb(245, VinoTamno.R, VinoTamno.G, VinoTamno.B)
                    : Color.FromArgb(215, Vino.R, Vino.G, Vino.B);
                Color ivica = _hover ? ZlatnaSvetla : Zlatna;

                using (var bgBrush = new SolidBrush(pozadina))
                    g.FillPath(bgBrush, path);
                using (var borderPen = new Pen(ivica, _hover ? 1.8f : 1.3f))
                    g.DrawPath(borderPen, path);

                string strelica = _jeNapred ? "›" : "‹";
                string tekst = _jeNapred ? "Napred" : "Nazad";

                using var arrowFont = new Font("Georgia", 24F, FontStyle.Bold);
                using var labelFont = new Font("Segoe UI", 10F, FontStyle.Bold);

                if (!_hover)
                {
                    TextRenderer.DrawText(g, strelica, arrowFont, rect, ZlatnaSvetla,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                else if (_jeNapred)
                {
                    var textRect = new Rectangle(12, 0, Width - 42, Height);
                    var arrowRect = new Rectangle(Width - 34, -2, 26, Height);
                    TextRenderer.DrawText(g, tekst, labelFont, textRect, Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    TextRenderer.DrawText(g, strelica, arrowFont, arrowRect, ZlatnaSvetla,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                else
                {
                    var arrowRect = new Rectangle(8, -2, 26, Height);
                    var textRect = new Rectangle(32, 0, Width - 44, Height);
                    TextRenderer.DrawText(g, strelica, arrowFont, arrowRect, ZlatnaSvetla,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    TextRenderer.DrawText(g, tekst, labelFont, textRect, Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }

        public static Control DodajStrelicuNavigacije(Form forma, bool jeNapred, Action onClick)
        {
            var strelica = new StrelicaNavigacije(jeNapred, onClick);
            forma.Controls.Add(strelica);
            strelica.Pozicioniraj(forma);
            forma.Resize += (_, _) => strelica.Pozicioniraj(forma);
            forma.Shown += (_, _) => strelica.Pozicioniraj(forma);
            return strelica;
        }
    }
}
