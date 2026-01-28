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
using Npgsql;

namespace Projek_Bakery_Shop
{
    public partial class Form_Login : Form
    {
        public static string namaKasir = "";
        public static string roleUser = "";
        string connString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=lalouve";
        public Form_Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT role FROM Users WHERE username = @user AND password = @pass";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", txtUsn.Text);
                        cmd.Parameters.AddWithValue("@pass", txtPass.Text);
                        object result = cmd.ExecuteScalar();

                        if (result != null) 
                        {
                            namaKasir = txtUsn.Text;
                            roleUser = result.ToString();

                            Form1.sudahLogin = true;
                            MessageBox.Show($"Login Berhasil sebagai {roleUser}!");

                            Form_Transaksi menu = new Form_Transaksi();
                            menu.Show();
                            this.Hide(); 
                        }
                        else
                        {
                            MessageBox.Show("Username atau Password salah!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Database: " + ex.Message);
                }
            }
        }
    }
}
