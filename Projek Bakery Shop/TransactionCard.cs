using System;
using System.Drawing;
using System.Windows.Forms;

namespace Projek_Bakery_Shop
{
    public partial class TransactionCard : UserControl
    {
        public TransactionCard()
        {
            SetupUI();
        }

        private Label lblIdTime;
        private Label lblItemList;
        private Label lblTotal;
        private Panel lineSeparator;

        private void SetupUI()
        {
            this.Size = new Size(825, 100);
            this.BackColor = Color.White;
            this.Margin = new Padding(0, 0, 0, 5);

            lblIdTime = new Label
            {
                Location = new Point(15, 15),
                Size = new Size(180, 70),
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.Gray,
                Text = "ID: #--\nDate: --"
            };

            lblItemList = new Label
            {
                Location = new Point(200, 15),
                Size = new Size(350, 70),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Black,
                Text = "Loading items...",
                TextAlign = ContentAlignment.TopLeft,
                AutoEllipsis = true
            };

            lblTotal = new Label
            {
                Location = new Point(560, 15),
                Size = new Size(180, 70),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                Text = "Rp 0",
                TextAlign = ContentAlignment.TopRight
            };

            lineSeparator = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Color.LightGray
            };

            this.Controls.Add(lblIdTime);
            this.Controls.Add(lblItemList);
            this.Controls.Add(lblTotal);
            this.Controls.Add(lineSeparator);
        }

        public void SetTransactionData(int id, DateTime waktu, string items, decimal total, string metode)
        {
            lblIdTime.Text = $"ID: #{id}\n{waktu:dd MMM yyyy}\n{waktu:HH:mm}";
            lblItemList.Text = items;
            lblTotal.Text = $"Rp {total:N0}\n({metode})";
        }
    }
}