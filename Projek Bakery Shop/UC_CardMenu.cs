using System;
using System.Drawing;
using System.Windows.Forms;

namespace Projek_Bakery_Shop
{
    public partial class UC_CardMenu : UserControl
    {
        public UC_CardMenu()
        {
            InitializeComponent();
            BindClickToAllControls(this);
        }

        private void BindClickToAllControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                c.Click += (s, e) => this.OnClick(e);

                if (c.HasChildren)
                {
                    BindClickToAllControls(c);
                }
            }
        }

        private void Card_Click(object sender, EventArgs e)
        {

        }

        public string IdProduk { get; set; }

        public string NamaMenu
        {
            get { return lblNamaMenu.Text; }
            set { lblNamaMenu.Text = value; }
        }

        public string Deskripsi
        {
            get { return lblDeskripsi.Text; }
            set { lblDeskripsi.Text = value; }
        }

        public string Harga
        {
            get { return lblHarga.Text; }
            set { lblHarga.Text = value; }
        }

        public Image GambarMenu
        {
            get { return picMenu.Image; }
            set { picMenu.Image = value; }
        }
    }
}