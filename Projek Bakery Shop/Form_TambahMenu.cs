using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projek_Bakery_Shop
{
    public partial class Form_TambahMenu : Form
    {
        private byte[] gambarByteArray = null;
        private string idProdukEdit = null;

        public Form_TambahMenu(string idProduk = null)
        {
            InitializeComponent();
            this.idProdukEdit = idProduk;
        }

        private void btnCariGambar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picMenu.Image = Image.FromFile(ofd.FileName);
                picMenu.SizeMode = PictureBoxSizeMode.Zoom;

                using (MemoryStream ms = new MemoryStream())
                {
                    picMenu.Image.Save(ms, picMenu.Image.RawFormat);
                    gambarByteArray = ms.ToArray();
                }
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNamaProduk.Text) || txtHargaJual.Value <= 0)
            {
                MessageBox.Show("Nama Produk dan Harga Jual wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // JIKA MODE TAMBAH BARU
                if (string.IsNullOrEmpty(idProdukEdit))
                {
                    string idBaru = GenerateProductId(txtNamaProduk.Text);
                    DatabaseHelper.TambahProdukBaru(
                        idBaru,
                        txtNamaProduk.Text,
                        txtHargaJual.Value,
                        txtHPP.Value,
                        txtDeskripsi.Text,
                        gambarByteArray
                    );
                    MessageBox.Show($"Produk Baru Disimpan! ID: {idBaru}");
                }
                // JIKA MODE UPDATE
                else
                {
                    DatabaseHelper.UpdateProduk(
                        idProdukEdit,
                        txtNamaProduk.Text,
                        txtHargaJual.Value,
                        txtHPP.Value,
                        txtDeskripsi.Text,
                        gambarByteArray
                    );
                    MessageBox.Show("Data Berhasil Diupdate!", "Sukses");
                }

                // Refresh tabel dan bersihkan form
                LoadDataGrid();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private string GenerateProductId(string namaProduk)
        {
            string inisial = "";
            var kata = namaProduk.Split(' ');

            foreach (var k in kata)
            {
                if (!string.IsNullOrEmpty(k)) inisial += k[0].ToString().ToUpper();
                if (inisial.Length >= 3) break;
            }

            Random rnd = new Random();
            int angka = rnd.Next(100, 999);

            return $"{angka}-{inisial}";
        }

        private void BersihkanForm()
        {
            txtNamaProduk.Clear();
            txtDeskripsi.Clear();
            txtHargaJual.Value = 0;
            txtHPP.Value = 0;
            picMenu.Image = null;
            gambarByteArray = null;

            idProdukEdit = null;    
            btnSimpan.Text = "Simpan"; 

            txtNamaProduk.Focus();
        }

        private void lbDsh_Click(object sender, EventArgs e) { new Form1().Show(); this.Hide(); }
        private void lbTrans_Click(object sender, EventArgs e) { new Form_Transaksi().Show(); this.Hide(); }
        private void lbDatMas_Click(object sender, EventArgs e) { new Form_Stok().Show(); this.Hide(); }
        private void lbLapor_Click(object sender, EventArgs e) { new Form_Laporan().Show(); this.Hide(); }
        private void lblTambahMenu_Click(object sender, EventArgs e) { new Form_TambahMenu().Show(); this.Hide(); }

        private void lbLogout_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Yakin ingin logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (tanya == DialogResult.Yes)
            {
                new Form_Login().Show();
                this.Close();
            }
        }

        private void Form_TambahMenu_Load(object sender, EventArgs e)
        {
            lbGreet.Text = "Halo, " + (string.IsNullOrEmpty(Form_Login.namaKasir) ? "Admin" : Form_Login.namaKasir);
            LoadDataGrid();
            if (!string.IsNullOrEmpty(idProdukEdit))
            {
                btnSimpan.Text = "Update Menu"; 
                this.Text = "Edit Menu"; 
            }
            AturTampilanGrid();
        }

        private void LoadDataGrid()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetAllProdukTable();
                dgvMenu.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data tabel: " + ex.Message);
            }
        }

        private void AturTampilanGrid()
        {
            // Sembunyikan kolom gambar biar tidak berat/berantakan di tabel
            if (dgvMenu.Columns["gambar"] != null) dgvMenu.Columns["gambar"].Visible = false;

            // Ubah header kolom biar cantik (Opsional)
            if (dgvMenu.Columns["id_produk"] != null) dgvMenu.Columns["id_produk"].HeaderText = "ID";
            if (dgvMenu.Columns["nama_produk_lengkap"] != null) dgvMenu.Columns["nama_produk_lengkap"].HeaderText = "Nama Produk";

            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            BersihkanForm();
        }

        private void dgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Pastikan yang diklik bukan header
            {
                DataGridViewRow row = dgvMenu.Rows[e.RowIndex];

                // Isi variabel idProdukEdit
                idProdukEdit = row.Cells["id_produk"].Value.ToString();

                // Isi TextBox dan NumericUpDown
                txtNamaProduk.Text = row.Cells["nama_produk_lengkap"].Value.ToString();
                txtDeskripsi.Text = row.Cells["deskripsi"].Value.ToString();

                // Konversi aman ke Decimal
                decimal harga, hpp;
                Decimal.TryParse(row.Cells["harga_jual"].Value.ToString(), out harga);
                Decimal.TryParse(row.Cells["hpp_produk"].Value.ToString(), out hpp);

                txtHargaJual.Value = harga;
                txtHPP.Value = hpp;

                // Tampilkan Gambar
                if (row.Cells["gambar"].Value != DBNull.Value)
                {
                    gambarByteArray = (byte[])row.Cells["gambar"].Value;
                    using (MemoryStream ms = new MemoryStream(gambarByteArray))
                    {
                        picMenu.Image = Image.FromStream(ms);
                        picMenu.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
                else
                {
                    picMenu.Image = null;
                    gambarByteArray = null;
                }

                // Ubah Teks Tombol jadi "Update"
                btnSimpan.Text = "Update";
            }
        }
    }
}