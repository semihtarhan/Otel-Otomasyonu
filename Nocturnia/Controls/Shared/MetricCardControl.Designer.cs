namespace Nocturnia.Controls.Shared
{
    partial class MetricCardControl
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
            lblTitle = new System.Windows.Forms.Label();
            lblValue = new System.Windows.Forms.Label();
            lblHint = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = System.Drawing.Color.Transparent;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblTitle.Location = new System.Drawing.Point(18, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BAŞLIK";
            // 
            // lblValue
            // 
            lblValue.AutoSize = true;
            lblValue.BackColor = System.Drawing.Color.Transparent;
            lblValue.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblValue.Location = new System.Drawing.Point(15, 34);
            lblValue.Name = "lblValue";
            lblValue.TabIndex = 1;
            lblValue.Text = "—";
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.BackColor = System.Drawing.Color.Transparent;
            lblHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblHint.Location = new System.Drawing.Point(18, 80);
            lblHint.Name = "lblHint";
            lblHint.TabIndex = 2;
            lblHint.Text = "Açıklama";
            // 
            // MetricCardControl
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            Controls.Add(lblTitle);
            Controls.Add(lblValue);
            Controls.Add(lblHint);
            DoubleBuffered = true;
            Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            Name = "MetricCardControl";
            Paint += MetricCardControl_Paint;
            Padding = new System.Windows.Forms.Padding(18, 14, 18, 12);
            Size = new System.Drawing.Size(210, 112);
            Title = "Başlık";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.Label lblHint;
    }
}
