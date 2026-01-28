using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using static Projek_Bakery_Shop.Form_Transaksi;

namespace Projek_Bakery_Shop
{
    public partial class Form_Struk : Form
    {
        private List<CartItem> _items;
        private decimal _subtotal;
        private decimal _pajak;
        private decimal _total;
        private string _metodeBayar;
        private decimal _bayar;
        private decimal _kembali;
        private int _idTransaksi;
        private string _kasir;

        public Form_Struk()
        {
            InitializeComponent();
        }

        public Form_Struk(int idTrans, List<CartItem> items, decimal subtotal, decimal pajak, decimal total, string metode, decimal bayar, decimal kembali, string kasir)
        {
            InitializeComponent();

            _idTransaksi = idTrans;
            _items = items;
            _subtotal = subtotal;
            _pajak = pajak;
            _total = total;
            _metodeBayar = metode;
            _bayar = bayar;
            _kembali = kembali;
            _kasir = kasir;
        }

        private void Form_Struk_Load(object sender, EventArgs e)
        {
            LoadHeader();
            LoadItems();
            LoadTotals();
        }

        private void LoadHeader()
        {
            lblTanggalWaktu.Text = DateTime.Now.ToString("dd.MM.yy-HH:mm");
            lblNamaUser.Text = $"ID:{_idTransaksi}/{_kasir.ToUpper()}";
        }

        private void LoadItems()
        {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.WrapContents = false;

            CultureInfo idID = new CultureInfo("id-ID");

            foreach (var item in _items)
            {
                Panel pnlItem = new Panel();
                pnlItem.Size = new Size(flowLayoutPanel1.Width - 10, 40);
                pnlItem.Margin = new Padding(0);

                Label lblNama = new Label();
                lblNama.Text = item.NamaProduk;
                lblNama.Font = new Font("Courier New", 9, FontStyle.Regular);
                lblNama.Location = new Point(0, 0);
                lblNama.AutoSize = true;

                decimal hargaPajak = item.HargaJual * 1.11m;
                decimal totalBaris = item.Kuantitas * hargaPajak;

                Label lblHitung = new Label();
                lblHitung.Text = $"{item.Kuantitas} x {hargaPajak.ToString("N0", idID)}";
                lblHitung.Font = new Font("Courier New", 9, FontStyle.Regular);
                lblHitung.Location = new Point(0, 18);
                lblHitung.AutoSize = true;

                Label lblTotalItem = new Label();
                lblTotalItem.Text = totalBaris.ToString("N0", idID);
                lblTotalItem.Font = new Font("Courier New", 9, FontStyle.Regular);
                lblTotalItem.AutoSize = false;
                lblTotalItem.TextAlign = ContentAlignment.MiddleRight;
                lblTotalItem.Size = new Size(100, 18);
                lblTotalItem.Location = new Point(pnlItem.Width - 105, 18);

                pnlItem.Controls.Add(lblNama);
                pnlItem.Controls.Add(lblHitung);
                pnlItem.Controls.Add(lblTotalItem);

                flowLayoutPanel1.Controls.Add(pnlItem);
            }
        }

        private void LoadTotals()
        {
            CultureInfo idID = new CultureInfo("id-ID");

            //lblSubtotal.Text = "Rp. " + _subtotal.ToString("N0", idID);
            lblDPP.Text = "Rp. " + _subtotal.ToString("N0", idID);
            lblPajak.Text = "Rp. " + _pajak.ToString("N0", idID);
            lblTotalBelanja.Text = "Rp. " + _total.ToString("N0", idID);

            lblJenisPembayaran.Text = _metodeBayar;
            lblNominalDibayarkan.Text = "Rp. " + _bayar.ToString("N0", idID);

            if (_metodeBayar == "Tunai")
            {
                lblKembali.Text = "Kembali";
                lblNominalKembali.Text = "Rp. " + _kembali.ToString("N0", idID);
            }
            else
            {
                lblKembali.Text = "Kembali";
                lblNominalKembali.Text = "Rp. 0";
            }
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void lblNominalKembali_Click(object sender, EventArgs e)
        {

        }
    }
}