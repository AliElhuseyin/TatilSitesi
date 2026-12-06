namespace TatilSitesiYonetimi
{
    partial class DaireAidatForm
    {
        private System.ComponentModel.IContainer components = null;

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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabDaire = new System.Windows.Forms.TabPage();
            this.tabAidat = new System.Windows.Forms.TabPage();

            // Daire Kontrolleri
            this.txtDaireAra = new System.Windows.Forms.TextBox();
            this.btnDaireAra = new System.Windows.Forms.Button();
            this.btnDaireTumu = new System.Windows.Forms.Button();
            this.dgvDaireler = new System.Windows.Forms.DataGridView();
            this.lblBlok = new System.Windows.Forms.Label();
            this.txtBlok = new System.Windows.Forms.TextBox();
            this.lblNo = new System.Windows.Forms.Label();
            this.txtNo = new System.Windows.Forms.TextBox();
            this.lblKat = new System.Windows.Forms.Label();
            this.txtKat = new System.Windows.Forms.TextBox();
            this.btnDaireEkle = new System.Windows.Forms.Button();
            this.btnDaireGuncelle = new System.Windows.Forms.Button();
            this.btnDaireSil = new System.Windows.Forms.Button();

            // Aidat Kontrolleri
            this.txtAidatAra = new System.Windows.Forms.TextBox();
            this.btnAidatAra = new System.Windows.Forms.Button();
            this.btnAidatTumu = new System.Windows.Forms.Button();
            this.dgvAidatlar = new System.Windows.Forms.DataGridView();
            this.lblAidatDaire = new System.Windows.Forms.Label();
            this.cmbAidatDaire = new System.Windows.Forms.ComboBox();
            this.lblDonem = new System.Windows.Forms.Label();
            this.txtDonem = new System.Windows.Forms.TextBox();
            this.lblAidatTutar = new System.Windows.Forms.Label();
            this.txtAidatTutar = new System.Windows.Forms.TextBox();
            this.chkOdendi = new System.Windows.Forms.CheckBox();
            this.btnAidatEkle = new System.Windows.Forms.Button();
            this.btnAidatGuncelle = new System.Windows.Forms.Button();
            this.btnAidatSil = new System.Windows.Forms.Button();

            this.tabControl1.SuspendLayout();
            this.tabDaire.SuspendLayout();
            this.tabAidat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaireler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAidatlar)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabDaire);
            this.tabControl1.Controls.Add(this.tabAidat);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Size = new System.Drawing.Size(810, 470);

            // tabDaire
            this.tabDaire.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabDaire.Text = "Daire Yönetimi";
            this.tabDaire.Controls.Add(this.txtDaireAra);
            this.tabDaire.Controls.Add(this.btnDaireAra);
            this.tabDaire.Controls.Add(this.btnDaireTumu);
            this.tabDaire.Controls.Add(this.dgvDaireler);
            this.tabDaire.Controls.Add(this.lblBlok);
            this.tabDaire.Controls.Add(this.txtBlok);
            this.tabDaire.Controls.Add(this.lblNo);
            this.tabDaire.Controls.Add(this.txtNo);
            this.tabDaire.Controls.Add(this.lblKat);
            this.tabDaire.Controls.Add(this.txtKat);
            this.tabDaire.Controls.Add(this.btnDaireEkle);
            this.tabDaire.Controls.Add(this.btnDaireGuncelle);
            this.tabDaire.Controls.Add(this.btnDaireSil);

            this.txtDaireAra.Location = new System.Drawing.Point(18, 18);
            this.txtDaireAra.Size = new System.Drawing.Size(345, 22);
            this.btnDaireAra.BackColor = System.Drawing.Color.DimGray;
            this.btnDaireAra.ForeColor = System.Drawing.Color.White;
            this.btnDaireAra.Location = new System.Drawing.Point(370, 16);
            this.btnDaireAra.Size = new System.Drawing.Size(75, 26);
            this.btnDaireAra.Text = "Ara";
            this.btnDaireAra.UseVisualStyleBackColor = false;
            this.btnDaireAra.Click += new System.EventHandler(this.btnDaireAra_Click);

            this.btnDaireTumu.Location = new System.Drawing.Point(452, 16);
            this.btnDaireTumu.Size = new System.Drawing.Size(75, 26);
            this.btnDaireTumu.Text = "Tümü";
            this.btnDaireTumu.Click += new System.EventHandler(this.btnDaireTumu_Click);

            this.dgvDaireler.AllowUserToAddRows = false;
            this.dgvDaireler.AllowUserToDeleteRows = false;
            this.dgvDaireler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDaireler.BackgroundColor = System.Drawing.Color.White;
            this.dgvDaireler.Location = new System.Drawing.Point(18, 52);
            this.dgvDaireler.MultiSelect = false;
            this.dgvDaireler.ReadOnly = true;
            this.dgvDaireler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDaireler.Size = new System.Drawing.Size(509, 365);
            this.dgvDaireler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDaireler_CellClick);

            this.lblBlok.AutoSize = true;
            this.lblBlok.Location = new System.Drawing.Point(550, 52);
            this.lblBlok.Text = "Blok (Ör: A, B):";
            this.txtBlok.Location = new System.Drawing.Point(550, 72);
            this.txtBlok.Size = new System.Drawing.Size(220, 22);

            this.lblNo.AutoSize = true;
            this.lblNo.Location = new System.Drawing.Point(550, 108);
            this.lblNo.Text = "Daire No:";
            this.txtNo.Location = new System.Drawing.Point(550, 128);
            this.txtNo.Size = new System.Drawing.Size(220, 22);

            this.lblKat.AutoSize = true;
            this.lblKat.Location = new System.Drawing.Point(550, 164);
            this.lblKat.Text = "Kat:";
            this.txtKat.Location = new System.Drawing.Point(550, 184);
            this.txtKat.Size = new System.Drawing.Size(220, 22);

            this.btnDaireEkle.BackColor = System.Drawing.Color.SteelBlue;
            this.btnDaireEkle.ForeColor = System.Drawing.Color.White;
            this.btnDaireEkle.Location = new System.Drawing.Point(550, 290);
            this.btnDaireEkle.Size = new System.Drawing.Size(220, 38);
            this.btnDaireEkle.Text = "Daire Ekle";
            this.btnDaireEkle.UseVisualStyleBackColor = false;
            this.btnDaireEkle.Click += new System.EventHandler(this.btnDaireEkle_Click);

            this.btnDaireGuncelle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnDaireGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnDaireGuncelle.Location = new System.Drawing.Point(550, 340);
            this.btnDaireGuncelle.Size = new System.Drawing.Size(105, 38);
            this.btnDaireGuncelle.Text = "Güncelle";
            this.btnDaireGuncelle.UseVisualStyleBackColor = false;
            this.btnDaireGuncelle.Click += new System.EventHandler(this.btnDaireGuncelle_Click);

            this.btnDaireSil.BackColor = System.Drawing.Color.IndianRed;
            this.btnDaireSil.ForeColor = System.Drawing.Color.White;
            this.btnDaireSil.Location = new System.Drawing.Point(665, 340);
            this.btnDaireSil.Size = new System.Drawing.Size(105, 38);
            this.btnDaireSil.Text = "Sil";
            this.btnDaireSil.UseVisualStyleBackColor = false;
            this.btnDaireSil.Click += new System.EventHandler(this.btnDaireSil_Click);

            // tabAidat
            this.tabAidat.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabAidat.Text = "Aidat Yönetimi";
            this.tabAidat.Controls.Add(this.txtAidatAra);
            this.tabAidat.Controls.Add(this.btnAidatAra);
            this.tabAidat.Controls.Add(this.btnAidatTumu);
            this.tabAidat.Controls.Add(this.dgvAidatlar);
            this.tabAidat.Controls.Add(this.lblAidatDaire);
            this.tabAidat.Controls.Add(this.cmbAidatDaire);
            this.tabAidat.Controls.Add(this.lblDonem);
            this.tabAidat.Controls.Add(this.txtDonem);
            this.tabAidat.Controls.Add(this.lblAidatTutar);
            this.tabAidat.Controls.Add(this.txtAidatTutar);
            this.tabAidat.Controls.Add(this.chkOdendi);
            this.tabAidat.Controls.Add(this.btnAidatEkle);
            this.tabAidat.Controls.Add(this.btnAidatGuncelle);
            this.tabAidat.Controls.Add(this.btnAidatSil);

            this.txtAidatAra.Location = new System.Drawing.Point(18, 18);
            this.txtAidatAra.Size = new System.Drawing.Size(345, 22);
            this.btnAidatAra.BackColor = System.Drawing.Color.DimGray;
            this.btnAidatAra.ForeColor = System.Drawing.Color.White;
            this.btnAidatAra.Location = new System.Drawing.Point(370, 16);
            this.btnAidatAra.Size = new System.Drawing.Size(75, 26);
            this.btnAidatAra.Text = "Ara";
            this.btnAidatAra.UseVisualStyleBackColor = false;
            this.btnAidatAra.Click += new System.EventHandler(this.btnAidatAra_Click);

            this.btnAidatTumu.Location = new System.Drawing.Point(452, 16);
            this.btnAidatTumu.Size = new System.Drawing.Size(75, 26);
            this.btnAidatTumu.Text = "Tümü";
            this.btnAidatTumu.Click += new System.EventHandler(this.btnAidatTumu_Click);

            this.dgvAidatlar.AllowUserToAddRows = false;
            this.dgvAidatlar.AllowUserToDeleteRows = false;
            this.dgvAidatlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAidatlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvAidatlar.Location = new System.Drawing.Point(18, 52);
            this.dgvAidatlar.MultiSelect = false;
            this.dgvAidatlar.ReadOnly = true;
            this.dgvAidatlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAidatlar.Size = new System.Drawing.Size(509, 365);
            this.dgvAidatlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAidatlar_CellClick);

            this.lblAidatDaire.AutoSize = true;
            this.lblAidatDaire.Location = new System.Drawing.Point(550, 52);
            this.lblAidatDaire.Text = "Daire:";
            this.cmbAidatDaire.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAidatDaire.Location = new System.Drawing.Point(550, 72);
            this.cmbAidatDaire.Size = new System.Drawing.Size(220, 24);

            this.lblDonem.AutoSize = true;
            this.lblDonem.Location = new System.Drawing.Point(550, 108);
            this.lblDonem.Text = "Dönem (Ör: 2026-11):";
            this.txtDonem.Location = new System.Drawing.Point(550, 128);
            this.txtDonem.Size = new System.Drawing.Size(220, 22);

            this.lblAidatTutar.AutoSize = true;
            this.lblAidatTutar.Location = new System.Drawing.Point(550, 164);
            this.lblAidatTutar.Text = "Tutar (TL):";
            this.txtAidatTutar.Location = new System.Drawing.Point(550, 184);
            this.txtAidatTutar.Size = new System.Drawing.Size(220, 22);

            this.chkOdendi.AutoSize = true;
            this.chkOdendi.Location = new System.Drawing.Point(550, 222);
            this.chkOdendi.Text = "Ödendi";

            this.btnAidatEkle.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAidatEkle.ForeColor = System.Drawing.Color.White;
            this.btnAidatEkle.Location = new System.Drawing.Point(550, 290);
            this.btnAidatEkle.Size = new System.Drawing.Size(220, 38);
            this.btnAidatEkle.Text = "Aidat Ekle";
            this.btnAidatEkle.UseVisualStyleBackColor = false;
            this.btnAidatEkle.Click += new System.EventHandler(this.btnAidatEkle_Click);

            this.btnAidatGuncelle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAidatGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnAidatGuncelle.Location = new System.Drawing.Point(550, 340);
            this.btnAidatGuncelle.Size = new System.Drawing.Size(105, 38);
            this.btnAidatGuncelle.Text = "Güncelle";
            this.btnAidatGuncelle.UseVisualStyleBackColor = false;
            this.btnAidatGuncelle.Click += new System.EventHandler(this.btnAidatGuncelle_Click);

            this.btnAidatSil.BackColor = System.Drawing.Color.IndianRed;
            this.btnAidatSil.ForeColor = System.Drawing.Color.White;
            this.btnAidatSil.Location = new System.Drawing.Point(665, 340);
            this.btnAidatSil.Size = new System.Drawing.Size(105, 38);
            this.btnAidatSil.Text = "Sil";
            this.btnAidatSil.UseVisualStyleBackColor = false;
            this.btnAidatSil.Click += new System.EventHandler(this.btnAidatSil_Click);

            // DaireAidatForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(810, 470);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DaireAidatForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daire & Aidat Yönetimi (PostgreSQL)";
            this.Load += new System.EventHandler(this.DaireAidatForm_Load);

            this.tabControl1.ResumeLayout(false);
            this.tabDaire.ResumeLayout(false);
            this.tabDaire.PerformLayout();
            this.tabAidat.ResumeLayout(false);
            this.tabAidat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaireler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAidatlar)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabDaire;
        private System.Windows.Forms.TabPage tabAidat;

        private System.Windows.Forms.TextBox txtDaireAra;
        private System.Windows.Forms.Button btnDaireAra;
        private System.Windows.Forms.Button btnDaireTumu;
        private System.Windows.Forms.DataGridView dgvDaireler;
        private System.Windows.Forms.Label lblBlok;
        private System.Windows.Forms.TextBox txtBlok;
        private System.Windows.Forms.Label lblNo;
        private System.Windows.Forms.TextBox txtNo;
        private System.Windows.Forms.Label lblKat;
        private System.Windows.Forms.TextBox txtKat;
        private System.Windows.Forms.Button btnDaireEkle;
        private System.Windows.Forms.Button btnDaireGuncelle;
        private System.Windows.Forms.Button btnDaireSil;

        private System.Windows.Forms.TextBox txtAidatAra;
        private System.Windows.Forms.Button btnAidatAra;
        private System.Windows.Forms.Button btnAidatTumu;
        private System.Windows.Forms.DataGridView dgvAidatlar;
        private System.Windows.Forms.Label lblAidatDaire;
        private System.Windows.Forms.ComboBox cmbAidatDaire;
        private System.Windows.Forms.Label lblDonem;
        private System.Windows.Forms.TextBox txtDonem;
        private System.Windows.Forms.Label lblAidatTutar;
        private System.Windows.Forms.TextBox txtAidatTutar;
        private System.Windows.Forms.CheckBox chkOdendi;
        private System.Windows.Forms.Button btnAidatEkle;
        private System.Windows.Forms.Button btnAidatGuncelle;
        private System.Windows.Forms.Button btnAidatSil;
    }
}
