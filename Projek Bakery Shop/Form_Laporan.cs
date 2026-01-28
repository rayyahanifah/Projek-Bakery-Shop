using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Projek_Bakery_Shop.DatabaseHelper;
using System.IO;

namespace Projek_Bakery_Shop
{
    public partial class Form_Laporan : Form
    {
        public Form_Laporan()
        {
            InitializeComponent();
            InitializeFilter();
            lbGreet.Text = "Halo, " + (string.IsNullOrEmpty(Form_Login.namaKasir) ? "Admin" : Form_Login.namaKasir);
        }

        private void lbDsh_Click(object sender, EventArgs e)
        {
            Form1 dsb = new Form1();
            dsb.Show();
            this.Hide();
        }

        private void lbTrans_Click(object sender, EventArgs e)
        {
            Form_Transaksi menu = new Form_Transaksi();
            menu.Show();
            this.Hide();
        }

        private void lbDatMas_Click(object sender, EventArgs e)
        {
            Form_Stok stok = new Form_Stok();
            stok.Show();
            this.Hide();
        }

        private void lbLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form_Login login = new Form_Login();
            login.Show();
        }

        private void InitializeFilter()
        {
            cmbFilterPeriod.Items.Clear();
            cmbFilterPeriod.Items.Add(ReportPeriod.Harian);
            cmbFilterPeriod.Items.Add(ReportPeriod.Mingguan);
            cmbFilterPeriod.Items.Add(ReportPeriod.Bulanan);
            cmbFilterPeriod.Items.Add(ReportPeriod.Semua);
            cmbFilterPeriod.SelectedIndex = 0;

            if (dtpDateSelector != null)
            {
                dtpDateSelector.Visible = true;
            }

            LoadReportData();
        }

        public void cmbFilterPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReportPeriod selectedPeriod = (ReportPeriod)cmbFilterPeriod.SelectedItem;

            if (dtpDateSelector != null)
            {
                if (selectedPeriod == ReportPeriod.Semua)
                {
                    dtpDateSelector.Visible = false;
                }
                else
                {
                    dtpDateSelector.Visible = true;
                    dtpDateSelector.Format = DateTimePickerFormat.Custom;

                    if (selectedPeriod == ReportPeriod.Bulanan)
                    {
                        dtpDateSelector.CustomFormat = "MMMM yyyy";
                    }
                    else
                    {
                        dtpDateSelector.CustomFormat = "dd MMMM yyyy";
                    }
                }
            }

            LoadReportData();
        }

        public void dtpDateSelector_ValueChanged(object sender, EventArgs e)
        {
            if ((ReportPeriod)cmbFilterPeriod.SelectedItem != ReportPeriod.Semua)
            {
                LoadReportData();
            }
        }

        private void LoadReportData()
        {
            try
            {
                if (cmbFilterPeriod.SelectedItem == null) return;

                ReportPeriod selectedPeriod = (ReportPeriod)cmbFilterPeriod.SelectedItem;
                DateTime? specificDate = null;

                if (selectedPeriod != ReportPeriod.Semua)
                {
                    if (dtpDateSelector != null)
                        specificDate = dtpDateSelector.Value.Date;
                    else
                        specificDate = DateTime.Today;
                }

                PeriodicReportSummary summary = DatabaseHelper.GetPeriodicReport(selectedPeriod, specificDate);

                decimal pemasukanKotor = summary.TotalRevenue;
                decimal bebanHPP = summary.TotalCostSold;
                decimal kerugianBasi = summary.TotalCostExpired;

                decimal pajakTransaksi = pemasukanKotor * 0.11m;
                decimal pajakPerusahaan = pemasukanKotor * 0.005m;

                decimal labaKotor = pemasukanKotor - bebanHPP;
                decimal labaAkhir = pemasukanKotor - bebanHPP - kerugianBasi - pajakTransaksi - pajakPerusahaan;

                lblPemasukanNominal.Text = pemasukanKotor.ToString("N0");
                lblBebanNominal.Text = bebanHPP.ToString("N0");
                lblKerugianNominal.Text = kerugianBasi.ToString("N0");

                lblLabaNominal.Text = labaKotor.ToString("N0");

                lblPajakTransaksiNominal.Text = pajakTransaksi.ToString("N0");
                lblPajakPerusahaanNominal.Text = pajakPerusahaan.ToString("N0");

                lblLabaAkhirNominal.Text = labaAkhir.ToString("N0");

                if (labaAkhir < 0)
                    lblLabaAkhirNominal.ForeColor = Color.Red;
                else
                    lblLabaAkhirNominal.ForeColor = Color.Black;

                flpLaporan.Controls.Clear();
                flpLaporan.AutoScroll = true;

                List<TransactionHistoryData> history = DatabaseHelper.GetTransactionHistory(selectedPeriod, specificDate);

                if (history != null && history.Count > 0)
                {
                    foreach (var item in history)
                    {
                        TransactionCard card = new TransactionCard();
                        card.SetTransactionData(item.IdTransaksi, item.Waktu, item.ItemSummary, item.TotalBayar, item.MetodeBayar);
                        flpLaporan.Controls.Add(card);
                    }
                }
                else
                {
                    Label lblKosong = new Label();
                    lblKosong.Text = "Tidak ada transaksi pada periode ini.";
                    lblKosong.AutoSize = true;
                    lblKosong.ForeColor = Color.Gray;
                    lblKosong.Font = new Font("Segoe UI", 12, FontStyle.Italic);
                    lblKosong.Margin = new Padding(20);
                    flpLaporan.Controls.Add(lblKosong);
                }

                UpdateChart(selectedPeriod, specificDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat laporan: " + ex.Message);
            }
        }

        private void UpdateChart(ReportPeriod selectedPeriod, DateTime? specificDate)
        {
            chartLaporan.Series.Clear();
            chartLaporan.Titles.Clear();

            var series = chartLaporan.Series.Add("Data");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series.IsValueShownAsLabel = true;

            List<ChartDataPoint> data = new List<ChartDataPoint>();
            string chartTitle = "";

            if (selectedPeriod == ReportPeriod.Harian || selectedPeriod == ReportPeriod.Semua)
            {
                data = DatabaseHelper.GetTopProductStats(selectedPeriod, specificDate);
                chartTitle = "Top 5 Produk Terlaris";
                chartLaporan.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
                series.Name = "Unit Terjual";
            }
            else
            {
                data = DatabaseHelper.GetRevenueTrendStats(selectedPeriod, specificDate);
                chartTitle = "Trend Penjualan (Omzet)";
                chartLaporan.ChartAreas[0].AxisY.LabelStyle.Format = "C0";
                series.Name = "Total Omzet";
                chartLaporan.ChartAreas[0].AxisX.Interval = 1;
            }

            chartLaporan.Titles.Add(chartTitle);

            foreach (var item in data)
            {
                series.Points.AddXY(item.Label, item.Value);
            }

            chartLaporan.ChartAreas[0].AxisX.MajorGrid.LineWidth = 0;
            chartLaporan.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFilterPeriod.SelectedItem == null)
                {
                    MessageBox.Show("Pilih periode laporan dulu!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ReportPeriod selectedPeriod = (ReportPeriod)cmbFilterPeriod.SelectedItem;
                DateTime? specificDate = null;

                if (selectedPeriod != ReportPeriod.Semua)
                {
                    if (dtpDateSelector != null)
                        specificDate = dtpDateSelector.Value.Date;
                    else
                        specificDate = DateTime.Today;
                }

                PeriodicReportSummary summary = DatabaseHelper.GetPeriodicReport(selectedPeriod, specificDate);
                List<TransactionHistoryData> history = DatabaseHelper.GetTransactionHistory(selectedPeriod, specificDate);

                decimal pemasukan = summary.TotalRevenue;
                decimal bebanHPP = summary.TotalCostSold;
                decimal kerugian = summary.TotalCostExpired;
                decimal pajakTrx = pemasukan * 0.11m;
                decimal pajakPerusahaan = pemasukan * 0.005m;
                decimal labaKotor = pemasukan - bebanHPP;
                decimal labaAkhir = pemasukan - bebanHPP - kerugian - pajakTrx - pajakPerusahaan;

                StringBuilder csv = new StringBuilder();

                csv.AppendLine("LAPORAN LENGKAP LALOUVE BAKERY");
                csv.AppendLine($"Periode:;{selectedPeriod}");
                csv.AppendLine($"Dicetak Tanggal:;{DateTime.Now:dd-MM-yyyy HH:mm}");
                csv.AppendLine();

                csv.AppendLine("1. RINGKASAN KEUANGAN");
                csv.AppendLine($"Total Pemasukan (Kotor);Rp {pemasukan:N0}");
                csv.AppendLine($"Total Beban HPP (Terjual);Rp {bebanHPP:N0}");
                csv.AppendLine($"Kerugian (Basi);Rp {kerugian:N0}");
                csv.AppendLine($"Laba Kotor;Rp {labaKotor:N0}");
                csv.AppendLine($";");
                csv.AppendLine($"Pajak Transaksi (11%);Rp {pajakTrx:N0}");
                csv.AppendLine($"Pajak Perusahaan (0.5%);Rp {pajakPerusahaan:N0}");
                csv.AppendLine($";");
                csv.AppendLine($"LABA BERSIH AKHIR;Rp {labaAkhir:N0}");
                csv.AppendLine();
                csv.AppendLine();

                csv.AppendLine("2. DETAIL RIWAYAT TRANSAKSI");
                csv.AppendLine("ID Transaksi;Waktu;Metode;Items;Total Bayar");

                if (history != null && history.Count > 0)
                {
                    foreach (var item in history)
                    {
                        string cleanItems = item.ItemSummary.Replace("\n", " | ").Replace("\r", "");
                        csv.AppendLine($"{item.IdTransaksi};{item.Waktu:dd-MM HH:mm};{item.MetodeBayar};{cleanItems};{item.TotalBayar:N0}");
                    }
                }
                else
                {
                    csv.AppendLine("Tidak ada transaksi.;;;;");
                }

                csv.AppendLine();
                csv.AppendLine();
                csv.AppendLine("=========================================================================");
                csv.AppendLine();

                csv.AppendLine("3. LAMPIRAN: ANALISA KOMPOSISI HPP PRODUK");
                csv.AppendLine("Nama Produk;HPP Sistem;Rincian Bahan Baku & Biaya Produksi");

                csv.AppendLine("Classic Bagel;12600;Tepung Komachi 250gr (Rp 5.000) + Butter 20gr (Rp 3.000) + Telur 1 butir (Rp 2.000) + Gula & Ragi (Rp 1.600) + Susu (Rp 1.000)");
                csv.AppendLine("French Baguette;14000;Tepung Cakra 300gr (Rp 6.000) + Air Es (Rp 500) + Garam & Ragi (Rp 1.500) + Listrik Oven (Rp 6.000)");
                csv.AppendLine("Glazed Cinnamon Roll;17500;Tepung 200gr (Rp 4.000) + Bubuk Kayu Manis (Rp 5.000) + Gula Palem (Rp 3.000) + Cream Cheese Glaze (Rp 5.500)");
                csv.AppendLine("Berry Danish Delight;18900;Adonan Danish Pastry (Rp 8.000) + Selai Berry Asli (Rp 6.000) + Buah Segar (Rp 4.900)");
                csv.AppendLine("Paris Butter Croissant;15400;Butter Sheet Perancis (Rp 10.000) + Tepung Protein Tinggi (Rp 3.000) + Proses Laminasi (Rp 2.400)");
                csv.AppendLine("Rustic Sourdough;19600;Tepung Gandum Utuh (Rp 12.000) + Starter Alami (Rp 5.000) + Garam Laut (Rp 600) + Proses Fermentasi 24 Jam (Rp 2.000)");
                csv.AppendLine("Midnight Choco Pie;21000;Dark Chocolate 70% (Rp 12.000) + Crust Pie Coklat (Rp 5.000) + Heavy Cream (Rp 4.000)");
                csv.AppendLine("Oreo Cream Pie;22400;Biskuit Oreo Hancur (Rp 8.000) + Cream Cheese (Rp 10.000) + Susu Kental Manis (Rp 4.400)");
                csv.AppendLine("Berry Bliss Pie;21000;Kulit Pie (Rp 5.000) + Filling Strawberry & Blueberry (Rp 12.000) + Gelatin (Rp 4.000)");
                csv.AppendLine("Choco Melt Cromboloni;18900;Adonan Croissant (Rp 8.000) + Coklat Ganache Leleh (Rp 8.000) + Topping Choco Chips (Rp 2.900)");
                csv.AppendLine("Lotus Caramel Cromboloni;20300;Adonan Croissant (Rp 8.000) + Selai Lotus Biscoff (Rp 9.000) + Remahan Biskuit (Rp 3.300)");
                csv.AppendLine("Matcha Cream Cromboloni;18900;Adonan Croissant (Rp 8.000) + Bubuk Matcha Jepang (Rp 7.000) + White Chocolate (Rp 3.900)");

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = $"Laporan_Lengkap_Lalouve_{selectedPeriod}_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, csv.ToString());
                    MessageBox.Show("Laporan Lengkap (Keuangan + HPP) berhasil diekspor!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal ekspor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblTambahMenu_Click(object sender, EventArgs e)
        {
            Form_TambahMenu formTambahMenu = new Form_TambahMenu();
            formTambahMenu.Show();
            this.Hide();
        }
    }
}