using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace TatilSitesiYonetimi
{
    public partial class OturanForm : Form
    {
        private int? seciliOturanID = null;

        public OturanForm()
        {
            InitializeComponent();
        }

        private void OturanForm_Load(object sender, EventArgs e)
        {
            DaireleriYukle();
            Listele();
        }

        private void DaireleriYukle()
        {
            try
            {
                DataTable dt = Veritabani.Listele(@"
                    SELECT daireid, blok || '-' || no || ' (Kat ' || kat || ')' AS daire_ad
                    FROM Daire
                    ORDER BY blok, no");

                cmbDaire.DataSource = dt;
                cmbDaire.DisplayMember = "daire_ad";
                cmbDaire.ValueMember = "daireid";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Daireler yüklenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Listele(string arama = "")
        {
            try
            {
                string sql = @"
                    SELECT
                        o.oturanid AS ""OturanID"",
                        o.ad AS ""Ad"",
                        o.soyad AS ""Soyad"",
                        o.telefon AS ""Telefon"",
                        o.tip AS ""Tip"",
                        o.daireid AS ""DaireID"",
                        (d.blok || '-' || d.no) AS ""Daire"",
                        ar.aileno AS ""Aile No"",
                        ar.borc AS ""Borç (TL)"",
                        m.gelistarihi AS ""Geliş Tarihi"",
                        m.gidistarihi AS ""Gidiş Tarihi""
                    FROM Oturan o
                    JOIN Daire d ON d.daireid = o.daireid
                    LEFT JOIN AileReisi ar ON ar.oturanid = o.oturanid
                    LEFT JOIN Misafir m ON m.oturanid = o.oturanid";

                DataTable dt;
                if (!string.IsNullOrWhiteSpace(arama))
                {
                    sql += " WHERE o.ad ILIKE @ara OR o.soyad ILIKE @ara OR COALESCE(o.telefon, '') ILIKE @ara OR o.tip ILIKE @ara";
                    sql += " ORDER BY o.oturanid";
                    dt = Veritabani.Listele(sql, new NpgsqlParameter("@ara", "%" + arama.Trim() + "%"));
                }
                else
                {
                    sql += " ORDER BY o.oturanid";
                    dt = Veritabani.Listele(sql);
                }

                dgvOturanlar.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oturanlar listelenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void cmbTip_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tip = cmbTip.SelectedItem?.ToString();
            pnlAileReisi.Visible = tip == "AileReisi";
            pnlMisafir.Visible = tip == "Misafir";
        }

        // PostgreSQL Saklı Yordamı: fn_ekle_oturan çağrılır
        private void btnEkle_Click(object sender, EventArgs e)
        {
            string tip = cmbTip.SelectedItem?.ToString();
            string ad = Ad.Text.Trim();
            string soyad = Soyad.Text.Trim();
            string telefon = Telefon.Text.Trim();

            if (string.IsNullOrEmpty(tip) || string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad) || cmbDaire.SelectedValue == null)
            {
                MessageBox.Show("Lütfen oturan tipi, ad, soyad ve daire seçiniz.");
                return;
            }

            int daireID = Convert.ToInt32(cmbDaire.SelectedValue);
            object aileNoParam = DBNull.Value;
            object kalmaGunParam = 7;

            if (tip == "AileReisi")
            {
                if (!int.TryParse(txtAileNo.Text, out int aileNo))
                {
                    MessageBox.Show("Geçerli bir aile numarası giriniz!");
                    return;
                }
                aileNoParam = aileNo;
            }
            else if (tip == "Misafir")
            {
                if (!int.TryParse(KalmaSuresi.Text, out int kalmaSuresi) || kalmaSuresi <= 0)
                {
                    MessageBox.Show("Geçerli bir kalma süresi (gün) giriniz!");
                    return;
                }
                kalmaGunParam = kalmaSuresi;
            }

            try
            {
                var pAileNo = new NpgsqlParameter("@aileno", NpgsqlTypes.NpgsqlDbType.Integer) { Value = aileNoParam };
                var pKalmaGun = new NpgsqlParameter("@kalmagun", NpgsqlTypes.NpgsqlDbType.Integer) { Value = kalmaGunParam };

                object yeniID = Veritabani.SkalerCalistir(
                    "SELECT fn_ekle_oturan(@ad, @soyad, @tel, @tip, @daireid, @aileno, @kalmagun)",
                    new NpgsqlParameter("@ad", ad),
                    new NpgsqlParameter("@soyad", soyad),
                    new NpgsqlParameter("@tel", telefon),
                    new NpgsqlParameter("@tip", tip),
                    new NpgsqlParameter("@daireid", daireID),
                    pAileNo,
                    pKalmaGun
                );

                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show($"Oturan fn_ekle_oturan fonksiyonu ile eklendi! (ID: {yeniID})");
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
            if (seciliOturanID == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz oturanı tablodan seçiniz.");
                return;
            }

            string tip = cmbTip.SelectedItem?.ToString();
            string ad = Ad.Text.Trim();
            string soyad = Soyad.Text.Trim();
            string telefon = Telefon.Text.Trim();

            if (string.IsNullOrEmpty(tip) || string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad) || cmbDaire.SelectedValue == null)
            {
                MessageBox.Show("Lütfen gerekli alanları doldurunuz.");
                return;
            }

            int daireID = Convert.ToInt32(cmbDaire.SelectedValue);

            try
            {
                using (var baglanti = Veritabani.BaglantiAl())
                using (var tx = baglanti.BeginTransaction())
                {
                    using (var cmd = new NpgsqlCommand(@"
                        UPDATE Oturan
                        SET Ad = @ad, Soyad = @soyad, Telefon = @tel, Tip = @tip, DaireID = @daireid
                        WHERE OturanID = @id", baglanti, tx))
                    {
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@soyad", soyad);
                        cmd.Parameters.AddWithValue("@tel", telefon);
                        cmd.Parameters.AddWithValue("@tip", tip);
                        cmd.Parameters.AddWithValue("@daireid", daireID);
                        cmd.Parameters.AddWithValue("@id", seciliOturanID.Value);
                        cmd.ExecuteNonQuery();
                    }

                    if (tip == "AileReisi")
                    {
                        if (!int.TryParse(txtAileNo.Text, out int aileNo))
                        {
                            tx.Rollback();
                            MessageBox.Show("Geçerli bir aile numarası giriniz!");
                            return;
                        }

                        using (var cmdDel = new NpgsqlCommand("DELETE FROM Misafir WHERE OturanID = @id", baglanti, tx))
                        {
                            cmdDel.Parameters.AddWithValue("@id", seciliOturanID.Value);
                            cmdDel.ExecuteNonQuery();
                        }

                        using (var cmdUp = new NpgsqlCommand(@"
                            INSERT INTO AileReisi (OturanID, AileNo, Borc)
                            VALUES (@id, @aileno, fn_hesap_aidat(@daireid))
                            ON CONFLICT (OturanID) DO UPDATE SET AileNo = @aileno, Borc = fn_hesap_aidat(@daireid)", baglanti, tx))
                        {
                            cmdUp.Parameters.AddWithValue("@id", seciliOturanID.Value);
                            cmdUp.Parameters.AddWithValue("@aileno", aileNo);
                            cmdUp.Parameters.AddWithValue("@daireid", daireID);
                            cmdUp.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        if (!int.TryParse(KalmaSuresi.Text, out int kalmaSuresi) || kalmaSuresi <= 0)
                        {
                            tx.Rollback();
                            MessageBox.Show("Geçerli bir kalma süresi (gün) giriniz!");
                            return;
                        }

                        using (var cmdDel = new NpgsqlCommand("DELETE FROM AileReisi WHERE OturanID = @id", baglanti, tx))
                        {
                            cmdDel.Parameters.AddWithValue("@id", seciliOturanID.Value);
                            cmdDel.ExecuteNonQuery();
                        }

                        using (var cmdUp = new NpgsqlCommand(@"
                            INSERT INTO Misafir (OturanID, GelisTarihi, GidisTarihi)
                            VALUES (@id, CURRENT_DATE, CURRENT_DATE + @gun)
                            ON CONFLICT (OturanID) DO UPDATE SET GidisTarihi = COALESCE(Misafir.GelisTarihi, CURRENT_DATE) + @gun", baglanti, tx))
                        {
                            cmdUp.Parameters.AddWithValue("@id", seciliOturanID.Value);
                            cmdUp.Parameters.AddWithValue("@gun", kalmaSuresi);
                            cmdUp.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }

                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show("Oturan bilgileri başarıyla güncellendi!");
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText, "Veritabanı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Silme işleminde trg_before_oturan_delete tetikleyicisi borç kontrolü yapar
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliOturanID == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz oturanı tablodan seçiniz.");
                return;
            }

            if (MessageBox.Show("Seçili oturanı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("DELETE FROM Oturan WHERE OturanID = @id", new NpgsqlParameter("@id", seciliOturanID.Value));
                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show("Oturan başarıyla silindi.");
            }
            catch (PostgresException ex)
            {
                MessageBox.Show("Tetikleyici Uyarısı:\n" + ex.MessageText, "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOturanlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvOturanlar.Rows[e.RowIndex];
            seciliOturanID = Convert.ToInt32(row.Cells["OturanID"].Value);
            Ad.Text = row.Cells["Ad"].Value?.ToString() ?? "";
            Soyad.Text = row.Cells["Soyad"].Value?.ToString() ?? "";
            Telefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
            string tip = row.Cells["Tip"].Value?.ToString() ?? "";
            cmbTip.SelectedItem = tip;

            if (row.Cells["DaireID"].Value != DBNull.Value)
            {
                cmbDaire.SelectedValue = Convert.ToInt32(row.Cells["DaireID"].Value);
            }

            txtAileNo.Text = row.Cells["Aile No"].Value == DBNull.Value ? "" : row.Cells["Aile No"].Value.ToString();

            if (row.Cells["Geliş Tarihi"].Value != DBNull.Value && row.Cells["Gidiş Tarihi"].Value != DBNull.Value)
            {
                DateTime gelis = Convert.ToDateTime(row.Cells["Geliş Tarihi"].Value);
                DateTime gidis = Convert.ToDateTime(row.Cells["Gidiş Tarihi"].Value);
                KalmaSuresi.Text = Math.Max(1, (int)(gidis - gelis).TotalDays).ToString();
            }
            else
            {
                KalmaSuresi.Clear();
            }
        }

        private void Temizle()
        {
            seciliOturanID = null;
            Ad.Clear();
            Soyad.Clear();
            Telefon.Clear();
            txtAileNo.Clear();
            KalmaSuresi.Clear();
            cmbTip.SelectedIndex = -1;
            pnlAileReisi.Visible = false;
            pnlMisafir.Visible = false;
        }
    }
}
