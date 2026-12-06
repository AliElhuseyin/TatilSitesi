namespace TatilSitesiYonetimi
{
    partial class OdemeForm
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
            this.dgvOdemeler = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.btnAramaTemizle = new System.Windows.Forms.Button();
            this.cmbOturan = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Tutar = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbOdemeTip = new System.Windows.Forms.ComboBox();
            this.lblTip = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.Ekle = new System.Windows.Forms.Button();
            this.Sil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 14);
            this.label1.Text = "Ödeme Listesi:";
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(20, 38);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(340, 22);
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.DimGray;
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(368, 36);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(75, 26);
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnAramaTemizle
            // 
            this.btnAramaTemizle.Location = new System.Drawing.Point(450, 36);
            this.btnAramaTemizle.Name = "btnAramaTemizle";
            this.btnAramaTemizle.Size = new System.Drawing.Size(75, 26);
            this.btnAramaTemizle.Text = "Tümü";
            this.btnAramaTemizle.Click += new System.EventHandler(this.btnAramaTemizle_Click);
            // 
            // dgvOdemeler
            // 
            this.dgvOdemeler.AllowUserToAddRows = false;
            this.dgvOdemeler.AllowUserToDeleteRows = false;
            this.dgvOdemeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOdemeler.BackgroundColor = System.Drawing.Color.White;
            this.dgvOdemeler.Location = new System.Drawing.Point(20, 72);
            this.dgvOdemeler.MultiSelect = false;
            this.dgvOdemeler.Name = "dgvOdemeler";
            this.dgvOdemeler.ReadOnly = true;
            this.dgvOdemeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdemeler.Size = new System.Drawing.Size(505, 360);
            this.dgvOdemeler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOdemeler_CellClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(550, 38);
            this.label2.Text = "Oturan:";
            // 
            // cmbOturan
            // 
            this.cmbOturan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOturan.Location = new System.Drawing.Point(550, 60);
            this.cmbOturan.Name = "cmbOturan";
            this.cmbOturan.Size = new System.Drawing.Size(220, 24);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(550, 96);
            this.label3.Text = "Tutar (TL):";
            // 
            // Tutar
            // 
            this.Tutar.Location = new System.Drawing.Point(550, 118);
            this.Tutar.Name = "Tutar";
            this.Tutar.Size = new System.Drawing.Size(220, 22);
            // 
            // lblTip
            // 
            this.lblTip.AutoSize = true;
            this.lblTip.Location = new System.Drawing.Point(550, 152);
            this.lblTip.Text = "Ödeme Tipi:";
            // 
            // cmbOdemeTip
            // 
            this.cmbOdemeTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeTip.Items.AddRange(new object[] { "Aidat", "Havuz", "Fitness", "Diğer" });
            this.cmbOdemeTip.Location = new System.Drawing.Point(550, 174);
            this.cmbOdemeTip.Name = "cmbOdemeTip";
            this.cmbOdemeTip.Size = new System.Drawing.Size(220, 24);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(550, 210);
            this.label4.Text = "Tarih:";
            // 
            // dtpTarih
            // 
            this.dtpTarih.Location = new System.Drawing.Point(550, 232);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(220, 22);
            // 
            // Ekle
            // 
            this.Ekle.BackColor = System.Drawing.Color.SteelBlue;
            this.Ekle.ForeColor = System.Drawing.Color.White;
            this.Ekle.Location = new System.Drawing.Point(550, 310);
            this.Ekle.Name = "Ekle";
            this.Ekle.Size = new System.Drawing.Size(220, 38);
            this.Ekle.Text = "Ödeme Yap (fn_odeme_yap)";
            this.Ekle.UseVisualStyleBackColor = false;
            this.Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(550, 360);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(105, 38);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // Sil
            // 
            this.Sil.BackColor = System.Drawing.Color.IndianRed;
            this.Sil.ForeColor = System.Drawing.Color.White;
            this.Sil.Location = new System.Drawing.Point(665, 360);
            this.Sil.Name = "Sil";
            this.Sil.Size = new System.Drawing.Size(105, 38);
            this.Sil.Text = "Sil";
            this.Sil.UseVisualStyleBackColor = false;
            this.Sil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // OdemeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(795, 455);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.Sil);
            this.Controls.Add(this.Ekle);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.lblTip);
            this.Controls.Add(this.cmbOdemeTip);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Tutar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbOturan);
            this.Controls.Add(this.btnAramaTemizle);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvOdemeler);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OdemeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödeme Yönetimi (PostgreSQL)";
            this.Load += new System.EventHandler(this.OdemeForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvOdemeler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnAramaTemizle;
        private System.Windows.Forms.ComboBox cmbOturan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Tutar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbOdemeTip;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button Ekle;
        private System.Windows.Forms.Button Sil;
        private System.Windows.Forms.Button btnGuncelle;
    }
}
