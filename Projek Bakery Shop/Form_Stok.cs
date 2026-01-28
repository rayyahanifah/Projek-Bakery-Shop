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

namespace Projek_Bakery_Shop
{
    public partial class Form_Stok : Form
    {
        public Form_Stok()
        {
            InitializeComponent();
            LoadDataProduk();
            LoadDataProdukToPanel();
            SetInitialMode();
            lbGreet.Text = "Halo, " + (string.IsNullOrEmpty(Form_Login.namaKasir) ? "Admin" : Form_Login.namaKasir);
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void SetInitialMode()
        {
            button4.Enabled = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void lbDsh_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void lbTrans_Click(object sender, EventArgs e)
        {
            Form_Transaksi menu = new Form_Transaksi();
            menu.Show();
            this.Hide();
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

        private void lbLapor_Click(object sender, EventArgs e)
        {
            Form_Laporan lapor = new Form_Laporan();
            lapor.Show();
            this.Hide();
        }

        private void Card_Selected(object sender, EventArgs e)
        {
            ProductCardEditEventArgs selectArgs = e as ProductCardEditEventArgs;

            if (selectArgs == null || string.IsNullOrEmpty(selectArgs.ProductId)) return;

            string idProdukToSelect = selectArgs.ProductId;

            btnReset_Click(sender, e);

            cmbId.SelectedValue = idProdukToSelect;

            LoadStokAwalForEdit(idProdukToSelect);
        }

        private void LoadStokAwalForEdit(string idProduk)
        {
            string queryStok = "SELECT stok_awal FROM StokHarian WHERE id_produk = @idp AND tanggal = CURRENT_DATE";

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(queryStok, conn))
                    {
                        cmd.Parameters.AddWithValue("@idp", idProduk);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            txtStokAwal.Text = result.ToString();
                            button4.Enabled = false;
                            btnEdit.Enabled = true;
                            btnDelete.Enabled = true;
                        }
                        else
                        {
                            txtStokAwal.Text = "";
                            button4.Enabled = true;
                            btnEdit.Enabled = false;
                            btnDelete.Enabled = false;
                        }
                        txtStokAwal.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal memuat data stok awal: " + ex.Message, "Error Database");
                    SetInitialMode();
                }
            }
        }

        private void LoadDataProdukToPanel()
        {
            flpStokRoti.Controls.Clear();

            string query = "SELECT p.id_produk, p.nama_produk_lengkap, h.stok_sisa_akhir, h.id_stok_harian " +
                           "FROM Produk p INNER JOIN StokHarian h ON p.id_produk = h.id_produk " +
                           "WHERE h.tanggal = CURRENT_DATE AND h.status_hari = 'Aktif' " +
                           "ORDER BY p.id_produk";

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string idProduk = reader["id_produk"].ToString();
                                string namaProduk = reader["nama_produk_lengkap"].ToString();
                                int stokSisa = Convert.ToInt32(reader["stok_sisa_akhir"]);

                                ProductCard card = new ProductCard();

                                card.CardSelected += Card_Selected;

                                card.SetData(idProduk, namaProduk, stokSisa);

                                flpStokRoti.Controls.Add(card);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saat memuat kartu stok: " + ex.Message);
                }
            }
        }

        private void LoadDataProduk()
        {
            DataTable dt = new DataTable();
            string query = "SELECT id_produk, nama_produk_lengkap FROM Produk ORDER BY id_produk";

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                    da.Fill(dt);

                    cmbId.DataSource = dt;
                    cmbId.DisplayMember = "id_produk";
                    cmbId.ValueMember = "id_produk";
                    cmbId.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error memuat data produk: " + ex.Message);
                }
            }
        }

        private void cmbId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbId.SelectedValue != null)
            {
                string selectedId = cmbId.SelectedValue.ToString();

                DataTable dt = (DataTable)cmbId.DataSource;
                DataRow[] dr = dt.Select($"id_produk = '{selectedId}'");

                if (dr.Length > 0)
                {
                    txtNama.Text = dr[0]["nama_produk_lengkap"].ToString();
                    LoadStokAwalForEdit(selectedId);
                }
            }
            else
            {
                txtNama.Text = "";
                txtStokAwal.Text = "";
                SetInitialMode();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (cmbId.SelectedIndex == -1 || string.IsNullOrEmpty(txtStokAwal.Text))
            {
                MessageBox.Show("ID Produk dan Jumlah Stok harus diisi.", "Peringatan");
                return;
            }

            string idProduk = cmbId.SelectedValue.ToString();
            int stokAwal;

            if (!int.TryParse(txtStokAwal.Text, out stokAwal) || stokAwal < 0)
            {
                MessageBox.Show("Jumlah Stok tidak valid.", "Error");
                return;
            }

            string query = "INSERT INTO StokHarian (tanggal, id_produk, stok_awal) " +
                           "VALUES (CURRENT_DATE, @idp, @stok)";

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idp", idProduk);
                        cmd.Parameters.AddWithValue("@stok", stokAwal);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Stok harian untuk " + txtNama.Text + " berhasil disimpan.");

                        btnReset_Click(sender, e);
                        LoadDataProdukToPanel();
                    }
                }
                catch (PostgresException pgEx)
                {
                    if (pgEx.SqlState == "23505")
                    {
                        MessageBox.Show("Produk ini (" + txtNama.Text + ") sudah memiliki input stok untuk hari ini. Gunakan EDIT.", "Stok Duplikat");
                    }
                    else
                    {
                        MessageBox.Show("Error Database: " + pgEx.Message, "Error");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error");
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbId.SelectedIndex = -1;
            txtNama.Text = "";
            txtStokAwal.Text = "";
            SetInitialMode();
            cmbId.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (cmbId.SelectedIndex == -1 || string.IsNullOrEmpty(txtStokAwal.Text))
            {
                MessageBox.Show("ID Produk dan Jumlah Stok harus diisi.", "Peringatan");
                return;
            }

            string idProduk = cmbId.SelectedValue.ToString();
            int stokAwalBaru;

            if (!int.TryParse(txtStokAwal.Text, out stokAwalBaru) || stokAwalBaru < 0)
            {
                MessageBox.Show("Jumlah Stok tidak valid.", "Error");
                return;
            }

            string query = "UPDATE StokHarian SET stok_awal = @stokBaru " +
                           "WHERE id_produk = @idp AND tanggal = CURRENT_DATE AND stok_terjual = 0";

            using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@stokBaru", stokAwalBaru);
                        cmd.Parameters.AddWithValue("@idp", idProduk);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Stok harian untuk " + txtNama.Text + " berhasil diperbarui (EDIT).", "Berhasil");
                        }
                        else
                        {
                            MessageBox.Show("Gagal mengupdate stok. Update Stok Awal hanya diizinkan jika Stok Terjual = 0 (belum ada penjualan hari ini).", "Error Edit");
                        }

                        btnReset_Click(sender, e);
                        LoadDataProdukToPanel();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saat mengupdate stok: " + ex.Message, "Error");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (cmbId.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih ID Produk yang ingin dihapus datanya.", "Peringatan");
                return;
            }

            string idProduk = cmbId.SelectedValue.ToString();
            string namaProduk = txtNama.Text;

            DialogResult tanya = MessageBox.Show(
                $"Yakin ingin menghapus data Stok Harian produk:\nID: {idProduk}\nNama: {namaProduk}\nuntuk hari ini?",
                "Konfirmasi Hapus Stok",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (tanya == DialogResult.Yes)
            {
                string query = "DELETE FROM StokHarian " +
                               "WHERE id_produk = @idp AND tanggal = CURRENT_DATE";

                using (NpgsqlConnection conn = DatabaseHelper.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@idp", idProduk);

                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show($"Stok Harian untuk {namaProduk} berhasil dihapus.", "Berhasil");
                            }
                            else
                            {
                                MessageBox.Show("Tidak ada data stok harian yang ditemukan untuk produk ini hari ini.", "Info");
                            }

                            btnReset_Click(sender, e);
                            LoadDataProdukToPanel();

                            button4.Enabled = true;
                            btnEdit.Enabled = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saat menghapus stok: " + ex.Message, "Error Database");
                    }
                }
            }
        }

        private void btnAkhiriHari_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin mengakhiri hari? Semua sisa stok 'Aktif' akan dicatat sebagai Basi.",
                                                  "Konfirmasi Akhiri Hari", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.ProcessEndOfDayBasi();

                    MessageBox.Show("Proses Akhiri Hari berhasil. Semua stok sisa telah dicatat sebagai Basi dan statusnya 'Selesai'.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saat mengakhiri hari: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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