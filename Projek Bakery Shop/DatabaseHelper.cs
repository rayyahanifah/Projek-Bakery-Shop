using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Projek_Bakery_Shop
{
    public enum ReportPeriod
    {
        Harian,
        Mingguan,
        Bulanan,
        Semua
    }

    public class DatabaseHelper
    {
        private static string connectionString = "Host=localhost;Port=5432;Database=lalouve;Username=postgres;Password=123";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }

        public class ProductData
        {
            public string IdProduk { get; set; }
            public string NamaProduk { get; set; }
            public decimal HargaJual { get; set; }
            public decimal HppProduk { get; set; }
            public int IdStokHarian { get; set; }
            public int StokSisa { get; set; }
            public int TotalStokSisa { get; set; }
            public byte[] DataGambar { get; set; }
            public string Deskripsi { get; set; }
        }

        public class CartItemDetail
        {
            public string IdProduk { get; set; }
            public string NamaProduk { get; set; }
            public decimal HargaJual { get; set; }
            public decimal HppProduk { get; set; }
            public int IdStokHarian { get; set; }
            public int Kuantitas { get; set; }
        }

        public struct TransactionSummary
        {
            public decimal Subtotal { get; set; }
            public decimal Pajak { get; set; }
            public decimal TotalBayar { get; set; }
        }

        public class TransactionHistoryData
        {
            public int IdTransaksi { get; set; }
            public DateTime Waktu { get; set; }
            public decimal TotalBayar { get; set; }
            public string MetodeBayar { get; set; }
            public string ItemSummary { get; set; }
        }

        public class ChartDataPoint
        {
            public string Label { get; set; }
            public decimal Value { get; set; }
        }

        // --- BAGIAN REPORT & CHART ---

        public static List<ChartDataPoint> GetRevenueTrendStats(ReportPeriod period, DateTime? startDate = null)
        {
            var list = new List<ChartDataPoint>();
            DateTime start = startDate ?? DateTime.Today;
            DateTime end = start.AddDays(1).AddSeconds(-1);

            if (period == ReportPeriod.Mingguan)
            {
                int diff = (7 + (start.DayOfWeek - DayOfWeek.Monday)) % 7;
                start = start.AddDays(-1 * diff).Date;
                end = start.AddDays(7).AddSeconds(-1);
            }
            else if (period == ReportPeriod.Bulanan)
            {
                start = new DateTime(start.Year, start.Month, 1);
                end = start.AddMonths(1).AddSeconds(-1);
            }

            string query = @"
                SELECT DATE(waktu_transaksi) as tgl, SUM(total_bayar) as omzet
                FROM transaksi
                WHERE waktu_transaksi BETWEEN @start AND @end
                GROUP BY DATE(waktu_transaksi)
                ORDER BY tgl ASC";

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("start", start);
                        cmd.Parameters.AddWithValue("end", end);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DateTime tgl = reader.GetDateTime(0);
                                list.Add(new ChartDataPoint
                                {
                                    Label = tgl.ToString("dd MMM"),
                                    Value = reader.GetDecimal(1)
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Chart Trend: " + ex.Message);
                }
            }
            return list;
        }

        public static List<ChartDataPoint> GetTopProductStats(ReportPeriod period, DateTime? startDate = null)
        {
            var list = new List<ChartDataPoint>();
            DateTime start = startDate ?? DateTime.Today;
            DateTime end = start.AddDays(1).AddSeconds(-1);

            if (period == ReportPeriod.Semua)
            {
                start = new DateTime(2000, 1, 1);
                end = DateTime.Now.AddDays(3650);
            }

            string query = @"
                SELECT 
                    p.nama_produk_lengkap, 
                    SUM(dt.jumlah_unit) as total_qty
                FROM detailtransaksi dt
                JOIN produk p ON dt.id_produk = p.id_produk
                JOIN transaksi t ON dt.id_transaksi = t.id_transaksi
                WHERE 
                    dt.jenis_transaksi = 'Terjual' 
                    AND t.waktu_transaksi BETWEEN @start AND @end
                GROUP BY p.nama_produk_lengkap
                ORDER BY total_qty DESC
                LIMIT 5";

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("start", start);
                    cmd.Parameters.AddWithValue("end", end);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ChartDataPoint
                            {
                                Label = reader.GetString(0),
                                Value = reader.GetDecimal(1)
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static List<TransactionHistoryData> GetTransactionHistory(ReportPeriod period, DateTime? startDate = null)
        {
            List<TransactionHistoryData> list = new List<TransactionHistoryData>();
            DateTime start = startDate ?? DateTime.Today;
            DateTime end = start.AddDays(1).AddSeconds(-1);

            if (period == ReportPeriod.Mingguan)
            {
                int diff = (7 + (start.DayOfWeek - DayOfWeek.Monday)) % 7;
                start = start.AddDays(-1 * diff).Date;
                end = start.AddDays(7).AddSeconds(-1);
            }
            else if (period == ReportPeriod.Bulanan)
            {
                start = new DateTime(start.Year, start.Month, 1);
                end = start.AddMonths(1).AddSeconds(-1);
            }
            else if (period == ReportPeriod.Harian && startDate.HasValue)
            {
                start = startDate.Value.Date;
                end = start.AddDays(1).AddSeconds(-1);
            }
            else if (period == ReportPeriod.Semua)
            {
                start = new DateTime(2000, 1, 1);
                end = DateTime.Now.AddDays(1);
            }

            string query = @"
                SELECT 
                    t.id_transaksi, 
                    t.waktu_transaksi, 
                    t.total_bayar, 
                    t.metode_bayar,
                    STRING_AGG(CONCAT(dt.jumlah_unit, 'x ', p.nama_produk_lengkap), E'\n') AS item_summary
                FROM transaksi t
                JOIN detailtransaksi dt ON t.id_transaksi = dt.id_transaksi
                JOIN produk p ON dt.id_produk = p.id_produk
                WHERE 
                    t.waktu_transaksi BETWEEN @start AND @end
                    AND dt.jenis_transaksi = 'Terjual'
                GROUP BY t.id_transaksi, t.waktu_transaksi, t.total_bayar, t.metode_bayar
                ORDER BY t.waktu_transaksi DESC";

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@start", start);
                        cmd.Parameters.AddWithValue("@end", end);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new TransactionHistoryData
                                {
                                    IdTransaksi = Convert.ToInt32(reader["id_transaksi"]),
                                    Waktu = Convert.ToDateTime(reader["waktu_transaksi"]),
                                    TotalBayar = Convert.ToDecimal(reader["total_bayar"]),
                                    MetodeBayar = reader["metode_bayar"].ToString(),
                                    ItemSummary = reader["item_summary"].ToString()
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error ambil history: " + ex.Message);
                }
            }
            return list;
        }

        public struct PeriodicReportSummary
        {
            public DateTime PeriodeAwal { get; set; }
            public DateTime PeriodeAkhir { get; set; }
            public decimal TotalRevenue { get; set; }
            public decimal TotalCostSold { get; set; }
            public decimal TotalCostExpired { get; set; }
            public decimal TotalTaxPPN { get; set; }
            public decimal TotalCompanyTax { get; set; }
            public decimal NetProfit { get; set; }
        }

        public static PeriodicReportSummary GetPeriodicReport(ReportPeriod period, DateTime? startDate = null, DateTime? endDate = null)
        {
            DateTime start = startDate ?? DateTime.Today;
            DateTime end = start.AddDays(1).AddSeconds(-1);

            if (period == ReportPeriod.Mingguan)
            {
                int diff = (7 + (start.DayOfWeek - DayOfWeek.Monday)) % 7;
                start = start.AddDays(-1 * diff).Date;
                end = start.AddDays(7).AddSeconds(-1);
            }
            else if (period == ReportPeriod.Bulanan)
            {
                start = new DateTime(start.Year, start.Month, 1);
                end = start.AddMonths(1).AddSeconds(-1);
            }
            else if (period == ReportPeriod.Semua)
            {
                start = new DateTime(2000, 1, 1);
                end = DateTime.Now.AddDays(3650);
            }

            string query = @"
            WITH FilteredDetails AS (
                SELECT 
                    dt.jenis_transaksi, 
                    dt.jumlah_unit, 
                    dt.harga_satuan_saat_jual, 
                    dt.hpp_satuan_saat_jual
                FROM 
                    detailtransaksi dt
                LEFT JOIN 
                    transaksi t ON dt.id_transaksi = t.id_transaksi
                WHERE 
                    (dt.id_transaksi IS NOT NULL AND t.waktu_transaksi BETWEEN @startDate AND @endDate) 
                OR
                    (dt.id_transaksi IS NULL AND dt.waktu_pencatatan BETWEEN @startDate AND @endDate)
            )
            SELECT 
                SUM(CASE WHEN jenis_transaksi = 'Terjual' THEN (jumlah_unit * harga_satuan_saat_jual) * 1.12 ELSE 0 END) AS TotalRevenue,
                SUM(CASE WHEN jenis_transaksi = 'Terjual' THEN jumlah_unit * hpp_satuan_saat_jual ELSE 0 END) AS TotalCostSold,
                SUM(CASE WHEN jenis_transaksi = 'Basi' THEN jumlah_unit * hpp_satuan_saat_jual ELSE 0 END) AS TotalCostExpired
            FROM 
                FilteredDetails;";

            PeriodicReportSummary summary = new PeriodicReportSummary
            {
                PeriodeAwal = start,
                PeriodeAkhir = end
            };

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@startDate", start);
                        cmd.Parameters.AddWithValue("@endDate", end);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                summary.TotalRevenue = reader.IsDBNull(0) ? 0m : reader.GetDecimal(0);
                                summary.TotalCostSold = reader.IsDBNull(1) ? 0m : reader.GetDecimal(1);
                                summary.TotalCostExpired = reader.IsDBNull(2) ? 0m : reader.GetDecimal(2);
                            }
                        }
                    }

                    decimal revenueBersih = summary.TotalRevenue / 1.11m;
                    summary.TotalTaxPPN = summary.TotalRevenue - revenueBersih;
                    summary.TotalCompanyTax = revenueBersih * 0.005m;

                    summary.NetProfit = summary.TotalRevenue
                    - summary.TotalCostSold
                    - summary.TotalCostExpired
                    - summary.TotalTaxPPN
                    - summary.TotalCompanyTax;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error GetPeriodicReport: " + ex.Message);
                    throw new Exception("Gagal menghitung laporan: " + ex.Message);
                }
            }
            return summary;
        }

        // --- BAGIAN STOK & TRANSAKSI ---

        public static List<ProductData> GetAvailableProducts()
        {
            List<ProductData> products = new List<ProductData>();
            using (NpgsqlConnection conn = GetConnection())
            {
                string sql = @"
                    SELECT 
                        p.id_produk, 
                        p.nama_produk_lengkap, 
                        p.harga_jual, 
                        p.hpp_produk,
                        p.gambar,
                        p.deskripsi,
                        SUM(sh.stok_sisa_akhir) AS total_stok_sisa 
                    FROM 
                        produk p
                    JOIN 
                        stokharian sh ON p.id_produk = sh.id_produk
                    WHERE 
                        sh.stok_sisa_akhir > 0 
                        AND sh.status_hari = 'Aktif'
                        AND sh.tanggal = CURRENT_DATE 
                    GROUP BY 
                        p.id_produk, p.nama_produk_lengkap, p.harga_jual, p.hpp_produk, p.gambar, p.deskripsi
                    ORDER BY
                        p.id_produk;";

                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);

                try
                {
                    conn.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductData item = new ProductData();
                            item.IdProduk = reader["id_produk"].ToString();
                            item.NamaProduk = reader["nama_produk_lengkap"].ToString();
                            item.HargaJual = Convert.ToDecimal(reader["harga_jual"]);
                            item.HppProduk = Convert.ToDecimal(reader["hpp_produk"]);
                            item.TotalStokSisa = Convert.ToInt32(reader["total_stok_sisa"]);

                            if (reader["deskripsi"] != DBNull.Value)
                                item.Deskripsi = reader["deskripsi"].ToString();
                            else
                                item.Deskripsi = "";

                            if (reader["gambar"] != DBNull.Value)
                                item.DataGambar = (byte[])reader["gambar"];

                            products.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error GetAvailableProducts: " + ex.Message);
                }
            }
            return products;
        }

        public static ProductData GetProductDetailsById(string idProduk)
        {
            ProductData product = null;
            string query = @"
                    SELECT 
                        p.id_produk, 
                        p.nama_produk_lengkap, 
                        p.harga_jual, 
                        p.hpp_produk,
                        COALESCE(SUM(sh.stok_sisa_akhir), 0) AS total_stok_sisa
                    FROM produk p
                    LEFT JOIN stokharian sh ON p.id_produk = sh.id_produk 
                        AND sh.stok_sisa_akhir > 0 
                        AND sh.status_hari = 'Aktif'
                        AND sh.tanggal = CURRENT_DATE
                    WHERE p.id_produk = @id_produk
                    GROUP BY p.id_produk, p.nama_produk_lengkap, p.harga_jual, p.hpp_produk;";

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("id_produk", idProduk);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                product = new ProductData
                                {
                                    IdProduk = reader["id_produk"].ToString(),
                                    NamaProduk = reader["nama_produk_lengkap"].ToString(),
                                    HargaJual = Convert.ToDecimal(reader["harga_jual"]),
                                    HppProduk = Convert.ToDecimal(reader["hpp_produk"]),
                                    TotalStokSisa = Convert.ToInt32(reader["total_stok_sisa"]),
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error GetProductDetailsById: " + ex.Message);
                }
            }
            return product;
        }

        public static int SaveTransaction(List<CartItemDetail> items, TransactionSummary summary, string paymentMethod)
        {
            if (items == null || items.Count == 0) return -1;

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string insertTransaksiQuery = @"
                        INSERT INTO transaksi (waktu_transaksi, total_subtotal, pajak_persen_transaksi, total_pajak, total_bayar, metode_bayar) 
                        VALUES (NOW(), @subtotal, @pajak_persen, @total_pajak, @total_bayar, @metode_bayar) 
                        RETURNING id_transaksi;";

                        int idTransaksi = 0;
                        using (var cmd = new NpgsqlCommand(insertTransaksiQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("subtotal", summary.Subtotal);
                            cmd.Parameters.AddWithValue("pajak_persen", 0.12m);
                            cmd.Parameters.AddWithValue("total_pajak", summary.Pajak);
                            cmd.Parameters.AddWithValue("total_bayar", summary.TotalBayar);
                            cmd.Parameters.AddWithValue("metode_bayar", paymentMethod);

                            idTransaksi = (int)cmd.ExecuteScalar();
                        }

                        string getAvailableStocksQuery = @"
                        SELECT id_stok_harian, stok_sisa_akhir 
                        FROM stokharian 
                        WHERE id_produk = @id_produk AND stok_sisa_akhir > 0 
                        ORDER BY id_stok_harian 
                        FOR UPDATE;";

                        string insertDetailQuery = @"
                        INSERT INTO detailtransaksi (id_transaksi, id_produk, id_stok_harian, jumlah_unit, harga_satuan_saat_jual, hpp_satuan_saat_jual, jenis_transaksi) 
                        VALUES (@id_transaksi, @id_produk, @id_stok_harian, @jumlah, @harga, @hpp, 'Terjual');";

                        string updateStokQuery = @" 
                        UPDATE stokharian 
                        SET stok_terjual = stok_terjual + @qty
                        WHERE id_stok_harian = @id_stok_harian;";

                        foreach (var item in items)
                        {
                            int kuantitasSisa = item.Kuantitas;

                            DataTable dtStok = new DataTable();
                            using (var cmdStocks = new NpgsqlCommand(getAvailableStocksQuery, conn, transaction))
                            {
                                cmdStocks.Parameters.AddWithValue("id_produk", item.IdProduk);
                                using (var reader = cmdStocks.ExecuteReader())
                                {
                                    dtStok.Load(reader);
                                }
                            }

                            foreach (DataRow row in dtStok.Rows)
                            {
                                if (kuantitasSisa <= 0) break;

                                int idStokHarian = Convert.ToInt32(row["id_stok_harian"]);
                                int stokSisaUnit = Convert.ToInt32(row["stok_sisa_akhir"]);
                                int qtyToTake = Math.Min(kuantitasSisa, stokSisaUnit);

                                using (var cmdDetail = new NpgsqlCommand(insertDetailQuery, conn, transaction))
                                {
                                    cmdDetail.Parameters.AddWithValue("id_transaksi", idTransaksi);
                                    cmdDetail.Parameters.AddWithValue("id_produk", item.IdProduk);
                                    cmdDetail.Parameters.AddWithValue("id_stok_harian", idStokHarian);
                                    cmdDetail.Parameters.AddWithValue("jumlah", qtyToTake);
                                    cmdDetail.Parameters.AddWithValue("harga", item.HargaJual);
                                    cmdDetail.Parameters.AddWithValue("hpp", item.HppProduk);
                                    cmdDetail.ExecuteNonQuery();
                                }

                                using (var cmdStok = new NpgsqlCommand(updateStokQuery, conn, transaction))
                                {
                                    cmdStok.Parameters.AddWithValue("qty", qtyToTake);
                                    cmdStok.Parameters.AddWithValue("id_stok_harian", idStokHarian);
                                    int affectedRows = cmdStok.ExecuteNonQuery();

                                    if (affectedRows == 0)
                                    {
                                        throw new Exception($"Gagal memperbarui stok harian ID {idStokHarian}. Data tidak ditemukan setelah lock.");
                                    }
                                }

                                kuantitasSisa -= qtyToTake;
                            }

                            if (kuantitasSisa > 0)
                            {
                                throw new Exception($"Gagal alokasi stok untuk {item.NamaProduk}. Stok tidak mencukupi saat proses bayar. Kurang {kuantitasSisa} unit.");
                            }
                        }

                        transaction.Commit();
                        return idTransaksi;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("Error SaveTransaction: " + ex.Message);
                        throw new Exception("Transaksi Gagal Disimpan karena masalah Stok/Database: " + ex.Message);
                    }
                }
            }
        }

        // --- BAGIAN BASI (EXPIRED) ---

        public static void ProcessExpiredStocks()
        {
            string updateStokSelesaiQuery = @"
            WITH rows_to_update AS (
                SELECT id_stok_harian, stok_sisa_akhir, sh.id_produk, hpp_produk
                FROM stokharian sh
                JOIN produk p ON sh.id_produk = p.id_produk
                WHERE tanggal < CURRENT_DATE AND status_hari = 'Aktif' AND stok_sisa_akhir > 0
            )
            UPDATE stokharian sh_base
            SET status_hari = 'Selesai',
                stok_terjual = sh_base.stok_terjual + rtu.stok_sisa_akhir
            FROM rows_to_update rtu
            WHERE sh_base.id_stok_harian = rtu.id_stok_harian
            RETURNING rtu.id_stok_harian, rtu.id_produk, rtu.stok_sisa_akhir AS qty_basi, rtu.hpp_produk;";

            string insertDetailBasiQuery = @"
            INSERT INTO detailtransaksi (id_transaksi, id_produk, id_stok_harian, jumlah_unit, harga_satuan_saat_jual, hpp_satuan_saat_jual, jenis_transaksi)
            VALUES (NULL, @id_produk, @id_stok_harian, @jumlah, 0.00, @hpp, 'Basi');";

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    using (var transaction = conn.BeginTransaction())
                    {
                        NpgsqlCommand cmdUpdateFinal = new NpgsqlCommand(updateStokSelesaiQuery, conn, transaction);
                        DataTable dtBasi = new DataTable();
                        using (var reader = cmdUpdateFinal.ExecuteReader())
                        {
                            dtBasi.Load(reader);
                        }

                        foreach (DataRow row in dtBasi.Rows)
                        {
                            int idStokHarian = Convert.ToInt32(row["id_stok_harian"]);
                            string idProduk = row["id_produk"].ToString();
                            int qtyBasi = Convert.ToInt32(row["qty_basi"]);
                            decimal hppProduk = Convert.ToDecimal(row["hpp_produk"]);

                            using (var cmdInsert = new NpgsqlCommand(insertDetailBasiQuery, conn, transaction))
                            {
                                cmdInsert.Parameters.AddWithValue("id_produk", idProduk);
                                cmdInsert.Parameters.AddWithValue("id_stok_harian", idStokHarian);
                                cmdInsert.Parameters.AddWithValue("jumlah", qtyBasi);
                                cmdInsert.Parameters.AddWithValue("hpp", hppProduk);
                                cmdInsert.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("DETAIL ERROR BASI (FINAL): " + ex.Message);
                    throw new Exception("Gagal memproses stok basi: " + ex.Message);
                }
            }
        }

        public static void ProcessEndOfDayBasi()
        {
            string selectActiveStocksQuery = @"
            SELECT id_stok_harian, sh.id_produk, stok_sisa_akhir, hpp_produk
            FROM stokharian sh
            JOIN produk p ON sh.id_produk = p.id_produk
            WHERE status_hari = 'Aktif' AND stok_sisa_akhir > 0
            FOR UPDATE;";

            string insertDetailBasiQuery = @"
            INSERT INTO detailtransaksi (id_transaksi, id_produk, id_stok_harian, jumlah_unit, harga_satuan_saat_jual, hpp_satuan_saat_jual, jenis_transaksi)
            VALUES (NULL, @id_produk, @id_stok_harian, @jumlah, 0.00, @hpp, 'Basi');";

            string updateStokSelesaiQuery = @"
            UPDATE stokharian
            SET status_hari = 'Selesai',
                stok_terjual = stok_terjual + @qty_basi
            WHERE id_stok_harian = @id_stok_harian;";

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        DataTable dtExpired = new DataTable();
                        using (var cmdSelect = new NpgsqlCommand(selectActiveStocksQuery, conn, transaction))
                        {
                            using (var reader = cmdSelect.ExecuteReader())
                            {
                                dtExpired.Load(reader);
                            }
                        }

                        if (dtExpired.Rows.Count == 0)
                        {
                            transaction.Commit();
                            return;
                        }

                        foreach (DataRow row in dtExpired.Rows)
                        {
                            int idStokHarian = Convert.ToInt32(row["id_stok_harian"]);
                            string idProduk = row["id_produk"].ToString();
                            int qtyBasi = Convert.ToInt32(row["stok_sisa_akhir"]);
                            decimal hppProduk = Convert.ToDecimal(row["hpp_produk"]);

                            using (var cmdInsert = new NpgsqlCommand(insertDetailBasiQuery, conn, transaction))
                            {
                                cmdInsert.Parameters.AddWithValue("id_produk", idProduk);
                                cmdInsert.Parameters.AddWithValue("id_stok_harian", idStokHarian);
                                cmdInsert.Parameters.AddWithValue("jumlah", qtyBasi);
                                cmdInsert.Parameters.AddWithValue("hpp", hppProduk);
                                cmdInsert.ExecuteNonQuery();
                            }

                            using (var cmdUpdate = new NpgsqlCommand(updateStokSelesaiQuery, conn, transaction))
                            {
                                cmdUpdate.Parameters.AddWithValue("qty_basi", qtyBasi);
                                cmdUpdate.Parameters.AddWithValue("id_stok_harian", idStokHarian);
                                cmdUpdate.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("DETAIL ERROR EOD BASI: " + ex.Message);
                        throw new Exception("Proses Akhiri Hari Gagal Disimpan: " + ex.Message);
                    }
                }
            }
        }

        // --- BAGIAN MANAJEMEN PRODUK (INSERT, UPDATE, READ) ---

        public static void TambahProdukBaru(string id, string nama, decimal harga, decimal hpp, string deskripsi, byte[] gambar)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = @"
            INSERT INTO produk (id_produk, nama_produk_lengkap, harga_jual, hpp_produk, deskripsi, gambar)
            VALUES (@id, @nama, @harga, @hpp, @deskripsi, @gambar)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.Parameters.AddWithValue("nama", nama);
                    cmd.Parameters.AddWithValue("harga", harga);
                    cmd.Parameters.AddWithValue("hpp", hpp);
                    cmd.Parameters.AddWithValue("deskripsi", string.IsNullOrEmpty(deskripsi) ? (object)DBNull.Value : deskripsi);
                    cmd.Parameters.AddWithValue("gambar", gambar == null ? (object)DBNull.Value : gambar);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateProduk(string id, string nama, decimal harga, decimal hpp, string deskripsi, byte[] gambar)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "UPDATE produk SET nama_produk_lengkap=@nama, harga_jual=@harga, hpp_produk=@hpp, deskripsi=@desk, gambar=@img WHERE id_produk=@id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.Parameters.AddWithValue("nama", nama);
                    cmd.Parameters.AddWithValue("harga", harga);
                    cmd.Parameters.AddWithValue("hpp", hpp);
                    cmd.Parameters.AddWithValue("desk", string.IsNullOrEmpty(deskripsi) ? (object)DBNull.Value : deskripsi);

                    if (gambar == null)
                        cmd.Parameters.AddWithValue("img", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("img", gambar);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static ProductData GetProductById(string id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM produk WHERE id_produk = @id";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ProductData
                            {
                                IdProduk = reader["id_produk"].ToString(),
                                NamaProduk = reader["nama_produk_lengkap"].ToString(),
                                HargaJual = Convert.ToDecimal(reader["harga_jual"]),
                                HppProduk = Convert.ToDecimal(reader["hpp_produk"]),
                                Deskripsi = reader["deskripsi"] == DBNull.Value ? "" : reader["deskripsi"].ToString(),
                                DataGambar = reader["gambar"] == DBNull.Value ? null : (byte[])reader["gambar"]
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static DataTable GetAllProdukTable()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT id_produk, nama_produk_lengkap, harga_jual, hpp_produk, deskripsi, gambar FROM produk ORDER BY id_produk ASC";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}