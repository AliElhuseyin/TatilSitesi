namespace TatilSitesiYonetimi
{
    partial class OturanForm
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
            this.dgvOturanlar = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.btnAramaTemizle = new System.Windows.Forms.Button();
            this.cmbTip = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Ad = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Soyad = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Telefon = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbDaire = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlAileReisi = new System.Windows.Forms.Panel();
            this.txtAileNo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.pnlMisafir = new System.Windows.Forms.Panel();
            this.KalmaSuresi = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.Ekle = new System.Windows.Forms.Button();
            this.Sil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOturanlar)).BeginInit();
            this.pnlAileReisi.SuspendLayout();
            this.pnlMisafir.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 14);
            this.label1.Name = "label1";
            this.label1.Text = "Oturan Listesi:";
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(20, 38);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(420, 22);
            this.txtAra.TabIndex = 0;
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.DimGray;
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(448, 36);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(75, 26);
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnAramaTemizle
            // 
            this.btnAramaTemizle.Location = new System.Drawing.Point(530, 36);
            this.btnAramaTemizle.Name = "btnAramaTemizle";
            this.btnAramaTemizle.Size = new System.Drawing.Size(75, 26);
            this.btnAramaTemizle.Text = "Tümü";
            this.btnAramaTemizle.Click += new System.EventHandler(this.btnAramaTemizle_Click);
            // 
            // dgvOturanlar
            // 
            this.dgvOturanlar.AllowUserToAddRows = false;
            this.dgvOturanlar.AllowUserToDeleteRows = false;
            this.dgvOturanlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOturanlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvOturanlar.Location = new System.Drawing.Point(20, 72);
            this.dgvOturanlar.MultiSelect = false;
            this.dgvOturanlar.Name = "dgvOturanlar";
            this.dgvOturanlar.ReadOnly = true;
            this.dgvOturanlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOturanlar.Size = new System.Drawing.Size(585, 420);
            this.dgvOturanlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOturanlar_CellClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(625, 38);
            this.label2.Text = "Oturan Tipi:";
            // 
            // cmbTip
            // 
            this.cmbTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTip.Items.AddRange(new object[] { "AileReisi", "Misafir" });
            this.cmbTip.Location = new System.Drawing.Point(625, 58);
            this.cmbTip.Name = "cmbTip";
            this.cmbTip.Size = new System.Drawing.Size(220, 24);
            this.cmbTip.SelectedIndexChanged += new System.EventHandler(this.cmbTip_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(625, 92);
            this.label3.Text = "Ad:";
            // 
            // Ad
            // 
            this.Ad.Location = new System.Drawing.Point(625, 112);
            this.Ad.Name = "Ad";
            this.Ad.Size = new System.Drawing.Size(220, 22);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(625, 144);
            this.label4.Text = "Soyad:";
            // 
            // Soyad
            // 
            this.Soyad.Location = new System.Drawing.Point(625, 164);
            this.Soyad.Name = "Soyad";
            this.Soyad.Size = new System.Drawing.Size(220, 22);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(625, 196);
            this.label5.Text = "Telefon:";
            // 
            // Telefon
            // 
            this.Telefon.Location = new System.Drawing.Point(625, 216);
            this.Telefon.Name = "Telefon";
            this.Telefon.Size = new System.Drawing.Size(220, 22);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(625, 248);
            this.label6.Text = "Daire:";
            // 
            // cmbDaire
            // 
            this.cmbDaire.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDaire.Location = new System.Drawing.Point(625, 268);
            this.cmbDaire.Name = "cmbDaire";
            this.cmbDaire.Size = new System.Drawing.Size(220, 24);
            // 
            // pnlAileReisi
            // 
            this.pnlAileReisi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAileReisi.Controls.Add(this.txtAileNo);
            this.pnlAileReisi.Controls.Add(this.label7);
            this.pnlAileReisi.Location = new System.Drawing.Point(625, 305);
            this.pnlAileReisi.Name = "pnlAileReisi";
            this.pnlAileReisi.Size = new System.Drawing.Size(220, 52);
            this.pnlAileReisi.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 16);
            this.label7.Text = "Aile No:";
            // 
            // txtAileNo
            // 
            this.txtAileNo.Location = new System.Drawing.Point(110, 13);
            this.txtAileNo.Name = "txtAileNo";
            this.txtAileNo.Size = new System.Drawing.Size(95, 22);
            // 
            // pnlMisafir
            // 
            this.pnlMisafir.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMisafir.Controls.Add(this.KalmaSuresi);
            this.pnlMisafir.Controls.Add(this.label8);
            this.pnlMisafir.Location = new System.Drawing.Point(625, 305);
            this.pnlMisafir.Name = "pnlMisafir";
            this.pnlMisafir.Size = new System.Drawing.Size(220, 52);
            this.pnlMisafir.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 16);
            this.label8.Text = "Kalma (Gün):";
            // 
            // KalmaSuresi
            // 
            this.KalmaSuresi.Location = new System.Drawing.Point(110, 13);
            this.KalmaSuresi.Name = "KalmaSuresi";
            this.KalmaSuresi.Size = new System.Drawing.Size(95, 22);
            // 
            // Ekle
            // 
            this.Ekle.BackColor = System.Drawing.Color.SteelBlue;
            this.Ekle.ForeColor = System.Drawing.Color.White;
            this.Ekle.Location = new System.Drawing.Point(625, 385);
            this.Ekle.Name = "Ekle";
            this.Ekle.Size = new System.Drawing.Size(220, 38);
            this.Ekle.Text = "Ekle (fn_ekle_oturan)";
            this.Ekle.UseVisualStyleBackColor = false;
            this.Ekle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(625, 435);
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
            this.Sil.Location = new System.Drawing.Point(740, 435);
            this.Sil.Name = "Sil";
            this.Sil.Size = new System.Drawing.Size(105, 38);
            this.Sil.Text = "Sil";
            this.Sil.UseVisualStyleBackColor = false;
            this.Sil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // OturanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(870, 510);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.Sil);
            this.Controls.Add(this.Ekle);
            this.Controls.Add(this.pnlMisafir);
            this.Controls.Add(this.pnlAileReisi);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbDaire);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Telefon);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Soyad);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Ad);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbTip);
            this.Controls.Add(this.btnAramaTemizle);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvOturanlar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OturanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oturan Yönetimi (PostgreSQL)";
            this.Load += new System.EventHandler(this.OturanForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOturanlar)).EndInit();
            this.pnlAileReisi.ResumeLayout(false);
            this.pnlAileReisi.PerformLayout();
            this.pnlMisafir.ResumeLayout(false);
            this.pnlMisafir.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvOturanlar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnAramaTemizle;
        private System.Windows.Forms.ComboBox cmbTip;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Ad;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Soyad;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Telefon;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbDaire;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel pnlAileReisi;
        private System.Windows.Forms.TextBox txtAileNo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel pnlMisafir;
        private System.Windows.Forms.TextBox KalmaSuresi;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button Ekle;
        private System.Windows.Forms.Button Sil;
        private System.Windows.Forms.Button btnGuncelle;
    }
}
