namespace Nocturnia.Controls.Staff
{
    partial class RoomTileControl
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
            lblStatus = new System.Windows.Forms.Label();
            lblType = new System.Windows.Forms.Label();
            lblNumber = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = System.Drawing.Color.Transparent;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(185)))), ((int)(((byte)(138)))));
            lblStatus.Location = new System.Drawing.Point(6, 40);
            lblStatus.Name = "lblStatus";
            lblStatus.TabIndex = 2;
            lblStatus.Text = "● Müsait";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.BackColor = System.Drawing.Color.Transparent;
            lblType.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblType.Location = new System.Drawing.Point(58, 13);
            lblType.Name = "lblType";
            lblType.TabIndex = 0;
            lblType.Text = "Deluxe";
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.BackColor = System.Drawing.Color.Transparent;
            lblNumber.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblNumber.Location = new System.Drawing.Point(10, 8);
            lblNumber.Name = "lblNumber";
            lblNumber.TabIndex = 1;
            lblNumber.Text = "101";
            // 
            // RoomTileControl
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            Controls.Add(lblStatus);
            Controls.Add(lblType);
            Controls.Add(lblNumber);
            DoubleBuffered = true;
            Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
            Name = "RoomTileControl";
            Paint += RoomTileControl_Paint;
            Size = new System.Drawing.Size(120, 76);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblNumber;
    }
}
