namespace Nocturnia.Controls.Guest
{
    partial class ServiceCardControl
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnRequest = new System.Windows.Forms.Button();
            lblPrice = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            lblName = new System.Windows.Forms.Label();
            picPhoto = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            SuspendLayout();
            // 
            // btnRequest
            // 
            btnRequest.AutoSize = true;
            btnRequest.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRequest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnRequest.FlatAppearance.BorderSize = 1;
            btnRequest.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnRequest.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRequest.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnRequest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnRequest.Location = new System.Drawing.Point(16, 126);
            btnRequest.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnRequest.MinimumSize = new System.Drawing.Size(0, 34);
            btnRequest.Name = "btnRequest";
            btnRequest.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnRequest.TabIndex = 3;
            btnRequest.Text = "Talep Et";
            btnRequest.UseVisualStyleBackColor = false;
            btnRequest.Click += btnRequest_Click;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.BackColor = System.Drawing.Color.Transparent;
            lblPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            lblPrice.Location = new System.Drawing.Point(16, 96);
            lblPrice.Name = "lblPrice";
            lblPrice.TabIndex = 2;
            lblPrice.Text = "350,00 ₺";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = false;
            lblDescription.BackColor = System.Drawing.Color.Transparent;
            lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblDescription.Location = new System.Drawing.Point(16, 46);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new System.Drawing.Size(228, 44);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Odaya yiyecek ve içecek servisi";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = System.Drawing.Color.Transparent;
            lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblName.Location = new System.Drawing.Point(16, 16);
            lblName.Name = "lblName";
            lblName.TabIndex = 0;
            lblName.Text = "Room Service";
            // 
            // picPhoto
            // 
            picPhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            picPhoto.Location = new System.Drawing.Point(1, 1);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new System.Drawing.Size(258, 130);
            picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picPhoto.TabIndex = 4;
            picPhoto.TabStop = false;
            picPhoto.Visible = false;
            // 
            // ServiceCardControl
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            Controls.Add(btnRequest);
            Controls.Add(lblPrice);
            Controls.Add(lblDescription);
            Controls.Add(lblName);
            Controls.Add(picPhoto);
            DoubleBuffered = true;
            Margin = new System.Windows.Forms.Padding(0, 0, 18, 18);
            Name = "ServiceCardControl";
            Paint += ServiceCardControl_Paint;
            Size = new System.Drawing.Size(260, 172);
            ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnRequest;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.PictureBox picPhoto;
    }
}
