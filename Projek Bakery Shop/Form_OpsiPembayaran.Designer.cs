namespace Projek_Bakery_Shop
{
    partial class Form_OpsiPembayaran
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
            this.txtCash = new System.Windows.Forms.Button();
            this.btnQris = new System.Windows.Forms.Button();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtCash
            // 
            this.txtCash.Location = new System.Drawing.Point(57, 141);
            this.txtCash.Name = "txtCash";
            this.txtCash.Size = new System.Drawing.Size(111, 108);
            this.txtCash.TabIndex = 0;
            this.txtCash.Text = "Cash";
            this.txtCash.UseVisualStyleBackColor = true;
            this.txtCash.Click += new System.EventHandler(this.txtCash_Click);
            // 
            // btnQris
            // 
            this.btnQris.Location = new System.Drawing.Point(278, 141);
            this.btnQris.Name = "btnQris";
            this.btnQris.Size = new System.Drawing.Size(111, 108);
            this.btnQris.TabIndex = 1;
            this.btnQris.Text = "Qris";
            this.btnQris.UseVisualStyleBackColor = true;
            // 
            // btnTransfer
            // 
            this.btnTransfer.Location = new System.Drawing.Point(503, 141);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(111, 108);
            this.btnTransfer.TabIndex = 2;
            this.btnTransfer.Text = "Transfer";
            this.btnTransfer.UseVisualStyleBackColor = true;
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(696, 410);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.btnQris);
            this.Controls.Add(this.txtCash);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form6";
            this.Text = "Form6";
            this.Load += new System.EventHandler(this.Form6_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button txtCash;
        private System.Windows.Forms.Button btnQris;
        private System.Windows.Forms.Button btnTransfer;
    }
}