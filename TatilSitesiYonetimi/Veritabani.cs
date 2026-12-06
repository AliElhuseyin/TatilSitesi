using System;
using System.Data;
using Npgsql;

namespace TatilSitesiYonetimi
{
    public static class Veritabani
    {
        // PostgreSQL bağlantı dizesi
        public static string BaglantiCumlesi = "Server=localhost;Port=5432;Database=tatil_sitesi_db;User Id=postgres;Password=147258;";

        // Bağlantıyı açıp döndüren metot
        public static NpgsqlConnection BaglantiAl()
        {
            var baglanti = new NpgsqlConnection(BaglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }

        // Parametreli SELECT sorgusu çalıştırıp DataTable döndürür
        public static DataTable Listele(string sqlQuery, params NpgsqlParameter[] parametreler)
        {
            using (var baglanti = BaglantiAl())
            using (var komut = new NpgsqlCommand(sqlQuery, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                using (var adaptor = new NpgsqlDataAdapter(komut))
                {
                    DataTable dt = new DataTable();
                    adaptor.Fill(dt);
                    return dt;
                }
            }
        }

        // Parametreli INSERT, UPDATE, DELETE işlemleri
        public static int KomutCalistir(string sqlQuery, params NpgsqlParameter[] parametreler)
        {
            using (var baglanti = BaglantiAl())
            using (var komut = new NpgsqlCommand(sqlQuery, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }
                return komut.ExecuteNonQuery();
            }
        }

        // Tek değer döndüren sorgular ve PostgreSQL fonksiyon (saklı yordam) çağrıları için
        public static object SkalerCalistir(string sqlQuery, params NpgsqlParameter[] parametreler)
        {
            using (var baglanti = BaglantiAl())
            using (var komut = new NpgsqlCommand(sqlQuery, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }
                return komut.ExecuteScalar();
            }
        }
    }
}
