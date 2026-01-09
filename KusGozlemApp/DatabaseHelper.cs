
using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace KusGozlemApp
{
    public class DatabaseHelper
    {
        private static string dbPath = "veritabani.db";
        private static string connectionString = $"Data Source={dbPath};Version=3;";


        public DatabaseHelper()
        {
            if (!File.Exists(dbPath))
                SQLiteConnection.CreateFile(dbPath);

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS KusTurleri (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                Ad TEXT,
                                LatinceAd TEXT,
                                YasamAlani TEXT,
                                GocDurumu TEXT,
                                Aciklama TEXT,
                                FotografYolu TEXT,
                                SesYolu TEXT)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetAllKuslar()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM KusTurleri";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public void AddKus(string ad, string latinceAd, string yasamAlani, string gocDurumu, string aciklama, string fotografYolu, string sesYolu)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO KusTurleri (Ad, LatinceAd, YasamAlani, GocDurumu, Aciklama, FotografYolu, SesYolu) " +
                               "VALUES (@Ad, @LatinceAd, @YasamAlani, @GocDurumu, @Aciklama, @FotografYolu, @SesYolu)";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@Ad", ad);
                cmd.Parameters.AddWithValue("@LatinceAd", latinceAd);
                cmd.Parameters.AddWithValue("@YasamAlani", yasamAlani);
                cmd.Parameters.AddWithValue("@GocDurumu", gocDurumu);
                cmd.Parameters.AddWithValue("@Aciklama", aciklama);
                cmd.Parameters.AddWithValue("@FotografYolu", fotografYolu);
                cmd.Parameters.AddWithValue("@SesYolu", string.IsNullOrWhiteSpace(sesYolu) ? "" : sesYolu);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteKus(int id)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM KusTurleri WHERE Id = @Id";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
