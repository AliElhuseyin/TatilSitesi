using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace TatilSitesiYonetimi
{
    public partial class FitnessForm : Form
    {
        private int? seciliKullanimID = null;

        public FitnessForm()
        {
            InitializeComponent();
        }

        private void FitnessForm_Load(object sender, EventArgs e)
        {
            FitnessSalonlariniYukle();
            OturanlariYukle();
            txtSure.Text = "60";
            Listele();
        }

        private void FitnessSalonlariniYukle()
        {
            try
            {
                DataTable dt = Veritabani.Listele(@"
                    SELECT f.mekanid, m.ad || ' (Alet: ' || f.aletsayisi || ')' AS fitness_ad
                    FROM Fitness f
                    JOIN Mekan m ON m.mekanid = f.mekanid
                    ORDER BY f.mekanid");

                cmbFitness.DataSource = dt;
                cmbFitness.DisplayMember = "fitness_ad";
                cmbFitness.ValueMember = "mekanid";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fitness salonları yüklenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OturanlariYukle()
        {
            try
            {
                DataTable dt = Veritabani.Listele(@"
                    SELECT o.oturanid, (o.oturanid || ' - ' || o.ad || ' ' || o.soyad || ' [' || o.tip || ']') AS adsoyad, o.daireid
                    FROM Oturan o
                    ORDER BY o.oturanid");

                cmbOturan.DataSource = dt;
                cmbOturan.DisplayMember = "adsoyad";
                cmbOturan.ValueMember = "oturanid";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oturanlar yüklenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Listele(string arama = "")
        {
            try
            {
                string sql = @"
                    SELECT
                        fk.kullanimid AS ""KayıtID"",
                        fk.mekanid AS ""MekanID"",
                        m.ad AS ""Fitness Salonu"",
                        fk.oturanid AS ""OturanID"",
                        (o.ad || ' ' || o.soyad) AS ""Oturan"",
                        fk.tarih AS ""Tarih"",
                        fk.suredakika AS ""Süre (dk)"",
                        fk.durum AS ""Durum""
                    FROM FitnessKullanim fk
                    JOIN Mekan m ON m.mekanid = fk.mekanid
                    JOIN Oturan o ON o.oturanid = fk.oturanid";

                DataTable dt;
                if (!string.IsNullOrWhiteSpace(arama))
                {
                    sql += " WHERE (o.ad || ' ' || o.soyad) ILIKE @ara OR m.ad ILIKE @ara OR fk.durum ILIKE @ara";
                    sql += " ORDER BY fk.kullanimid DESC";
                    dt = Veritabani.Listele(sql, new NpgsqlParameter("@ara", "%" + arama.Trim() + "%"));
                }
                else
                {
                    sql += " ORDER BY fk.kullanimid DESC";
                    dt = Veritabani.Listele(sql);
                }

                dgvFitnessKullanimlar.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fitness kullanımları listelenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            Listele(txtAra.Text);
        }

        private void btnAramaTemizle_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            Listele();
        }

        // PostgreSQL Saklı Yordamı: fn_ekle_kullanim çağrılır
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbFitness.SelectedValue == null || cmbOturan.SelectedValue == null)
            {
                MessageBox.Show("Lütfen fitness salonu ve oturan seçiniz.");
                return;
            }

            if (!int.TryParse(txtSure.Text, out int sure) || sure <= 0)
            {
                MessageBox.Show("Geçerli bir kullanım süresi (dk) giriniz.");
                return;
            }

            int mekanID = Convert.ToInt32(cmbFitness.SelectedValue);
            int oturanID = Convert.ToInt32(cmbOturan.SelectedValue);

            try
            {
                object sonucDurum = Veritabani.SkalerCalistir(
                    "SELECT fn_ekle_kullanim(@mekanid, @oturanid, @sure)",
                    new NpgsqlParameter("@mekanid", mekanID),
                    new NpgsqlParameter("@oturanid", oturanID),
                    new NpgsqlParameter("@sure", sure)
                );

                Durum.Text = sonucDurum?.ToString() ?? "";
                Listele(txtAra.Text);
                MessageBox.Show("Fitness kullanım kaydı fn_ekle_kullanim fonksiyonu ile eklendi.\nSonuç: " + Durum.Text);
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText, "Veritabanı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKullanimID == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz kaydı tablodan seçiniz.");
                return;
            }

            if (cmbFitness.SelectedValue == null || cmbOturan.SelectedValue == null || !int.TryParse(txtSure.Text, out int sure) || sure <= 0)
            {
                MessageBox.Show("Lütfen geçerli fitness salonu, oturan ve süre giriniz.");
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "UPDATE FitnessKullanim SET MekanID = @mekanid, OturanID = @oturanid, Tarih = @tarih, SureDakika = @sure, Durum = @durum WHERE KullanimID = @id",
                    new NpgsqlParameter("@mekanid", Convert.ToInt32(cmbFitness.SelectedValue)),
                    new NpgsqlParameter("@oturanid", Convert.ToInt32(cmbOturan.SelectedValue)),
                    new NpgsqlParameter("@tarih", dtpTarih.Value),
                    new NpgsqlParameter("@sure", sure),
                    new NpgsqlParameter("@durum", string.IsNullOrWhiteSpace(Durum.Text) ? "Kullandırıldı" : Durum.Text.Trim()),
                    new NpgsqlParameter("@id", seciliKullanimID.Value)
                );

                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show("Fitness kullanım kaydı başarıyla güncellendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKullanimID == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kaydı tablodan seçiniz.");
                return;
            }

            if (MessageBox.Show("Seçili kaydı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("DELETE FROM FitnessKullanim WHERE KullanimID = @id", new NpgsqlParameter("@id", seciliKullanimID.Value));
                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show("Kayıt silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // PostgreSQL Saklı Yordamı: fn_hesap_aidat çağrılır
        private void btnKontrol_Click(object sender, EventArgs e)
        {
            if (cmbOturan.SelectedItem is DataRowView drv)
            {
                int daireID = Convert.ToInt32(drv["daireid"]);
                try
                {
                    object borcObj = Veritabani.SkalerCalistir(
                        "SELECT fn_hesap_aidat(@daireid)",
                        new NpgsqlParameter("@daireid", daireID)
                    );

                    decimal borc = borcObj == null || borcObj == DBNull.Value ? 0 : Convert.ToDecimal(borcObj);
                    Durum.Text = borc > 0
                        ? $"Borç Var ({borc:N2} TL)"
                        : "Borç Yok (0,00 TL) - Kullanabilir";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Borç kontrolünde hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir oturan seçiniz.");
            }
        }

        private void dgvFitnessKullanimlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvFitnessKullanimlar.Rows[e.RowIndex];
            seciliKullanimID = Convert.ToInt32(row.Cells["KayıtID"].Value);
            cmbFitness.SelectedValue = Convert.ToInt32(row.Cells["MekanID"].Value);
            cmbOturan.SelectedValue = Convert.ToInt32(row.Cells["OturanID"].Value);
            dtpTarih.Value = Convert.ToDateTime(row.Cells["Tarih"].Value);
            txtSure.Text = row.Cells["Süre (dk)"].Value?.ToString() ?? "60";
            Durum.Text = row.Cells["Durum"].Value?.ToString() ?? "";
        }

        private void Temizle()
        {
            seciliKullanimID = null;
            txtSure.Text = "60";
            dtpTarih.Value = DateTime.Now;
            Durum.Clear();
        }
    }
}
