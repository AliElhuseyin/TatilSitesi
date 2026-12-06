namespace TatilSitesiYonetimi
{
    partial class MekanForm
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
            this.dgvMekanlar = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.btnAramaTemizle = new System.Windows.Forms.Button();
            this.cmbTip = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.MekanAd = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlHavuz = new System.Windows.Forms.Panel();
            this.txtKapasite = new System.Windows.Forms.TextBox();
            this.lblKapasite = new System.Windows.Forms.Label();
            this.txtDerinlik = new System.Windows.Forms.TextBox();
            this.lblDerinlik = new System.Windows.Forms.Label();
            this.pnlFitness = new System.Windows.Forms.Panel();
            this.txtAletSayisi = new System.Windows.Forms.TextBox();
            this.lblAletSayisi = new System.Windows.Forms.Label();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.Ekle = new System.Windows.Forms.Button();
            this.Sil = new System.Windows.Forms.Button();
            this.Guncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMekanlar)).BeginInit();
            this.pnlHavuz.SuspendLayout();
            this.pnlFitness.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 18);
            this.label1.Text = "Mekan Listesi:";
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(20, 38);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(340, 22);
            this.txtAra.TabIndex = 0;
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.DimGray;
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(368, 36);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(75, 26);
            this.btnAra.TabIndex = 1;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnAramaTemizle
            // 
            this.btnAramaTemizle.Location = new System.Drawing.Point(450, 36);
            this.btnAramaTemizle.Name = "btnAramaTemizle";
            this.btnAramaTemizle.Size = new System.Drawing.Size(75, 26);
            this.btnAramaTemizle.TabIndex = 2;
            this.btnAramaTemizle.Text = "Tümü";
            this.btnAramaTemizle.Click += new System.EventHandler(this.btnAramaTemizle_Click);
            // 
            // dgvMekanlar
            // 
            this.dgvMekanlar.AllowUserToAddRows = false;
            this.dgvMekanlar.AllowUserToDeleteRows = false;
            this.dgvMekanlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMekanlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvMekanlar.Location = new System.Drawing.Point(20, 72);
            this.dgvMekanlar.MultiSelect = false;
            this.dgvMekanlar.Name = "dgvMekanlar";
            this.dgvMekanlar.ReadOnly = true;
            this.dgvMekanlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMekanlar.Size = new System.Drawing.Size(505, 360);
            this.dgvMekanlar.TabIndex = 3;
            this.dgvMekanlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMekanlar_CellClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(550, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 16);
            this.label2.Text = "Mekan Tipi:";
            // 
            // cmbTip
            // 
            this.cmbTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTip.Items.AddRange(new object[] { "Havuz", "Fitness", "Restoran" });
            this.cmbTip.Location = new System.Drawing.Point(550, 60);
            this.cmbTip.Name = "cmbTip";
            this.cmbTip.Size = new System.Drawing.Size(220, 24);
            this.cmbTip.TabIndex = 4;
            this.cmbTip.SelectedIndexChanged += new System.EventHandler(this.cmbTip_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(550, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 16);
            this.label3.Text = "Mekan Adı:";
            // 
            // MekanAd
            // 
            this.MekanAd.Location = new System.Drawing.Point(550, 118);
            this.MekanAd.Name = "MekanAd";
            this.MekanAd.Size = new System.Drawing.Size(220, 22);
            this.MekanAd.TabIndex = 5;
            // 
            // pnlHavuz
            // 
            this.pnlHavuz.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHavuz.Controls.Add(this.lblKapasite);
            this.pnlHavuz.Controls.Add(this.txtKapasite);
            this.pnlHavuz.Controls.Add(this.lblDerinlik);
            this.pnlHavuz.Controls.Add(this.txtDerinlik);
            this.pnlHavuz.Location = new System.Drawing.Point(550, 155);
            this.pnlHavuz.Name = "pnlHavuz";
            this.pnlHavuz.Size = new System.Drawing.Size(220, 115);
            this.pnlHavuz.Visible = false;
            // 
            // lblKapasite
            // 
            this.lblKapasite.AutoSize = true;
            this.lblKapasite.Location = new System.Drawing.Point(10, 14);
            this.lblKapasite.Text = "Kapasite (Kişi):";
            // 
            // txtKapasite
            // 
            this.txtKapasite.Location = new System.Drawing.Point(115, 11);
            this.txtKapasite.Name = "txtKapasite";
            this.txtKapasite.Size = new System.Drawing.Size(90, 22);
            // 
            // lblDerinlik
            // 
            this.lblDerinlik.AutoSize = true;
            this.lblDerinlik.Location = new System.Drawing.Point(10, 56);
            this.lblDerinlik.Text = "Derinlik (cm):";
            // 
            // txtDerinlik
            // 
            this.txtDerinlik.Location = new System.Drawing.Point(115, 53);
            this.txtDerinlik.Name = "txtDerinlik";
            this.txtDerinlik.Size = new System.Drawing.Size(90, 22);
            // 
            // pnlFitness
            // 
            this.pnlFitness.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFitness.Controls.Add(this.lblAletSayisi);
            this.pnlFitness.Controls.Add(this.txtAletSayisi);
            this.pnlFitness.Controls.Add(this.lblAciklama);
            this.pnlFitness.Controls.Add(this.txtAciklama);
            this.pnlFitness.Location = new System.Drawing.Point(550, 155);
            this.pnlFitness.Name = "pnlFitness";
            this.pnlFitness.Size = new System.Drawing.Size(220, 115);
            this.pnlFitness.Visible = false;
            // 
            // lblAletSayisi
            // 
            this.lblAletSayisi.AutoSize = true;
            this.lblAletSayisi.Location = new System.Drawing.Point(10, 14);
            this.lblAletSayisi.Text = "Alet Sayısı:";
            // 
            // txtAletSayisi
            // 
            this.txtAletSayisi.Location = new System.Drawing.Point(100, 11);
            this.txtAletSayisi.Name = "txtAletSayisi";
            this.txtAletSayisi.Size = new System.Drawing.Size(105, 22);
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(10, 48);
            this.lblAciklama.Text = "Açıklama:";
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(10, 68);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(195, 22);
            // 
            // Ekle
            // 
            this.Ekle.BackColor = System.Drawing.Color.SteelBlue;
            this.Ekle.ForeColor = System.Drawing.Color.White;
            this.Ekle.Location = new System.Drawing.Point(550, 325);
            this.Ekle.Name = "Ekle";
            this.Ekle.Size = new System.Drawing.Size(220, 38);
            this.Ekle.TabIndex = 8;
            this.Ekle.Text = "Ekle";
            this.Ekle.UseVisualStyleBackColor = false;
            this.Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // Sil
            // 
            this.Sil.BackColor = System.Drawing.Color.IndianRed;
            this.Sil.ForeColor = System.Drawing.Color.White;
            this.Sil.Location = new System.Drawing.Point(550, 375);
            this.Sil.Name = "Sil";
            this.Sil.Size = new System.Drawing.Size(105, 38);
            this.Sil.TabIndex = 9;
            this.Sil.Text = "Sil";
            this.Sil.UseVisualStyleBackColor = false;
            this.Sil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // Guncelle
            // 
            this.Guncelle.BackColor = System.Drawing.Color.SeaGreen;
            this.Guncelle.ForeColor = System.Drawing.Color.White;
            this.Guncelle.Location = new System.Drawing.Point(665, 375);
            this.Guncelle.Name = "Guncelle";
            this.Guncelle.Size = new System.Drawing.Size(105, 38);
            this.Guncelle.TabIndex = 10;
            this.Guncelle.Text = "Güncelle";
            this.Guncelle.UseVisualStyleBackColor = false;
            this.Guncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // MekanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(795, 455);
            this.Controls.Add(this.Guncelle);
            this.Controls.Add(this.Sil);
            this.Controls.Add(this.Ekle);
            this.Controls.Add(this.pnlFitness);
            this.Controls.Add(this.pnlHavuz);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.MekanAd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbTip);
            this.Controls.Add(this.btnAramaTemizle);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvMekanlar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MekanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mekan Yönetimi (PostgreSQL)";
            this.Load += new System.EventHandler(this.MekanForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMekanlar)).EndInit();
            this.pnlHavuz.ResumeLayout(false);
            this.pnlHavuz.PerformLayout();
            this.pnlFitness.ResumeLayout(false);
            this.pnlFitness.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvMekanlar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnAramaTemizle;
        private System.Windows.Forms.ComboBox cmbTip;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox MekanAd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlHavuz;
        private System.Windows.Forms.TextBox txtKapasite;
        private System.Windows.Forms.Label lblKapasite;
        private System.Windows.Forms.TextBox txtDerinlik;
        private System.Windows.Forms.Label lblDerinlik;
        private System.Windows.Forms.Panel pnlFitness;
        private System.Windows.Forms.TextBox txtAletSayisi;
        private System.Windows.Forms.Label lblAletSayisi;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Button Ekle;
        private System.Windows.Forms.Button Sil;
        private System.Windows.Forms.Button Guncelle;
    }
}
