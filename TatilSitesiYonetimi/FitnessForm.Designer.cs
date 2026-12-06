namespace TatilSitesiYonetimi
{
    partial class FitnessForm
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
            this.dgvFitnessKullanimlar = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.btnAramaTemizle = new System.Windows.Forms.Button();
            this.lblFitness = new System.Windows.Forms.Label();
            this.cmbFitness = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbOturan = new System.Windows.Forms.ComboBox();
            this.lblSure = new System.Windows.Forms.Label();
            this.txtSure = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.Durum = new System.Windows.Forms.TextBox();
            this.Kontrol = new System.Windows.Forms.Button();
            this.Ekle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.Sil = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFitnessKullanimlar)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 14);
            this.label1.Text = "Fitness Kullanım Listesi:";
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(20, 38);
            this.txtAra.Size = new System.Drawing.Size(375, 22);
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.DimGray;
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(403, 36);
            this.btnAra.Size = new System.Drawing.Size(75, 26);
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnAramaTemizle
            // 
            this.btnAramaTemizle.Location = new System.Drawing.Point(485, 36);
            this.btnAramaTemizle.Size = new System.Drawing.Size(75, 26);
            this.btnAramaTemizle.Text = "Tümü";
            this.btnAramaTemizle.Click += new System.EventHandler(this.btnAramaTemizle_Click);
            // 
            // dgvFitnessKullanimlar
            // 
            this.dgvFitnessKullanimlar.AllowUserToAddRows = false;
            this.dgvFitnessKullanimlar.AllowUserToDeleteRows = false;
            this.dgvFitnessKullanimlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFitnessKullanimlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvFitnessKullanimlar.Location = new System.Drawing.Point(20, 72);
            this.dgvFitnessKullanimlar.MultiSelect = false;
            this.dgvFitnessKullanimlar.ReadOnly = true;
            this.dgvFitnessKullanimlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFitnessKullanimlar.Size = new System.Drawing.Size(540, 375);
            this.dgvFitnessKullanimlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFitnessKullanimlar_CellClick);
            // 
            // lblFitness
            // 
            this.lblFitness.AutoSize = true;
            this.lblFitness.Location = new System.Drawing.Point(580, 38);
            this.lblFitness.Text = "Fitness Salonu:";
            // 
            // cmbFitness
            // 
            this.cmbFitness.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFitness.Location = new System.Drawing.Point(580, 58);
            this.cmbFitness.Size = new System.Drawing.Size(230, 24);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(580, 92);
            this.label2.Text = "Oturan:";
            // 
            // cmbOturan
            // 
            this.cmbOturan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOturan.Location = new System.Drawing.Point(580, 112);
            this.cmbOturan.Size = new System.Drawing.Size(230, 24);
            // 
            // Kontrol
            // 
            this.Kontrol.BackColor = System.Drawing.Color.Goldenrod;
            this.Kontrol.ForeColor = System.Drawing.Color.White;
            this.Kontrol.Location = new System.Drawing.Point(580, 144);
            this.Kontrol.Size = new System.Drawing.Size(230, 30);
            this.Kontrol.Text = "Borç Kontrolü (fn_hesap_aidat)";
            this.Kontrol.UseVisualStyleBackColor = false;
            this.Kontrol.Click += new System.EventHandler(this.btnKontrol_Click);
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Location = new System.Drawing.Point(580, 184);
            this.lblSure.Text = "Süre (Dakika):";
            // 
            // txtSure
            // 
            this.txtSure.Location = new System.Drawing.Point(580, 204);
            this.txtSure.Size = new System.Drawing.Size(230, 22);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(580, 236);
            this.label3.Text = "Tarih:";
            // 
            // dtpTarih
            // 
            this.dtpTarih.Location = new System.Drawing.Point(580, 256);
            this.dtpTarih.Size = new System.Drawing.Size(230, 22);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(580, 288);
            this.label4.Text = "Durum:";
            // 
            // Durum
            // 
            this.Durum.Location = new System.Drawing.Point(580, 308);
            this.Durum.Size = new System.Drawing.Size(230, 22);
            // 
            // Ekle
            // 
            this.Ekle.BackColor = System.Drawing.Color.SteelBlue;
            this.Ekle.ForeColor = System.Drawing.Color.White;
            this.Ekle.Location = new System.Drawing.Point(580, 355);
            this.Ekle.Size = new System.Drawing.Size(230, 38);
            this.Ekle.Text = "Ekle (fn_ekle_kullanim)";
            this.Ekle.UseVisualStyleBackColor = false;
            this.Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(580, 405);
            this.btnGuncelle.Size = new System.Drawing.Size(110, 38);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // Sil
            // 
            this.Sil.BackColor = System.Drawing.Color.IndianRed;
            this.Sil.ForeColor = System.Drawing.Color.White;
            this.Sil.Location = new System.Drawing.Point(700, 405);
            this.Sil.Size = new System.Drawing.Size(110, 38);
            this.Sil.Text = "Sil";
            this.Sil.UseVisualStyleBackColor = false;
            this.Sil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // FitnessForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(830, 468);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.Sil);
            this.Controls.Add(this.Ekle);
            this.Controls.Add(this.Kontrol);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Durum);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.txtSure);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbOturan);
            this.Controls.Add(this.lblFitness);
            this.Controls.Add(this.cmbFitness);
            this.Controls.Add(this.btnAramaTemizle);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvFitnessKullanimlar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FitnessForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Salonu Kullanım Yönetimi (PostgreSQL)";
            this.Load += new System.EventHandler(this.FitnessForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFitnessKullanimlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvFitnessKullanimlar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnAramaTemizle;
        private System.Windows.Forms.Label lblFitness;
        private System.Windows.Forms.ComboBox cmbFitness;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbOturan;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.TextBox txtSure;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Durum;
        private System.Windows.Forms.Button Kontrol;
        private System.Windows.Forms.Button Ekle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button Sil;
    }
}
