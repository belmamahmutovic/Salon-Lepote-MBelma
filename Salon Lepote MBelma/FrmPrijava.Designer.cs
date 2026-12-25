namespace Salon_Lepote_MBelma
{
    partial class FrmPrijava
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtKorisnickoIme = new Label();
            lblKorisnickoIme = new TextBox();
            label3 = new Label();
            txtLozinka = new TextBox();
            butbtnPrijaviSeton1 = new Button();
            chkPrikaziLozinku = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 36);
            label1.Name = "label1";
            label1.Size = new Size(119, 20);
            label1.TabIndex = 0;
            label1.Text = "Prijava na sistem";
            // 
            // txtKorisnickoIme
            // 
            txtKorisnickoIme.AutoSize = true;
            txtKorisnickoIme.Location = new Point(59, 108);
            txtKorisnickoIme.Name = "txtKorisnickoIme";
            txtKorisnickoIme.Size = new Size(106, 20);
            txtKorisnickoIme.TabIndex = 1;
            txtKorisnickoIme.Text = "Korisničko ime";
            txtKorisnickoIme.Click += label2_Click;
            // 
            // lblKorisnickoIme
            // 
            lblKorisnickoIme.Location = new Point(191, 105);
            lblKorisnickoIme.Name = "lblKorisnickoIme";
            lblKorisnickoIme.Size = new Size(261, 27);
            lblKorisnickoIme.TabIndex = 2;
            lblKorisnickoIme.TextChanged += lblKorisnickoIme_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(106, 165);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 3;
            label3.Text = "Lozinka";
            // 
            // txtLozinka
            // 
            txtLozinka.Location = new Point(191, 158);
            txtLozinka.Name = "txtLozinka";
            txtLozinka.Size = new Size(261, 27);
            txtLozinka.TabIndex = 4;
            txtLozinka.UseSystemPasswordChar = true;
            txtLozinka.TextChanged += txtLozinka_TextChanged;
            // 
            // butbtnPrijaviSeton1
            // 
            butbtnPrijaviSeton1.Location = new Point(460, 354);
            butbtnPrijaviSeton1.Name = "butbtnPrijaviSeton1";
            butbtnPrijaviSeton1.Size = new Size(147, 45);
            butbtnPrijaviSeton1.TabIndex = 5;
            butbtnPrijaviSeton1.Text = "Prijavi me";
            butbtnPrijaviSeton1.UseVisualStyleBackColor = true;
            butbtnPrijaviSeton1.Click += button1_Click;
            // 
            // chkPrikaziLozinku
            // 
            chkPrikaziLozinku.AutoSize = true;
            chkPrikaziLozinku.Location = new Point(484, 161);
            chkPrikaziLozinku.Name = "chkPrikaziLozinku";
            chkPrikaziLozinku.Size = new Size(125, 24);
            chkPrikaziLozinku.TabIndex = 6;
            chkPrikaziLozinku.Text = "Prikaži lozinku";
            chkPrikaziLozinku.UseVisualStyleBackColor = true;
            chkPrikaziLozinku.CheckedChanged += chkPrikaziLozinku_CheckedChanged;
            // 
            // FrmPrijava
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightPink;
            ClientSize = new Size(800, 450);
            Controls.Add(chkPrikaziLozinku);
            Controls.Add(butbtnPrijaviSeton1);
            Controls.Add(txtLozinka);
            Controls.Add(label3);
            Controls.Add(lblKorisnickoIme);
            Controls.Add(txtKorisnickoIme);
            Controls.Add(label1);
            Name = "FrmPrijava";
            Text = "Prijava - Salon lepote";
            Load += FrmPrijava_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label txtKorisnickoIme;
        private TextBox lblKorisnickoIme;
        private Label label3;
        private TextBox txtLozinka;
        private Button butbtnPrijaviSeton1;
        private CheckBox chkPrikaziLozinku;
    }
}