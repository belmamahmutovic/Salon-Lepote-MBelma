using System;
using System.Drawing;
using System.Windows.Forms;

namespace Salon_Lepote_MBelma
{
    public partial class FrmNoviKlijent : Form
    {
        private readonly TextBox txtIme = new TextBox();
        private readonly TextBox txtPrezimeUnos = new TextBox();
        private readonly TextBox txtTelefon = new TextBox();
        private readonly TextBox txtEmail = new TextBox();

        public FrmNoviKlijent()
        {
            Text = "Dodaj klijenta";
            Name = "FrmNoviKlijent";
            ClientSize = new Size(430, 330);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.LavenderBlush;
            Font = new Font("Segoe UI", 10);

            DodajOznaku("Ime:", 45);
            DodajPolje(txtIme, "txtIme", 40);

            DodajOznaku("Prezime:", 95);
            DodajPolje(txtPrezimeUnos, "txtPrezimeUnos", 90);

            DodajOznaku("Telefon:", 145);
            DodajPolje(txtTelefon, "txtTelefon", 140);

            DodajOznaku("Email:", 195);
            DodajPolje(txtEmail, "txtEmail", 190);

            Button btnSacuvaj = new Button
            {
                Name = "btnSacuvaj",
                Text = "Sačuvaj klijenta",
                Location = new Point(180, 245),
                Size = new Size(190, 38)
            };

            btnSacuvaj.Click += btnSacuvaj_Click;
            Controls.Add(btnSacuvaj);
        }

        private void DodajOznaku(string tekst, int y)
        {
            Label labela = new Label
            {
                Text = tekst,
                Location = new Point(35, y + 4),
                Size = new Size(120, 25)
            };

            Controls.Add(labela);
        }

        private void DodajPolje(TextBox polje, string naziv, int y)
        {
            polje.Name = naziv;
            polje.Location = new Point(165, y);
            polje.Size = new Size(220, 28);
            Controls.Add(polje);
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIme.Text) ||
                string.IsNullOrWhiteSpace(txtPrezimeUnos.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show(
                    "Popuni sva polja.",
                    "Nedostaju podaci",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Tag = new string[]
            {
                txtIme.Text.Trim(),
                txtPrezimeUnos.Text.Trim(),
                txtTelefon.Text.Trim(),
                txtEmail.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}