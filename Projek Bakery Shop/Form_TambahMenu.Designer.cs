namespace Projek_Bakery_Shop
{
    partial class Form_TambahMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_TambahMenu));
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTambahMenu = new System.Windows.Forms.Label();
            this.lbDsh = new System.Windows.Forms.Label();
            this.lbLogout = new System.Windows.Forms.Label();
            this.lbLapor = new System.Windows.Forms.Label();
            this.lbTrans = new System.Windows.Forms.Label();
            this.lbDatMas = new System.Windows.Forms.Label();
            this.lbGreet = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.btnBatal = new Guna.UI2.WinForms.Guna2Button();
            this.btnSimpan = new Guna.UI2.WinForms.Guna2Button();
            this.btnCariGambar = new Guna.UI2.WinForms.Guna2Button();
            this.label5 = new System.Windows.Forms.Label();
            this.picMenu = new Guna.UI2.WinForms.Guna2PictureBox();
            this.txtDeskripsi = new Guna.UI2.WinForms.Guna2TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtHPP = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.txtHargaJual = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNamaProduk = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.guna2GroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHPP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHargaJual)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.OldLace;
            this.panel2.Controls.Add(this.lblTambahMenu);
            this.panel2.Controls.Add(this.lbDsh);
            this.panel2.Controls.Add(this.lbLogout);
            this.panel2.Controls.Add(this.lbLapor);
            this.panel2.Controls.Add(this.lbTrans);
            this.panel2.Controls.Add(this.lbDatMas);
            this.panel2.Controls.Add(this.lbGreet);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(168, 1033);
            this.panel2.TabIndex = 3;
            // 
            // lblTambahMenu
            // 
            this.lblTambahMenu.AutoSize = true;
            this.lblTambahMenu.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTambahMenu.Location = new System.Drawing.Point(21, 320);
            this.lblTambahMenu.Name = "lblTambahMenu";
            this.lblTambahMenu.Size = new System.Drawing.Size(126, 23);
            this.lblTambahMenu.TabIndex = 13;
            this.lblTambahMenu.Text = "Tambah Menu";
            this.lblTambahMenu.Click += new System.EventHandler(this.lblTambahMenu_Click);
            // 
            // lbDsh
            // 
            this.lbDsh.AutoSize = true;
            this.lbDsh.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDsh.Location = new System.Drawing.Point(47, 192);
            this.lbDsh.Name = "lbDsh";
            this.lbDsh.Size = new System.Drawing.Size(99, 23);
            this.lbDsh.TabIndex = 11;
            this.lbDsh.Text = "Dashboard";
            this.lbDsh.Click += new System.EventHandler(this.lbDsh_Click);
            // 
            // lbLogout
            // 
            this.lbLogout.AutoSize = true;
            this.lbLogout.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLogout.Location = new System.Drawing.Point(51, 404);
            this.lbLogout.Name = "lbLogout";
            this.lbLogout.Size = new System.Drawing.Size(69, 23);
            this.lbLogout.TabIndex = 10;
            this.lbLogout.Text = "Logout";
            this.lbLogout.Click += new System.EventHandler(this.lbLogout_Click);
            // 
            // lbLapor
            // 
            this.lbLapor.AutoSize = true;
            this.lbLapor.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLapor.Location = new System.Drawing.Point(51, 359);
            this.lbLapor.Name = "lbLapor";
            this.lbLapor.Size = new System.Drawing.Size(76, 23);
            this.lbLapor.TabIndex = 9;
            this.lbLapor.Text = "Laporan";
            this.lbLapor.Click += new System.EventHandler(this.lbLapor_Click);
            // 
            // lbTrans
            // 
            this.lbTrans.AutoSize = true;
            this.lbTrans.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTrans.Location = new System.Drawing.Point(51, 235);
            this.lbTrans.Name = "lbTrans";
            this.lbTrans.Size = new System.Drawing.Size(85, 23);
            this.lbTrans.TabIndex = 8;
            this.lbTrans.Text = "Transaksi";
            this.lbTrans.Click += new System.EventHandler(this.lbTrans_Click);
            // 
            // lbDatMas
            // 
            this.lbDatMas.AutoSize = true;
            this.lbDatMas.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDatMas.Location = new System.Drawing.Point(51, 276);
            this.lbDatMas.Name = "lbDatMas";
            this.lbDatMas.Size = new System.Drawing.Size(87, 23);
            this.lbDatMas.TabIndex = 7;
            this.lbDatMas.Text = "Stok Roti";
            this.lbDatMas.Click += new System.EventHandler(this.lbDatMas_Click);
            // 
            // lbGreet
            // 
            this.lbGreet.AutoSize = true;
            this.lbGreet.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGreet.Location = new System.Drawing.Point(35, 132);
            this.lbGreet.Name = "lbGreet";
            this.lbGreet.Size = new System.Drawing.Size(112, 23);
            this.lbGreet.TabIndex = 1;
            this.lbGreet.Text = "Halo, Admin";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(27, 12);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(125, 103);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2GroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox1.BorderColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox1.BorderRadius = 26;
            this.guna2GroupBox1.Controls.Add(this.dgvMenu);
            this.guna2GroupBox1.Controls.Add(this.btnBatal);
            this.guna2GroupBox1.Controls.Add(this.btnSimpan);
            this.guna2GroupBox1.Controls.Add(this.btnCariGambar);
            this.guna2GroupBox1.Controls.Add(this.label5);
            this.guna2GroupBox1.Controls.Add(this.picMenu);
            this.guna2GroupBox1.Controls.Add(this.txtDeskripsi);
            this.guna2GroupBox1.Controls.Add(this.label4);
            this.guna2GroupBox1.Controls.Add(this.txtHPP);
            this.guna2GroupBox1.Controls.Add(this.label3);
            this.guna2GroupBox1.Controls.Add(this.txtHargaJual);
            this.guna2GroupBox1.Controls.Add(this.label2);
            this.guna2GroupBox1.Controls.Add(this.txtNamaProduk);
            this.guna2GroupBox1.Controls.Add(this.label1);
            this.guna2GroupBox1.CustomBorderColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox1.FillColor = System.Drawing.Color.SeaShell;
            this.guna2GroupBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
            this.guna2GroupBox1.Location = new System.Drawing.Point(291, 132);
            this.guna2GroupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(1561, 857);
            this.guna2GroupBox1.TabIndex = 4;
            // 
            // dgvMenu
            // 
            this.dgvMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMenu.Location = new System.Drawing.Point(901, 93);
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.RowHeadersWidth = 51;
            this.dgvMenu.RowTemplate.Height = 24;
            this.dgvMenu.Size = new System.Drawing.Size(623, 189);
            this.dgvMenu.TabIndex = 18;
            this.dgvMenu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMenu_CellClick);
            // 
            // btnBatal
            // 
            this.btnBatal.BorderRadius = 5;
            this.btnBatal.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBatal.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBatal.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBatal.FillColor = System.Drawing.Color.BurlyWood;
            this.btnBatal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBatal.ForeColor = System.Drawing.Color.Black;
            this.btnBatal.Location = new System.Drawing.Point(362, 720);
            this.btnBatal.Margin = new System.Windows.Forms.Padding(4);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(240, 55);
            this.btnBatal.TabIndex = 17;
            this.btnBatal.Text = "Batal";
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // btnSimpan
            // 
            this.btnSimpan.BorderRadius = 5;
            this.btnSimpan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSimpan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSimpan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSimpan.FillColor = System.Drawing.Color.BurlyWood;
            this.btnSimpan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSimpan.ForeColor = System.Drawing.Color.Black;
            this.btnSimpan.Location = new System.Drawing.Point(73, 720);
            this.btnSimpan.Margin = new System.Windows.Forms.Padding(4);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(240, 55);
            this.btnSimpan.TabIndex = 16;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnCariGambar
            // 
            this.btnCariGambar.BorderRadius = 5;
            this.btnCariGambar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCariGambar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCariGambar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCariGambar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCariGambar.FillColor = System.Drawing.Color.BurlyWood;
            this.btnCariGambar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCariGambar.ForeColor = System.Drawing.Color.Black;
            this.btnCariGambar.Location = new System.Drawing.Point(1113, 735);
            this.btnCariGambar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCariGambar.Name = "btnCariGambar";
            this.btnCariGambar.Size = new System.Drawing.Size(240, 55);
            this.btnCariGambar.TabIndex = 15;
            this.btnCariGambar.Text = "Cari Gambar";
            this.btnCariGambar.Click += new System.EventHandler(this.btnCariGambar_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1107, 305);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(228, 37);
            this.label5.TabIndex = 14;
            this.label5.Text = "Preview Gambar";
            // 
            // picMenu
            // 
            this.picMenu.BorderRadius = 15;
            this.picMenu.ImageRotate = 0F;
            this.picMenu.Location = new System.Drawing.Point(901, 348);
            this.picMenu.Margin = new System.Windows.Forms.Padding(4);
            this.picMenu.Name = "picMenu";
            this.picMenu.Size = new System.Drawing.Size(623, 364);
            this.picMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picMenu.TabIndex = 13;
            this.picMenu.TabStop = false;
            // 
            // txtDeskripsi
            // 
            this.txtDeskripsi.BorderRadius = 5;
            this.txtDeskripsi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDeskripsi.DefaultText = "";
            this.txtDeskripsi.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDeskripsi.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDeskripsi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDeskripsi.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDeskripsi.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDeskripsi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDeskripsi.ForeColor = System.Drawing.Color.Black;
            this.txtDeskripsi.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDeskripsi.Location = new System.Drawing.Point(73, 490);
            this.txtDeskripsi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDeskripsi.Multiline = true;
            this.txtDeskripsi.Name = "txtDeskripsi";
            this.txtDeskripsi.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtDeskripsi.PlaceholderText = "";
            this.txtDeskripsi.SelectedText = "";
            this.txtDeskripsi.Size = new System.Drawing.Size(529, 185);
            this.txtDeskripsi.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(67, 431);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(235, 37);
            this.label4.TabIndex = 8;
            this.label4.Text = "Deskripsi Produk";
            // 
            // txtHPP
            // 
            this.txtHPP.BackColor = System.Drawing.Color.Transparent;
            this.txtHPP.BorderRadius = 5;
            this.txtHPP.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHPP.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHPP.Location = new System.Drawing.Point(73, 348);
            this.txtHPP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtHPP.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.txtHPP.Name = "txtHPP";
            this.txtHPP.Size = new System.Drawing.Size(529, 44);
            this.txtHPP.TabIndex = 7;
            this.txtHPP.UpDownButtonFillColor = System.Drawing.Color.BurlyWood;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(67, 308);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 37);
            this.label3.TabIndex = 6;
            this.label3.Text = "HPP";
            // 
            // txtHargaJual
            // 
            this.txtHargaJual.BackColor = System.Drawing.Color.Transparent;
            this.txtHargaJual.BorderRadius = 5;
            this.txtHargaJual.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHargaJual.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHargaJual.Location = new System.Drawing.Point(73, 229);
            this.txtHargaJual.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtHargaJual.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.txtHargaJual.Name = "txtHargaJual";
            this.txtHargaJual.Size = new System.Drawing.Size(529, 44);
            this.txtHargaJual.TabIndex = 5;
            this.txtHargaJual.UpDownButtonFillColor = System.Drawing.Color.BurlyWood;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(67, 188);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 37);
            this.label2.TabIndex = 4;
            this.label2.Text = "Harga Jual";
            // 
            // txtNamaProduk
            // 
            this.txtNamaProduk.BorderRadius = 5;
            this.txtNamaProduk.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNamaProduk.DefaultText = "";
            this.txtNamaProduk.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNamaProduk.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNamaProduk.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNamaProduk.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNamaProduk.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNamaProduk.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNamaProduk.ForeColor = System.Drawing.Color.Black;
            this.txtNamaProduk.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNamaProduk.Location = new System.Drawing.Point(73, 103);
            this.txtNamaProduk.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtNamaProduk.Name = "txtNamaProduk";
            this.txtNamaProduk.PlaceholderText = "";
            this.txtNamaProduk.SelectedText = "";
            this.txtNamaProduk.Size = new System.Drawing.Size(529, 44);
            this.txtNamaProduk.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(67, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 37);
            this.label1.TabIndex = 2;
            this.label1.Text = "Nama Produk";
            // 
            // Form_TambahMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.Color.BurlyWood;
            this.BackgroundImage = global::Projek_Bakery_Shop.Properties.Resources.WhatsApp_Image_2025_12_15_at_09_00_27_04be5acf;
            this.ClientSize = new System.Drawing.Size(1899, 1033);
            this.Controls.Add(this.guna2GroupBox1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form_TambahMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form_TambahMenu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_TambahMenu_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.guna2GroupBox1.ResumeLayout(false);
            this.guna2GroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHPP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHargaJual)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTambahMenu;
        private System.Windows.Forms.Label lbDsh;
        private System.Windows.Forms.Label lbLogout;
        private System.Windows.Forms.Label lbLapor;
        private System.Windows.Forms.Label lbTrans;
        private System.Windows.Forms.Label lbDatMas;
        private System.Windows.Forms.Label lbGreet;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtDeskripsi;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2NumericUpDown txtHPP;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2NumericUpDown txtHargaJual;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtNamaProduk;
        private Guna.UI2.WinForms.Guna2Button btnCariGambar;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2PictureBox picMenu;
        private Guna.UI2.WinForms.Guna2Button btnSimpan;
        private Guna.UI2.WinForms.Guna2Button btnBatal;
        private System.Windows.Forms.DataGridView dgvMenu;
    }
}