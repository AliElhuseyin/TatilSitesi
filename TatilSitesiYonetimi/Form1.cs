/****************************************************************************
* SAKARYA ÜNİVERSİTESİ
* BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
* BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
* BSM 211 VERİTABANI YÖNETİM SİSTEMLERİ
* 2026-2027 GÜZ DÖNEMİ
*
* ÖDEV NUMARASI: PROJE ÇALIŞMASI
* ÖĞRENCİ ADI: Ali Elhüseyin
* ÖĞRENCİ NUMARASI: B201210555
* DERSİN ALINDIĞI GRUP: 1A
****************************************************************************/

using System;
using System.Windows.Forms;

namespace TatilSitesiYonetimi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDaireAidat_Click(object sender, EventArgs e)
        {
            using (var form = new DaireAidatForm())
            {
                form.ShowDialog();
            }
        }

        private void btnMekan_Click(object sender, EventArgs e)
        {
            using (var mekanForm = new MekanForm())
            {
                mekanForm.ShowDialog();
            }
        }

        private void btnOturan_Click(object sender, EventArgs e)
        {
            using (var oturanForm = new OturanForm())
            {
                oturanForm.ShowDialog();
            }
        }

        private void btnOdeme_Click(object sender, EventArgs e)
        {
            using (var odemeForm = new OdemeForm())
            {
                odemeForm.ShowDialog();
            }
        }

        private void btnHavuz_Click(object sender, EventArgs e)
        {
            using (var havuzForm = new HavuzForm())
            {
                havuzForm.ShowDialog();
            }
        }

        private void btnFitness_Click(object sender, EventArgs e)
        {
            using (var fitnessForm = new FitnessForm())
            {
                fitnessForm.ShowDialog();
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
