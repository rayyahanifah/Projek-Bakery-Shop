using System;
using System.Drawing;
using System.Windows.Forms;


namespace Projek_Bakery_Shop
{
    public partial class ProductCard : UserControl
    {
        public Label lblID;
        public Label lblNama;
        public Label lblStok;

        private string _productId;

        public ProductCard()
        {
            this.Size = new Size(323, 75);
            this.Margin = new Padding(5);

            lblID = new Label()
            {
                Location = new Point(5, 5),
                AutoSize = true,
                Font = new Font(this.Font.FontFamily, 9, FontStyle.Bold),
                ForeColor = Color.Black
            };

            lblNama = new Label()
            {
                Location = new Point(5, 25),
                AutoSize = true,
                ForeColor = Color.Black
            };

            lblStok = new Label()
            {
                Location = new Point(5, 45),
                AutoSize = true,
                Font = new Font(this.Font.FontFamily, 8),
                ForeColor = Color.Black
            };

            this.Click += ProductCard_Click;
            lblID.Click += ProductCard_Click;
            lblNama.Click += ProductCard_Click;
            lblStok.Click += ProductCard_Click;

            this.Controls.Add(lblID);
            this.Controls.Add(lblNama);
            this.Controls.Add(lblStok);

            this.Size = new Size(323, 75);
            this.Margin = new Padding(5);
        }

        public void SetData(string id, string nama, int stok)
        {
            _productId = id;

            lblID.Text = "ID: " + id;
            lblNama.Text = nama;
            lblStok.Text = $"Stok: {stok}";

            if (stok == 0)
            {
                this.BackColor = Color.IndianRed;
                lblStok.Text += " (Habis)";
            }
            else if (stok <= 5)
            {
                this.BackColor = Color.Orange;
                lblStok.Text += " (Hampir Habis)";
            }
            else
            {
                this.BackColor = Color.LightGreen;
                lblStok.Text += " (Tersedia)";
            }
        }

        private void ProductCard_Click(object sender, EventArgs e)
        {
            CardSelected?.Invoke(this, new ProductCardEditEventArgs(_productId));
        }
    }

    public class ProductCardEditEventArgs : EventArgs
    {
        public string ProductId { get; private set; }
        public ProductCardEditEventArgs(string productId)
        {
            ProductId = productId;
        }
    }

}
