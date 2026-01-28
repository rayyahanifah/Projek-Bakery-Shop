using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
using static Projek_Bakery_Shop.DatabaseHelper;

namespace Projek_Bakery_Shop
{
    public partial class Form_Transaksi : Form
    {
        public class CartItem
        {
            public string IdProduk { get; set; }
            public string NamaProduk { get; set; }
            public decimal HargaJual { get; set; }
            public decimal HppProduk { get; set; }
            public int Kuantitas { get; set; }
            public Panel ItemPanel { get; set; }
        }

        private List<CartItem> cartItems = new List<CartItem>();
        private const decimal PPN_RATE = 0.11m;
        decimal totalPesanan = 0;

        public Form_Transaksi()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            string nama = Form_Login.namaKasir;
            lbGreet.Text = "Halo, " + nama;

            if (Form_Login.roleUser == "kasir")
            {
                lbLapor.Visible = false;
                lbLapor.BackColor = Color.Gray;
            }
            else if (Form_Login.roleUser == "admin")
            {
                lbLapor.Visible = true;
            }

            LoadMenuProducts();
        }

        private void RefocusScanner()
        {
            if (txtBarcodeScanner.CanFocus)
            {
                txtBarcodeScanner.Focus();
                txtBarcodeScanner.SelectionStart = txtBarcodeScanner.Text.Length;
            }
        }

        private void ProsesInputProduk(string idProduk)
        {
            try
            {
                var product = DatabaseHelper.GetProductDetailsById(idProduk);

                if (product != null)
                {
                    TambahItemKeKeranjang(product);
                }
                else
                {
                    MessageBox.Show($"Produk dengan ID '{idProduk}' tidak ditemukan!", "Scan Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Scan: " + ex.Message);
            }
        }

        private void TambahItemKeKeranjang(ProductData productDetail)
        {
            if (productDetail.TotalStokSisa <= 0)
            {
                MessageBox.Show($"Stok {productDetail.NamaProduk} Habis!", "Stok Kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CartItem existingItem = cartItems.FirstOrDefault(item => item.IdProduk == productDetail.IdProduk);

            if (existingItem != null)
            {
                if (existingItem.Kuantitas < productDetail.TotalStokSisa)
                {
                    existingItem.Kuantitas++;
                    NumericUpDown nud = existingItem.ItemPanel.Controls.OfType<NumericUpDown>().FirstOrDefault();
                    if (nud != null) nud.Value = existingItem.Kuantitas;
                    HitungUlangTotal(existingItem.HargaJual);
                }
                else
                {
                    MessageBox.Show($"Stok mentok! Hanya sisa {productDetail.TotalStokSisa} unit.", "Stok Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                Panel itemBaru = new Panel();
                itemBaru.Size = new Size(flpCart.Width - 25, 60);
                itemBaru.BackColor = Color.FloralWhite;
                itemBaru.Margin = new Padding(3);
                itemBaru.Tag = productDetail.IdProduk;

                Label lblNama = new Label { Text = productDetail.NamaProduk, Font = new Font("Segoe UI", 9, FontStyle.Bold), Location = new Point(5, 5), AutoSize = true };
                Label lblHarga = new Label { Text = "Rp " + productDetail.HargaJual.ToString("N0"), Font = new Font("Century Gothic", 10, FontStyle.Bold), ForeColor = Color.ForestGreen, Location = new Point(5, 25), AutoSize = true };

                NumericUpDown nudKuantitas = new NumericUpDown();
                nudKuantitas.Size = new Size(50, 25);
                nudKuantitas.Location = new Point(itemBaru.Width - 85, 15);
                nudKuantitas.Minimum = 1;
                nudKuantitas.Maximum = productDetail.TotalStokSisa;
                nudKuantitas.Value = 1;
                nudKuantitas.Tag = productDetail.IdProduk;
                nudKuantitas.TabStop = false;

                Button btnHapus = new Button { Text = "X", Size = new Size(25, 25), Location = new Point(itemBaru.Width - 30, 15), BackColor = Color.Red, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnHapus.TabStop = false;

                itemBaru.Controls.Add(lblNama);
                itemBaru.Controls.Add(lblHarga);
                itemBaru.Controls.Add(nudKuantitas);
                itemBaru.Controls.Add(btnHapus);

                CartItem cartItemBaru = new CartItem
                {
                    IdProduk = productDetail.IdProduk,
                    NamaProduk = productDetail.NamaProduk,
                    HargaJual = productDetail.HargaJual,
                    HppProduk = productDetail.HppProduk,
                    Kuantitas = 1,
                    ItemPanel = itemBaru
                };

                nudKuantitas.ValueChanged += (s, ev) =>
                {
                    decimal oldTotal = cartItemBaru.HargaJual * cartItemBaru.Kuantitas;
                    cartItemBaru.Kuantitas = (int)nudKuantitas.Value;
                    decimal newTotal = cartItemBaru.HargaJual * cartItemBaru.Kuantitas;
                    HitungUlangTotal(newTotal - oldTotal);

                    RefocusScanner();
                };

                nudKuantitas.KeyDown += (s, ev) =>
                {
                    if (ev.KeyCode == Keys.Enter)
                    {
                        ev.SuppressKeyPress = true;
                        RefocusScanner();
                    }
                };

                btnHapus.Click += (s, ev) =>
                {
                    flpCart.Controls.Remove(itemBaru);
                    cartItems.Remove(cartItemBaru);
                    decimal totalYangDihapus = cartItemBaru.HargaJual * cartItemBaru.Kuantitas;
                    HitungUlangTotal(-totalYangDihapus);

                    RefocusScanner();
                };

                flpCart.Controls.Add(itemBaru);
                cartItems.Add(cartItemBaru);
                HitungUlangTotal(cartItemBaru.HargaJual);
            }

            RefocusScanner();
        }

        private void masukCart_Click(object sender, EventArgs e)
        {
            RefocusScanner();

            Control diKlik = (Control)sender;
            string idProduk = "";

            if (diKlik.Tag != null && diKlik.Tag.ToString() != "")
                idProduk = diKlik.Tag.ToString();
            else if (diKlik.Parent != null && diKlik.Parent.Tag != null)
                idProduk = diKlik.Parent.Tag.ToString();

            if (idProduk == "") return;

            var productDetail = DatabaseHelper.GetProductDetailsById(idProduk);
            if (productDetail != null)
            {
                TambahItemKeKeranjang(productDetail);
            }
        }

        private void HitungUlangTotal(decimal penambahan)
        {
            totalPesanan += penambahan;
            decimal pajak = totalPesanan * PPN_RATE;
            decimal totalAkhir = totalPesanan + pajak;

            lblSubtotal.Text = "Subtotal: Rp " + totalPesanan.ToString("N0");
            lblPajak.Text = "Pajak (11%): Rp " + pajak.ToString("N0");
            lblTotalAkhir.Text = "Total: Rp " + totalAkhir.ToString("N0");
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbMetodeBayar.SelectedItem == null)
            {
                MessageBox.Show("Pilih Metode Pembayaran terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string paymentMethod = cmbMetodeBayar.SelectedItem.ToString();

            TransactionSummary summary = new TransactionSummary
            {
                Subtotal = totalPesanan,
                Pajak = totalPesanan * PPN_RATE,
                TotalBayar = totalPesanan + (totalPesanan * PPN_RATE)
            };

            decimal uangTunai = 0;

            if (paymentMethod == "Tunai")
            {
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Total Tagihan: Rp {summary.TotalBayar:N0}\n\nMasukkan Jumlah Uang Tunai:",
                    "Pembayaran Tunai",
                    "0");

                if (string.IsNullOrEmpty(input)) return;

                if (!decimal.TryParse(input, out uangTunai))
                {
                    MessageBox.Show("Input tidak valid! Harap masukkan angka.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (uangTunai < summary.TotalBayar)
                {
                    MessageBox.Show($"Uang kurang! \nTotal: Rp {summary.TotalBayar:N0}\nUang: Rp {uangTunai:N0}", "Pembayaran Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                uangTunai = summary.TotalBayar;
            }

            DialogResult confirm = MessageBox.Show($"Selesaikan transaksi senilai Rp {summary.TotalBayar:N0}?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            List<CartItemDetail> dbItems = cartItems.Select(item => new CartItemDetail
            {
                IdProduk = item.IdProduk,
                NamaProduk = item.NamaProduk,
                HargaJual = item.HargaJual,
                HppProduk = item.HppProduk,
                Kuantitas = item.Kuantitas
            }).ToList();

            try
            {
                int idTransaksi = DatabaseHelper.SaveTransaction(dbItems, summary, paymentMethod);

                decimal kembalian = uangTunai - summary.TotalBayar;
                if (paymentMethod != "Tunai") kembalian = 0;

                string namaKasir = Form_Login.namaKasir;

                Form_Struk formStrukBaru = new Form_Struk(
                    idTransaksi,
                    cartItems,
                    summary.Subtotal,
                    summary.Pajak,
                    summary.TotalBayar,
                    paymentMethod,
                    uangTunai,
                    kembalian,
                    namaKasir
                );

                formStrukBaru.ShowDialog();

                flpCart.Controls.Clear();
                cartItems.Clear();
                totalPesanan = 0;
                HitungUlangTotal(0);

                txtBarcodeScanner.Text = "";
                RefocusScanner();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan transaksi: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateStrukPembelian(int idTransaksi, TransactionSummary summary, string paymentMethod, decimal uangTunai)
        {
            StringBuilder struk = new StringBuilder();

            int width = 35;
            string line = new string('-', width);
            string doubleLine = new string('=', width);

            struk.AppendLine(CenterText("LALOUVE BAKERY", width));
            struk.AppendLine(CenterText("Jl. Rasa Sayange No. 88", width));
            struk.AppendLine(CenterText("Telp: 0812-3456-7890", width));
            struk.AppendLine(line);

            string tanggal = DateTime.Now.ToString("dd.MM.yy-HH:mm");
            string kasir = Form_Login.namaKasir.Length > 10 ? Form_Login.namaKasir.Substring(0, 10).ToUpper() : Form_Login.namaKasir.ToUpper();

            struk.AppendLine(string.Format("{0,-16} {1,18}", tanggal, $"ID:{idTransaksi}/{kasir}"));
            struk.AppendLine(line);

            foreach (var item in cartItems)
            {
                string namaProduk = item.NamaProduk.Length > width ? item.NamaProduk.Substring(0, width) : item.NamaProduk;
                struk.AppendLine(namaProduk);

                decimal hargaSatuanPlusPajak = item.HargaJual * 1.11m;

                string qtyPrice = $"{item.Kuantitas} x {hargaSatuanPlusPajak:N0}";

                decimal totalBaris = item.Kuantitas * hargaSatuanPlusPajak;
                string totalItemStr = totalBaris.ToString("N0");

                struk.AppendLine(string.Format("{0,-20} {1,15}", qtyPrice, totalItemStr));
            }

            struk.AppendLine(line);

            struk.AppendLine(string.Format("{0,-20} {1,15}", "TOTAL BELANJA :", summary.TotalBayar.ToString("N0")));

            if (paymentMethod == "Tunai")
            {
                struk.AppendLine(string.Format("{0,-20} {1,15}", "Tunai          :", uangTunai.ToString("N0")));

                decimal kembali = uangTunai - summary.TotalBayar;
                struk.AppendLine(string.Format("{0,-20} {1,15}", "Kembali        :", kembali.ToString("N0")));
            }
            else
            {
                struk.AppendLine(string.Format("{0,-20} {1,15}", $"Bayar ({paymentMethod}) :", summary.TotalBayar.ToString("N0")));
                struk.AppendLine(string.Format("{0,-20} {1,15}", "Kembali        :", "0"));
            }

            struk.AppendLine(line);

            struk.AppendLine(string.Format("DPP= {0,-10:N0} PPN= {1,-10:N0}", summary.Subtotal, summary.Pajak));

            struk.AppendLine(CenterText("TERIMA KASIH", width));
            struk.AppendLine(CenterText("LAYANAN KONSUMEN: 0812-3456-7890", width));
            struk.AppendLine(CenterText("EMAIL: KONTAK@LALOUVE.CO.ID", width));
            struk.AppendLine(doubleLine);

            return struk.ToString();
        }

        private string CenterText(string text, int width)
        {
            if (text.Length >= width) return text;
            int leftPadding = (width - text.Length) / 2;
            return new string(' ', leftPadding) + text;
        }

        private void TampilkanStruk(string isiStruk)
        {
            Form formStruk = new Form();
            formStruk.Text = "Cetak Struk";
            formStruk.Size = new Size(350, 500);
            formStruk.StartPosition = FormStartPosition.CenterScreen;
            formStruk.MinimizeBox = false;
            formStruk.MaximizeBox = false;

            RichTextBox rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;
            rtb.ReadOnly = true;
            rtb.BackColor = Color.White;
            rtb.BorderStyle = BorderStyle.None;

            rtb.Font = new Font("Consolas", 10, FontStyle.Regular);
            rtb.Text = isiStruk;

            formStruk.Controls.Add(rtb);
            formStruk.ShowDialog();
        }

        private void LoadMenuProducts()
        {
            try
            {
                flpDaftarMenu.Controls.Clear();
                var products = DatabaseHelper.GetAvailableProducts();

                if (products.Count == 0)
                {
                    Label lblKosong = new Label();
                    lblKosong.Text = "Stok Kosong / Belum Input Stok Hari Ini.";
                    lblKosong.AutoSize = true;
                    lblKosong.Font = new Font("Segoe UI", 12, FontStyle.Italic);
                    flpDaftarMenu.Controls.Add(lblKosong);
                    return;
                }

                foreach (var item in products)
                {
                    UC_CardMenu card = new UC_CardMenu();

                    card.IdProduk = item.IdProduk;
                    card.NamaMenu = item.NamaProduk;
                    card.Harga = item.HargaJual.ToString("C", new CultureInfo("id-ID"));
                    card.Deskripsi = item.Deskripsi;

                    if (item.DataGambar != null && item.DataGambar.Length > 0)
                    {
                        using (MemoryStream ms = new MemoryStream(item.DataGambar))
                        {
                            card.GambarMenu = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                    }

                    card.Click += (sender, e) =>
                    {
                        MessageBox.Show("Kartu diklik! ID: " + item.IdProduk);

                        TambahItemKeKeranjang(item);
                        RefocusScanner();
                    };

                    flpDaftarMenu.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data menu: " + ex.Message);
            }
        }

        private void lbLogout_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Yakin mau logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (tanya == DialogResult.Yes)
            {
                Form1.sudahLogin = false;
                Form1 form1 = new Form1();
                form1.Show();
                this.Close();
            }
        }
        private void lbDsh_Click(object sender, EventArgs e) { Form1 f = new Form1(); f.Show(); this.Hide(); }
        private void lbLapor_Click(object sender, EventArgs e) { Form_Laporan f = new Form_Laporan(); f.Show(); this.Hide(); }
        private void lbDatMas_Click(object sender, EventArgs e) { Form_Stok f = new Form_Stok(); f.Show(); this.Hide(); }
        private void pnMenu_Paint(object sender, PaintEventArgs e) { }
        private void lbTrans_Click(object sender, EventArgs e) { }

        private void txtBarcodeScanner_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;

                string barcode = txtBarcodeScanner.Text.Trim();

                if (!string.IsNullOrEmpty(barcode))
                {
                    ProsesInputProduk(barcode);
                }

                txtBarcodeScanner.Text = "";
                txtBarcodeScanner.Focus();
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