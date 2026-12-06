using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Npgsql;

namespace TatilSitesiYonetimi
{
    public partial class DaireAidatForm : Form
    {
        private int? seciliDaireID = null;
        private int? seciliAidatID = null;

        public DaireAidatForm()
        {
            InitializeComponent();
        }

        private void DaireAidatForm_Load(object sender, EventArgs e)
        {
            DaireleriListele();
            DaireComboDoldur();
            AidatlariListele();
        }

        // ==================== DAİRE İŞLEMLERİ ====================

        private void DaireleriListele(string arama = "")
        {
            try
            {
                string sql = @"
                    SELECT
                        d.daireid AS ""DaireID"",
                        d.blok AS ""Blok"",
                        d.no AS ""No"",
                        d.kat AS ""Kat"",
                        fn_hesap_aidat(d.daireid) AS ""Ödenmemiş Borç (TL)""
                    FROM Daire d";

                DataTable dt;
                if (!string.IsNullOrWhiteSpace(arama))
                {
                    sql += " WHERE d.blok ILIKE @ara OR CAST(d.no AS TEXT) ILIKE @ara";
                    sql += " ORDER BY d.blok, d.no";
                    dt = Veritabani.Listele(sql, new NpgsqlParameter("@ara", "%" + arama.Trim() + "%"));
                }
                else
                {
                    sql += " ORDER BY d.blok, d.no";
                    dt = Veritabani.Listele(sql);
                }

                dgvDaireler.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Daireler listelenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DaireComboDoldur()
        {
            try
            {
                DataTable dt = Veritabani.Listele("SELECT daireid, (blok || '-' || no) AS daire_ad FROM Daire ORDER BY blok, no");
                cmbAidatDaire.DataSource = dt;
                cmbAidatDaire.DisplayMember = "daire_ad";
                cmbAidatDaire.ValueMember = "daireid";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Daire listesi yüklenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDaireAra_Click(object sender, EventArgs e)
        {
            DaireleriListele(txtDaireAra.Text);
        }

        private void btnDaireTumu_Click(object sender, EventArgs e)
        {
            txtDaireAra.Clear();
            DaireleriListele();
        }

        private void btnDaireEkle_Click(object sender, EventArgs e)
        {
            string blok = txtBlok.Text.Trim();
            if (string.IsNullOrEmpty(blok) || !int.TryParse(txtNo.Text, out int no) || !int.TryParse(txtKat.Text, out int kat))
            {
                MessageBox.Show("Geçerli Blok, Daire No ve Kat bilgisi giriniz.");
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "INSERT INTO Daire (Blok, No, Kat) VALUES (@blok, @no, @kat)",
                    new NpgsqlParameter("@blok", blok),
                    new NpgsqlParameter("@no", no),
                    new NpgsqlParameter("@kat", kat)
                );

                DaireleriListele(txtDaireAra.Text);
                DaireComboDoldur();
                DaireTemizle();
                MessageBox.Show("Daire eklendi!");
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText, "Veritabanı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDaireGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliDaireID == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz daireyi seçiniz.");
                return;
            }

            string blok = txtBlok.Text.Trim();
            if (string.IsNullOrEmpty(blok) || !int.TryParse(txtNo.Text, out int no) || !int.TryParse(txtKat.Text, out int kat))
            {
                MessageBox.Show("Geçerli Blok, Daire No ve Kat bilgisi giriniz.");
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "UPDATE Daire SET Blok = @blok, No = @no, Kat = @kat WHERE DaireID = @id",
                    new NpgsqlParameter("@blok", blok),
                    new NpgsqlParameter("@no", no),
                    new NpgsqlParameter("@kat", kat),
                    new NpgsqlParameter("@id", seciliDaireID.Value)
                );

                DaireleriListele(txtDaireAra.Text);
                DaireComboDoldur();
                DaireTemizle();
                MessageBox.Show("Daire güncellendi!");
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText, "Veritabanı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDaireSil_Click(object sender, EventArgs e)
        {
            if (seciliDaireID == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz daireyi seçiniz.");
                return;
            }

            if (MessageBox.Show("Seçili daireyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("DELETE FROM Daire WHERE DaireID = @id", new NpgsqlParameter("@id", seciliDaireID.Value));
                DaireleriListele(txtDaireAra.Text);
                DaireComboDoldur();
                AidatlariListele(txtAidatAra.Text);
                DaireTemizle();
                MessageBox.Show("Daire silindi.");
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText, "Veritabanı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDaireler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvDaireler.Rows[e.RowIndex];
            seciliDaireID = Convert.ToInt32(row.Cells["DaireID"].Value);
            txtBlok.Text = row.Cells["Blok"].Value?.ToString() ?? "";
            txtNo.Text = row.Cells["No"].Value?.ToString() ?? "";
            txtKat.Text = row.Cells["Kat"].Value?.ToString() ?? "";
        }

        private void DaireTemizle()
        {
            seciliDaireID = null;
            txtBlok.Clear();
            txtNo.Clear();
            txtKat.Clear();
        }

        // ==================== AİDAT İŞLEMLERİ ====================

        private void AidatlariListele(string arama = "")
        {
            try
            {
                string sql = @"
                    SELECT
                        a.aidatid AS ""AidatID"",
                        a.daireid AS ""DaireID"",
                        (d.blok || '-' || d.no) AS ""Daire"",
                        a.donem AS ""Dönem"",
                        a.tutar AS ""Tutar (TL)"",
                        a.odenmedurumu AS ""Ödendi Mi"",
                        a.odenmetarihi AS ""Ödenme Tarihi""
                    FROM Aidat a
                    JOIN Daire d ON d.daireid = a.daireid";

                DataTable dt;
                if (!string.IsNullOrWhiteSpace(arama))
                {
                    sql += " WHERE a.donem ILIKE @ara OR (d.blok || '-' || d.no) ILIKE @ara";
                    sql += " ORDER BY a.aidatid DESC";
                    dt = Veritabani.Listele(sql, new NpgsqlParameter("@ara", "%" + arama.Trim() + "%"));
                }
                else
                {
                    sql += " ORDER BY a.aidatid DESC";
                    dt = Veritabani.Listele(sql);
                }

                dgvAidatlar.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aidatlar listelenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAidatAra_Click(object sender, EventArgs e)
        {
            AidatlariListele(txtAidatAra.Text);
        }

        private void btnAidatTumu_Click(object sender, EventArgs e)
        {
            txtAidatAra.Clear();
            AidatlariListele();
        }

        private void btnAidatEkle_Click(object sender, EventArgs e)
        {
            if (cmbAidatDaire.SelectedValue == null || string.IsNullOrWhiteSpace(txtDonem.Text))
            {
                MessageBox.Show("Lütfen daire ve dönem (ör: 2026-11) giriniz.");
                return;
            }

            string tutarStr = txtAidatTutar.Text.Trim().Replace('.', ',');
            if (!decimal.TryParse(tutarStr, NumberStyles.Any, new CultureInfo("tr-TR"), out decimal tutar) || tutar < 0)
            {
                MessageBox.Show("Geçerli bir aidat tutarı giriniz.");
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "INSERT INTO Aidat (DaireID, Donem, Tutar, OdenmeDurumu, OdenmeTarihi) VALUES (@daireid, @donem, @tutar, @odendi, @tarih)",
                    new NpgsqlParameter("@daireid", Convert.ToInt32(cmbAidatDaire.SelectedValue)),
                    new NpgsqlParameter("@donem", txtDonem.Text.Trim()),
                    new NpgsqlParameter("@tutar", tutar),
                    new NpgsqlParameter("@odendi", chkOdendi.Checked),
                    new NpgsqlParameter("@tarih", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = chkOdendi.Checked ? (object)DateTime.Now : DBNull.Value }
                );

                AidatlariListele(txtAidatAra.Text);
                DaireleriListele(txtDaireAra.Text);
                AidatTemizle();
                MessageBox.Show("Aidat eklendi! (trg_after_aidat_change tetikleyicisi borçları otomatik güncelledi.)");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aidat eklenirken hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAidatGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliAidatID == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz aidat kaydını seçiniz.");
                return;
            }

            if (cmbAidatDaire.SelectedValue == null || string.IsNullOrWhiteSpace(txtDonem.Text))
            {
                MessageBox.Show("Lütfen daire ve dönem giriniz.");
                return;
            }

            string tutarStr = txtAidatTutar.Text.Trim().Replace('.', ',');
            if (!decimal.TryParse(tutarStr, NumberStyles.Any, new CultureInfo("tr-TR"), out decimal tutar) || tutar < 0)
            {
                MessageBox.Show("Geçerli bir aidat tutarı giriniz.");
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "UPDATE Aidat SET DaireID = @daireid, Donem = @donem, Tutar = @tutar, OdenmeDurumu = @odendi, OdenmeTarihi = @tarih WHERE AidatID = @id",
                    new NpgsqlParameter("@daireid", Convert.ToInt32(cmbAidatDaire.SelectedValue)),
                    new NpgsqlParameter("@donem", txtDonem.Text.Trim()),
                    new NpgsqlParameter("@tutar", tutar),
                    new NpgsqlParameter("@odendi", chkOdendi.Checked),
                    new NpgsqlParameter("@tarih", NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = chkOdendi.Checked ? (object)DateTime.Now : DBNull.Value },
                    new NpgsqlParameter("@id", seciliAidatID.Value)
                );

                AidatlariListele(txtAidatAra.Text);
                DaireleriListele(txtDaireAra.Text);
                AidatTemizle();
                MessageBox.Show("Aidat güncellendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAidatSil_Click(object sender, EventArgs e)
        {
            if (seciliAidatID == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz aidat kaydını seçiniz.");
                return;
            }

            if (MessageBox.Show("Seçili aidat kaydını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("DELETE FROM Aidat WHERE AidatID = @id", new NpgsqlParameter("@id", seciliAidatID.Value));
                AidatlariListele(txtAidatAra.Text);
                DaireleriListele(txtDaireAra.Text);
                AidatTemizle();
                MessageBox.Show("Aidat kaydı silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAidatlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvAidatlar.Rows[e.RowIndex];
            seciliAidatID = Convert.ToInt32(row.Cells["AidatID"].Value);
            cmbAidatDaire.SelectedValue = Convert.ToInt32(row.Cells["DaireID"].Value);
            txtDonem.Text = row.Cells["Dönem"].Value?.ToString() ?? "";
            txtAidatTutar.Text = row.Cells["Tutar (TL)"].Value?.ToString() ?? "";
            chkOdendi.Checked = row.Cells["Ödendi Mi"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["Ödendi Mi"].Value);
        }

        private void AidatTemizle()
        {
            seciliAidatID = null;
            txtDonem.Clear();
            txtAidatTutar.Clear();
            chkOdendi.Checked = false;
        }
    }
}
