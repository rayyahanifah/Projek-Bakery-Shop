namespace Projek_Bakery_Shop
{
    partial class UC_CardMenu
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Guna.UI2.WinForms.Guna2Elipse elipseCard;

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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.elipseCard = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.lblNamaMenu = new System.Windows.Forms.Label();
            this.lblDeskripsi = new System.Windows.Forms.Label();
            this.lblHarga = new System.Windows.Forms.Label();
            this.picMenu = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // elipseCard
            // 
            this.elipseCard.BorderRadius = 25;
            this.elipseCard.TargetControl = this;
            // 
            // lblNamaMenu
            // 
            this.lblNamaMenu.AutoSize = true;
            this.lblNamaMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblNamaMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNamaMenu.ForeColor = System.Drawing.Color.Sienna;
            this.lblNamaMenu.Location = new System.Drawing.Point(7, 160);
            this.lblNamaMenu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNamaMenu.Name = "lblNamaMenu";
            this.lblNamaMenu.Size = new System.Drawing.Size(218, 20);
            this.lblNamaMenu.TabIndex = 9;
            this.lblNamaMenu.Text = "Lotus Cream Cromboloni";
            this.lblNamaMenu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNamaMenu.Click += new System.EventHandler(this.Card_Click);
            // 
            // lblDeskripsi
            // 
            this.lblDeskripsi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDeskripsi.Location = new System.Drawing.Point(27, 190);
            this.lblDeskripsi.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeskripsi.Name = "lblDeskripsi";
            this.lblDeskripsi.Size = new System.Drawing.Size(179, 49);
            this.lblDeskripsi.TabIndex = 10;
            this.lblDeskripsi.Text = "Buttery cromboloni filled with smooth caramel cream and topped with crunchy Lotus" +
    " crumble.";
            this.lblDeskripsi.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblDeskripsi.Click += new System.EventHandler(this.Card_Click);
            // 
            // lblHarga
            // 
            this.lblHarga.AutoSize = true;
            this.lblHarga.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblHarga.Font = new System.Drawing.Font("Century Gothic", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHarga.ForeColor = System.Drawing.Color.Sienna;
            this.lblHarga.Location = new System.Drawing.Point(24, 239);
            this.lblHarga.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHarga.Name = "lblHarga";
            this.lblHarga.Size = new System.Drawing.Size(177, 34);
            this.lblHarga.TabIndex = 11;
            this.lblHarga.Text = "Rp29.000,00";
            this.lblHarga.Click += new System.EventHandler(this.Card_Click);
            // 
            // picMenu
            // 
            this.picMenu.BorderRadius = 10;
            this.picMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picMenu.ImageRotate = 0F;
            this.picMenu.Location = new System.Drawing.Point(30, 25);
            this.picMenu.Name = "picMenu";
            this.picMenu.Size = new System.Drawing.Size(176, 117);
            this.picMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picMenu.TabIndex = 12;
            this.picMenu.TabStop = false;
            this.picMenu.Click += new System.EventHandler(this.Card_Click);
            // 
            // UC_CardMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaShell;
            this.Controls.Add(this.picMenu);
            this.Controls.Add(this.lblHarga);
            this.Controls.Add(this.lblDeskripsi);
            this.Controls.Add(this.lblNamaMenu);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "UC_CardMenu";
            this.Size = new System.Drawing.Size(234, 298);
            this.Click += new System.EventHandler(this.Card_Click);
            ((System.ComponentModel.ISupportInitialize)(this.picMenu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNamaMenu;
        private System.Windows.Forms.Label lblDeskripsi;
        private System.Windows.Forms.Label lblHarga;
        private Guna.UI2.WinForms.Guna2PictureBox picMenu;
    }
}
