using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Npgsql;

namespace TatilSitesiYonetimi
{
    public partial class OdemeForm : Form
    {
        private int? seciliOdemeID = null;

        public OdemeForm()
        {
            InitializeComponent();
        }

        private void OdemeForm_Load(object sender, EventArgs e)
        {
            OturanlariYukle();
            cmbOdemeTip.SelectedIndex = 0;
            Listele();
        }

        private void OturanlariYukle()
        {
            try
            {
                DataTable dt = Veritabani.Listele(@"
                    SELECT o.oturanid, (o.oturanid || ' - ' || o.ad || ' ' || o.soyad || ' (' || d.blok || '-' || d.no || ')') AS adsoyad
                    FROM Oturan o
                    JOIN Daire d ON d.daireid = o.daireid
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
                        od.odemeid AS ""ÖdemeID"",
                        od.oturanid AS ""OturanID"",
                        COALESCE(o.ad || ' ' || o.soyad, 'Silinmiş Oturan') AS ""Oturan"",
                        od.tutar AS ""Tutar (TL)"",
                        od.tip AS ""Ödeme Tipi"",
                        od.tarih AS ""Tarih""
                    FROM Odeme od
                    LEFT JOIN Oturan o ON o.oturanid = od.oturanid";

                DataTable dt;
                if (!string.IsNullOrWhiteSpace(arama))
                {
                    sql += " WHERE COALESCE(o.ad || ' ' || o.soyad, '') ILIKE @ara OR od.tip ILIKE @ara";
                    sql += " ORDER BY od.odemeid DESC";
                    dt = Veritabani.Listele(sql, new NpgsqlParameter("@ara", "%" + arama.Trim() + "%"));
                }
                else
                {
                    sql += " ORDER BY od.odemeid DESC";
                    dt = Veritabani.Listele(sql);
                }

                dgvOdemeler.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödemeler listelenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // PostgreSQL Saklı Yordamı: fn_odeme_yap çağrılır (Trigger ile OdemeLog'a yazar ve Aidatları kapatır)
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbOturan.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir oturan seçiniz.");
                return;
            }

            string tutarStr = Tutar.Text.Trim().Replace('.', ',');
            if (!decimal.TryParse(tutarStr, NumberStyles.Any, new CultureInfo("tr-TR"), out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Geçerli bir ödeme tutarı giriniz!");
                return;
            }

            int oturanID = Convert.ToInt32(cmbOturan.SelectedValue);
            string tip = cmbOdemeTip.SelectedItem?.ToString() ?? "Aidat";

            try
            {
                object yeniOdemeID = Veritabani.SkalerCalistir(
                    "SELECT fn_odeme_yap(@oturanid, @tutar, @tip)",
                    new NpgsqlParameter("@oturanid", oturanID),
                    new NpgsqlParameter("@tutar", tutar),
                    new NpgsqlParameter("@tip", tip)
                );

                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show($"Ödeme fn_odeme_yap fonksiyonu ile kaydedildi! (Ödeme ID: {yeniOdemeID})\nOdemeLog tetikleyicisi otomatik çalıştı.");
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText, "Veritabanı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödeme eklenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliOdemeID == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz ödemeyi tablodan seçiniz.");
                return;
            }

            if (cmbOturan.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir oturan seçiniz.");
                return;
            }

            string tutarStr = Tutar.Text.Trim().Replace('.', ',');
            if (!decimal.TryParse(tutarStr, NumberStyles.Any, new CultureInfo("tr-TR"), out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Geçerli bir ödeme tutarı giriniz!");
                return;
            }

            int oturanID = Convert.ToInt32(cmbOturan.SelectedValue);
            string tip = cmbOdemeTip.SelectedItem?.ToString() ?? "Aidat";

            try
            {
                Veritabani.KomutCalistir(
                    "UPDATE Odeme SET OturanID = @oturanid, Tutar = @tutar, Tip = @tip, Tarih = @tarih WHERE OdemeID = @id",
                    new NpgsqlParameter("@oturanid", oturanID),
                    new NpgsqlParameter("@tutar", tutar),
                    new NpgsqlParameter("@tip", tip),
                    new NpgsqlParameter("@tarih", dtpTarih.Value),
                    new NpgsqlParameter("@id", seciliOdemeID.Value)
                );

                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show("Ödeme bilgileri başarıyla güncellendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliOdemeID == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ödemeyi tablodan seçiniz.");
                return;
            }

            if (MessageBox.Show("Seçili ödemeyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("DELETE FROM Odeme WHERE OdemeID = @id", new NpgsqlParameter("@id", seciliOdemeID.Value));
                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show("Ödeme kaydı silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOdemeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvOdemeler.Rows[e.RowIndex];
            seciliOdemeID = Convert.ToInt32(row.Cells["ÖdemeID"].Value);

            if (row.Cells["OturanID"].Value != DBNull.Value)
            {
                cmbOturan.SelectedValue = Convert.ToInt32(row.Cells["OturanID"].Value);
            }

            Tutar.Text = row.Cells["Tutar (TL)"].Value?.ToString() ?? "";
            string tip = row.Cells["Ödeme Tipi"].Value?.ToString() ?? "Aidat";
            cmbOdemeTip.SelectedItem = tip;

            if (row.Cells["Tarih"].Value != DBNull.Value)
            {
                dtpTarih.Value = Convert.ToDateTime(row.Cells["Tarih"].Value);
            }
        }

        private void Temizle()
        {
            seciliOdemeID = null;
            Tutar.Clear();
            dtpTarih.Value = DateTime.Now;
            if (cmbOdemeTip.Items.Count > 0) cmbOdemeTip.SelectedIndex = 0;
        }
    }
}
