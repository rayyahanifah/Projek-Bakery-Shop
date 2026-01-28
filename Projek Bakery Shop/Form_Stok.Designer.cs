namespace Projek_Bakery_Shop
{
    partial class Form_Stok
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Stok));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTambahMenu = new System.Windows.Forms.Label();
            this.lbDsh = new System.Windows.Forms.Label();
            this.lbLogout = new System.Windows.Forms.Label();
            this.lbLapor = new System.Windows.Forms.Label();
            this.lbTrans = new System.Windows.Forms.Label();
            this.lbDatMas = new System.Windows.Forms.Label();
            this.lbGreet = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtStokAwal = new System.Windows.Forms.TextBox();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.flpStokRoti = new System.Windows.Forms.FlowLayoutPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnAkhiriHari = new System.Windows.Forms.Button();
            this.cmbId = new System.Windows.Forms.ComboBox();
            this.button4 = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.BurlyWood;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 675);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1440, 203);
            this.panel1.TabIndex = 0;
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
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(157, 675);
            this.panel2.TabIndex = 1;
            // 
            // lblTambahMenu
            // 
            this.lblTambahMenu.AutoSize = true;
            this.lblTambahMenu.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTambahMenu.Location = new System.Drawing.Point(16, 260);
            this.lblTambahMenu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTambahMenu.Name = "lblTambahMenu";
            this.lblTambahMenu.Size = new System.Drawing.Size(108, 19);
            this.lblTambahMenu.TabIndex = 12;
            this.lblTambahMenu.Text = "Tambah Menu";
            this.lblTambahMenu.Click += new System.EventHandler(this.lblTambahMenu_Click);
            // 
            // lbDsh
            // 
            this.lbDsh.AutoSize = true;
            this.lbDsh.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDsh.Location = new System.Drawing.Point(35, 156);
            this.lbDsh.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbDsh.Name = "lbDsh";
            this.lbDsh.Size = new System.Drawing.Size(82, 19);
            this.lbDsh.TabIndex = 11;
            this.lbDsh.Text = "Dashboard";
            this.lbDsh.Click += new System.EventHandler(this.lbDsh_Click);
            // 
            // lbLogout
            // 
            this.lbLogout.AutoSize = true;
            this.lbLogout.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLogout.Location = new System.Drawing.Point(38, 333);
            this.lbLogout.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbLogout.Name = "lbLogout";
            this.lbLogout.Size = new System.Drawing.Size(57, 19);
            this.lbLogout.TabIndex = 10;
            this.lbLogout.Text = "Logout";
            this.lbLogout.Click += new System.EventHandler(this.lbLogout_Click);
            // 
            // lbLapor
            // 
            this.lbLapor.AutoSize = true;
            this.lbLapor.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLapor.Location = new System.Drawing.Point(38, 297);
            this.lbLapor.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbLapor.Name = "lbLapor";
            this.lbLapor.Size = new System.Drawing.Size(65, 19);
            this.lbLapor.TabIndex = 9;
            this.lbLapor.Text = "Laporan";
            this.lbLapor.Click += new System.EventHandler(this.lbLapor_Click);
            // 
            // lbTrans
            // 
            this.lbTrans.AutoSize = true;
            this.lbTrans.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTrans.Location = new System.Drawing.Point(38, 191);
            this.lbTrans.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbTrans.Name = "lbTrans";
            this.lbTrans.Size = new System.Drawing.Size(72, 19);
            this.lbTrans.TabIndex = 8;
            this.lbTrans.Text = "Transaksi";
            this.lbTrans.Click += new System.EventHandler(this.lbTrans_Click);
            // 
            // lbDatMas
            // 
            this.lbDatMas.AutoSize = true;
            this.lbDatMas.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDatMas.Location = new System.Drawing.Point(38, 224);
            this.lbDatMas.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbDatMas.Name = "lbDatMas";
            this.lbDatMas.Size = new System.Drawing.Size(71, 19);
            this.lbDatMas.TabIndex = 7;
            this.lbDatMas.Text = "Stok Roti";
            // 
            // lbGreet
            // 
            this.lbGreet.AutoSize = true;
            this.lbGreet.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGreet.Location = new System.Drawing.Point(26, 107);
            this.lbGreet.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbGreet.Name = "lbGreet";
            this.lbGreet.Size = new System.Drawing.Size(95, 19);
            this.lbGreet.TabIndex = 1;
            this.lbGreet.Text = "Halo, Admin";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(20, 10);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(94, 84);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(58, 144);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "ID";
            // 
            // txtNama
            // 
            this.txtNama.Enabled = false;
            this.txtNama.Location = new System.Drawing.Point(125, 172);
            this.txtNama.Margin = new System.Windows.Forms.Padding(2);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(187, 26);
            this.txtNama.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(58, 175);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Nama";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(58, 211);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 19);
            this.label3.TabIndex = 6;
            this.label3.Text = "Stok";
            // 
            // txtStokAwal
            // 
            this.txtStokAwal.Location = new System.Drawing.Point(125, 209);
            this.txtStokAwal.Margin = new System.Windows.Forms.Padding(2);
            this.txtStokAwal.Name = "txtStokAwal";
            this.txtStokAwal.Size = new System.Drawing.Size(187, 26);
            this.txtStokAwal.TabIndex = 7;
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.Orange;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(61, 309);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(128, 30);
            this.btnEdit.TabIndex = 11;
            this.btnEdit.Text = "EDIT";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Firebrick;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(194, 309);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(118, 30);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Gray;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(61, 344);
            this.btnReset.Margin = new System.Windows.Forms.Padding(2);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(250, 30);
            this.btnReset.TabIndex = 13;
            this.btnReset.Text = "RESET";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // flpStokRoti
            // 
            this.flpStokRoti.AllowDrop = true;
            this.flpStokRoti.AutoScroll = true;
            this.flpStokRoti.BackColor = System.Drawing.Color.FloralWhite;
            this.flpStokRoti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpStokRoti.Location = new System.Drawing.Point(157, 0);
            this.flpStokRoti.Margin = new System.Windows.Forms.Padding(2);
            this.flpStokRoti.Name = "flpStokRoti";
            this.flpStokRoti.Padding = new System.Windows.Forms.Padding(8);
            this.flpStokRoti.Size = new System.Drawing.Size(925, 675);
            this.flpStokRoti.TabIndex = 16;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.OldLace;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.btnAkhiriHari);
            this.panel3.Controls.Add(this.cmbId);
            this.panel3.Controls.Add(this.button4);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.txtNama);
            this.panel3.Controls.Add(this.btnReset);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.btnDelete);
            this.panel3.Controls.Add(this.txtStokAwal);
            this.panel3.Controls.Add(this.btnEdit);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel3.Location = new System.Drawing.Point(1082, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(358, 675);
            this.panel3.TabIndex = 17;
            // 
            // btnAkhiriHari
            // 
            this.btnAkhiriHari.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAkhiriHari.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAkhiriHari.ForeColor = System.Drawing.Color.White;
            this.btnAkhiriHari.Location = new System.Drawing.Point(61, 379);
            this.btnAkhiriHari.Margin = new System.Windows.Forms.Padding(2);
            this.btnAkhiriHari.Name = "btnAkhiriHari";
            this.btnAkhiriHari.Size = new System.Drawing.Size(250, 32);
            this.btnAkhiriHari.TabIndex = 16;
            this.btnAkhiriHari.Text = "END DAY";
            this.btnAkhiriHari.UseVisualStyleBackColor = false;
            this.btnAkhiriHari.Click += new System.EventHandler(this.btnAkhiriHari_Click);
            // 
            // cmbId
            // 
            this.cmbId.FormattingEnabled = true;
            this.cmbId.Location = new System.Drawing.Point(125, 137);
            this.cmbId.Margin = new System.Windows.Forms.Padding(2);
            this.cmbId.Name = "cmbId";
            this.cmbId.Size = new System.Drawing.Size(187, 27);
            this.cmbId.TabIndex = 15;
            this.cmbId.SelectedIndexChanged += new System.EventHandler(this.cmbId_SelectedIndexChanged);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.ForestGreen;
            this.button4.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(61, 274);
            this.button4.Margin = new System.Windows.Forms.Padding(2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(250, 30);
            this.button4.TabIndex = 14;
            this.button4.Text = "SAVE";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // Form_Stok
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1440, 878);
            this.Controls.Add(this.flpStokRoti);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form_Stok";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "4";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbGreet;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtStokAwal;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.FlowLayoutPanel flpStokRoti;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.ComboBox cmbId;
        private System.Windows.Forms.Button btnAkhiriHari;
        private System.Windows.Forms.Label lbDsh;
        private System.Windows.Forms.Label lbLogout;
        private System.Windows.Forms.Label lbLapor;
        private System.Windows.Forms.Label lbTrans;
        private System.Windows.Forms.Label lbDatMas;
        private System.Windows.Forms.Label lblTambahMenu;
    }
}