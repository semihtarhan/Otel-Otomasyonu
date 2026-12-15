namespace Nocturnia.Controls.Shared
{
    partial class ShellHeaderControl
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
            lblUser = new System.Windows.Forms.Label();
            lblPageTitle = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // lblUser
            // 
            lblUser.BackColor = System.Drawing.Color.Transparent;
            lblUser.Dock = System.Windows.Forms.DockStyle.Right;
            lblUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblUser.Location = new System.Drawing.Point(668, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(420, 64);
            lblUser.TabIndex = 1;
            lblUser.Text = "Ad Soyad   ·   Rol";
            lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPageTitle
            // 
            lblPageTitle.BackColor = System.Drawing.Color.Transparent;
            lblPageTitle.Dock = System.Windows.Forms.DockStyle.Left;
            lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblPageTitle.Location = new System.Drawing.Point(28, 0);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new System.Drawing.Size(420, 64);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Ekran";
            lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ShellHeaderControl
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            Controls.Add(lblUser);
            Controls.Add(lblPageTitle);
            DoubleBuffered = true;
            Name = "ShellHeaderControl";
            Paint += ShellHeaderControl_Paint;
            Padding = new System.Windows.Forms.Padding(28, 0, 24, 0);
            Size = new System.Drawing.Size(1112, 64);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPageTitle;
    }
}
