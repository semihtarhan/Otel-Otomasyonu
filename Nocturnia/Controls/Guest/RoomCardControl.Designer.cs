namespace Nocturnia.Controls.Guest
{
    partial class RoomCardControl
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            btnDetails = new System.Windows.Forms.Button();
            lblTotal = new System.Windows.Forms.Label();
            lblPrice = new System.Windows.Forms.Label();
            lblFacts = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            picPhoto = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            SuspendLayout();
            // 
            // btnDetails
            // 
            btnDetails.AutoSize = true;
            btnDetails.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnDetails.FlatAppearance.BorderSize = 1;
            btnDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnDetails.Location = new System.Drawing.Point(16, 250);
            btnDetails.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnDetails.MinimumSize = new System.Drawing.Size(0, 34);
            btnDetails.Name = "btnDetails";
            btnDetails.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnDetails.TabIndex = 5;
            btnDetails.Text = "İncele ve Rezervasyon Yap";
            btnDetails.UseVisualStyleBackColor = false;
            btnDetails.Click += card_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = System.Drawing.Color.Transparent;
            lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblTotal.Location = new System.Drawing.Point(16, 220);
            lblTotal.Name = "lblTotal";
            lblTotal.TabIndex = 4;
            lblTotal.Text = "3 gece toplam: 7.500,00 ₺";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.BackColor = System.Drawing.Color.Transparent;
            lblPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            lblPrice.Location = new System.Drawing.Point(16, 196);
            lblPrice.Name = "lblPrice";
            lblPrice.TabIndex = 3;
            lblPrice.Text = "2.500,00 ₺ / gece";
            // 
            // lblFacts
            // 
            lblFacts.AutoSize = true;
            lblFacts.BackColor = System.Drawing.Color.Transparent;
            lblFacts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblFacts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblFacts.Location = new System.Drawing.Point(16, 170);
            lblFacts.Name = "lblFacts";
            lblFacts.TabIndex = 2;
            lblFacts.Text = "2 kişilik · 1. kat";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = System.Drawing.Color.Transparent;
            lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblTitle.Location = new System.Drawing.Point(16, 142);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Standard · Oda 101";
            // 
            // picPhoto
            // 
            picPhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            picPhoto.Dock = System.Windows.Forms.DockStyle.Top;
            picPhoto.Location = new System.Drawing.Point(0, 0);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new System.Drawing.Size(280, 130);
            picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picPhoto.TabIndex = 0;
            picPhoto.TabStop = false;
            picPhoto.Paint += picPhoto_Paint;
            picPhoto.Click += card_Click;
            // 
            // RoomCardControl
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            Controls.Add(btnDetails);
            Controls.Add(lblTotal);
            Controls.Add(lblPrice);
            Controls.Add(lblFacts);
            Controls.Add(lblTitle);
            Controls.Add(picPhoto);
            DoubleBuffered = true;
            Margin = new System.Windows.Forms.Padding(0, 0, 18, 18);
            Name = "RoomCardControl";
            Size = new System.Drawing.Size(280, 300);
            ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblFacts;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox picPhoto;
    }
}
