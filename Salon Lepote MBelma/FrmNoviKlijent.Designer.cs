using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Salon_Lepote_MBelma
{
    partial class FrmNoviKlijent
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 330);
            Name = "FrmNoviKlijent";
            Text = "Dodaj klijenta";
            ResumeLayout(false);
        }
    }
}

