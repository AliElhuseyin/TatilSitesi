using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace TatilSitesiYonetimi
{
    public partial class MekanForm : Form
    {
        private int? seciliMekanID = null;

        public MekanForm()
        {
            InitializeComponent();
        }

        private void MekanForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele(string arama = "")
        {
            try
            {
                string sql = @"
                    SELECT
                        m.mekanid AS ""MekanID"",
                        m.ad AS ""Mekan Adı"",
                        m.tip AS ""Tip"",
                        h.kapasite AS ""Havuz Kapasite"",
                        h.derinlikcm AS ""Derinlik (cm)"",
                        f.aletsayisi AS ""Alet Sayısı"",
                        f.aciklama AS ""Fitness Açıklama""
                    FROM Mekan m
                    LEFT JOIN Havuz h ON h.mekanid = m.mekanid
                    LEFT JOIN Fitness f ON f.mekanid = m.mekanid";

                DataTable dt;
                if (!string.IsNullOrWhiteSpace(arama))
                {
                    sql += " WHERE m.ad ILIKE @ara OR m.tip ILIKE @ara OR COALESCE(f.aciklama, '') ILIKE @ara";
                    sql += " ORDER BY m.mekanid";
                    dt = Veritabani.Listele(sql, new NpgsqlParameter("@ara", "%" + arama.Trim() + "%"));
                }
                else
                {
                    sql += " ORDER BY m.mekanid";
                    dt = Veritabani.Listele(sql);
                }

                dgvMekanlar.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mekanlar listelenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            pnlHavuz.Visible = tip == "Havuz";
            pnlFitness.Visible = tip == "Fitness";
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string tip = cmbTip.SelectedItem?.ToString();
            string ad = MekanAd.Text.Trim();

            if (string.IsNullOrEmpty(tip) || string.IsNullOrEmpty(ad))
            {
                MessageBox.Show("Lütfen mekan tipi ve adını giriniz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiAl())
                using (var tx = baglanti.BeginTransaction())
                {
                    int yeniMekanID;
                    using (var cmd = new NpgsqlCommand("INSERT INTO Mekan (Ad, Tip) VALUES (@ad, @tip) RETURNING MekanID", baglanti, tx))
                    {
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@tip", tip);
                        yeniMekanID = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    if (tip == "Havuz")
                    {
                        if (!int.TryParse(txtKapasite.Text, out int kapasite) || !int.TryParse(txtDerinlik.Text, out int derinlik))
                        {
                            tx.Rollback();
                            MessageBox.Show("Geçerli bir havuz kapasitesi ve derinlik (cm) giriniz.");
                            return;
                        }

                        using (var cmd = new NpgsqlCommand("INSERT INTO Havuz (MekanID, Kapasite, DerinlikCm) VALUES (@id, @kap, @der)", baglanti, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", yeniMekanID);
                            cmd.Parameters.AddWithValue("@kap", kapasite);
                            cmd.Parameters.AddWithValue("@der", derinlik);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (tip == "Fitness")
                    {
                        if (!int.TryParse(txtAletSayisi.Text, out int aletSayisi))
                        {
                            tx.Rollback();
                            MessageBox.Show("Geçerli bir alet sayısı giriniz.");
                            return;
                        }

                        using (var cmd = new NpgsqlCommand("INSERT INTO Fitness (MekanID, Aciklama, AletSayisi) VALUES (@id, @aciklama, @alet)", baglanti, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", yeniMekanID);
                            cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
                            cmd.Parameters.AddWithValue("@alet", aletSayisi);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }

                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show("Mekan veritabanına başarıyla eklendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMekanID == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz mekanı tablodan seçiniz.");
                return;
            }

            string tip = cmbTip.SelectedItem?.ToString();
            string ad = MekanAd.Text.Trim();
            if (string.IsNullOrEmpty(tip) || string.IsNullOrEmpty(ad))
            {
                MessageBox.Show("Lütfen mekan tipi ve adını giriniz.");
                return;
            }

            try
            {
                using (var baglanti = Veritabani.BaglantiAl())
                using (var tx = baglanti.BeginTransaction())
                {
                    using (var cmd = new NpgsqlCommand("UPDATE Mekan SET Ad = @ad, Tip = @tip WHERE MekanID = @id", baglanti, tx))
                    {
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@tip", tip);
                        cmd.Parameters.AddWithValue("@id", seciliMekanID.Value);
                        cmd.ExecuteNonQuery();
                    }

                    if (tip == "Havuz")
                    {
                        if (!int.TryParse(txtKapasite.Text, out int kapasite) || !int.TryParse(txtDerinlik.Text, out int derinlik))
                        {
                            tx.Rollback();
                            MessageBox.Show("Geçerli bir havuz kapasitesi ve derinlik (cm) giriniz.");
                            return;
                        }

                        using (var cmdDel = new NpgsqlCommand("DELETE FROM Fitness WHERE MekanID = @id", baglanti, tx))
                        {
                            cmdDel.Parameters.AddWithValue("@id", seciliMekanID.Value);
                            cmdDel.ExecuteNonQuery();
                        }

                        using (var cmd = new NpgsqlCommand(@"
                            INSERT INTO Havuz (MekanID, Kapasite, DerinlikCm)
                            VALUES (@id, @kap, @der)
                            ON CONFLICT (MekanID) DO UPDATE SET Kapasite = @kap, DerinlikCm = @der", baglanti, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", seciliMekanID.Value);
                            cmd.Parameters.AddWithValue("@kap", kapasite);
                            cmd.Parameters.AddWithValue("@der", derinlik);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (tip == "Fitness")
                    {
                        if (!int.TryParse(txtAletSayisi.Text, out int aletSayisi))
                        {
                            tx.Rollback();
                            MessageBox.Show("Geçerli bir alet sayısı giriniz.");
                            return;
                        }

                        using (var cmdDel = new NpgsqlCommand("DELETE FROM Havuz WHERE MekanID = @id", baglanti, tx))
                        {
                            cmdDel.Parameters.AddWithValue("@id", seciliMekanID.Value);
                            cmdDel.ExecuteNonQuery();
                        }

                        using (var cmd = new NpgsqlCommand(@"
                            INSERT INTO Fitness (MekanID, Aciklama, AletSayisi)
                            VALUES (@id, @aciklama, @alet)
                            ON CONFLICT (MekanID) DO UPDATE SET Aciklama = @aciklama, AletSayisi = @alet", baglanti, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", seciliMekanID.Value);
                            cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
                            cmd.Parameters.AddWithValue("@alet", aletSayisi);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (var cmdDelH = new NpgsqlCommand("DELETE FROM Havuz WHERE MekanID = @id", baglanti, tx))
                        {
                            cmdDelH.Parameters.AddWithValue("@id", seciliMekanID.Value);
                            cmdDelH.ExecuteNonQuery();
                        }
                        using (var cmdDelF = new NpgsqlCommand("DELETE FROM Fitness WHERE MekanID = @id", baglanti, tx))
                        {
                            cmdDelF.Parameters.AddWithValue("@id", seciliMekanID.Value);
                            cmdDelF.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }

                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show("Mekan başarıyla güncellendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliMekanID == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz mekanı tablodan seçiniz.");
                return;
            }

            if (MessageBox.Show("Seçili mekanı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("DELETE FROM Mekan WHERE MekanID = @id", new NpgsqlParameter("@id", seciliMekanID.Value));
                Listele(txtAra.Text);
                Temizle();
                MessageBox.Show("Mekan silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMekanlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMekanlar.Rows[e.RowIndex];
            seciliMekanID = Convert.ToInt32(row.Cells["MekanID"].Value);
            MekanAd.Text = row.Cells["Mekan Adı"].Value?.ToString() ?? "";
            string tip = row.Cells["Tip"].Value?.ToString() ?? "";
            cmbTip.SelectedItem = tip;

            txtKapasite.Text = row.Cells["Havuz Kapasite"].Value == DBNull.Value ? "" : row.Cells["Havuz Kapasite"].Value.ToString();
            txtDerinlik.Text = row.Cells["Derinlik (cm)"].Value == DBNull.Value ? "" : row.Cells["Derinlik (cm)"].Value.ToString();
            txtAletSayisi.Text = row.Cells["Alet Sayısı"].Value == DBNull.Value ? "" : row.Cells["Alet Sayısı"].Value.ToString();
            txtAciklama.Text = row.Cells["Fitness Açıklama"].Value == DBNull.Value ? "" : row.Cells["Fitness Açıklama"].Value.ToString();
        }

        private void Temizle()
        {
            seciliMekanID = null;
            MekanAd.Clear();
            txtKapasite.Clear();
            txtDerinlik.Clear();
            txtAletSayisi.Clear();
            txtAciklama.Clear();
            cmbTip.SelectedIndex = -1;
            pnlHavuz.Visible = false;
            pnlFitness.Visible = false;
        }
    }
}
