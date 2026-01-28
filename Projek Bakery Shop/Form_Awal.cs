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
    public partial class Form1 : Form
    {

        public static bool sudahLogin = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void MuatUlang()
        {
            Cursor.Current = Cursors.WaitCursor;
            pnHero.Visible = false;
            gbHome.Visible = false;

            System.Threading.Thread.Sleep(500);

            pnHero.Visible = true;
            gbHome.Visible = true;
            Cursor.Current = Cursors.Default;
        }
        private void label1_Click(object sender, EventArgs e)
        {
            MuatUlang();
        }

        private void btnEksplor_Click(object sender, EventArgs e)
        {
            if (Form1.sudahLogin == true)
            {
                Form_Transaksi menu = new Form_Transaksi();
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Silahkan login terlebih dahulu untuk mengakses menu eksplor.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Form_Login login = new Form_Login();
                login.Show();
                this.Hide();

            }
        }

        private void gbHome_Enter(object sender, EventArgs e)
        {

        }


    }
}
