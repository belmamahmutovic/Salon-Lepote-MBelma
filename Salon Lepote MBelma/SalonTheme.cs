using System;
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
    }
}
