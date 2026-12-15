namespace Nocturnia.Views.Staff
{
    partial class SettingsView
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
            lblTitle = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            pnlToolbar = new System.Windows.Forms.Panel();
            pnlBody = new System.Windows.Forms.Panel();
            lblStatus = new System.Windows.Forms.Label();
            pnlApprovalCard = new System.Windows.Forms.Panel();
            flpSettings = new System.Windows.Forms.FlowLayoutPanel();
            lblApprovalTitle = new System.Windows.Forms.Label();
            rdbAutomatic = new System.Windows.Forms.RadioButton();
            rdbStaffApproval = new System.Windows.Forms.RadioButton();
            lblApprovalHint = new System.Windows.Forms.Label();
            btnSave = new System.Windows.Forms.Button();
            pnlBody.SuspendLayout();
            pnlApprovalCard.SuspendLayout();
            flpSettings.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.BackColor = System.Drawing.Color.Transparent;
            lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblTitle.Location = new System.Drawing.Point(28, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(844, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Ayarlar";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDescription
            // 
            lblDescription.AutoEllipsis = true;
            lblDescription.AutoSize = false;
            lblDescription.BackColor = System.Drawing.Color.Transparent;
            lblDescription.Dock = System.Windows.Forms.DockStyle.Top;
            lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblDescription.Location = new System.Drawing.Point(28, 62);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new System.Drawing.Size(844, 34);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Bu ayarlar tüm kullanıcıları etkiler.";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = System.Drawing.Color.Transparent;
            pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlToolbar.Location = new System.Drawing.Point(28, 96);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new System.Drawing.Size(844, 52);
            pnlToolbar.TabIndex = 2;
            pnlToolbar.Visible = false;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = System.Drawing.Color.Transparent;
            pnlBody.Controls.Add(pnlApprovalCard);
            pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlBody.Location = new System.Drawing.Point(28, 148);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new System.Drawing.Size(844, 406);
            pnlBody.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = System.Drawing.Color.Transparent;
            lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblStatus.Location = new System.Drawing.Point(28, 554);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(844, 30);
            lblStatus.TabIndex = 4;
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlApprovalCard
            // 
            pnlApprovalCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            pnlApprovalCard.Controls.Add(flpSettings);
            pnlApprovalCard.Margin = new System.Windows.Forms.Padding(0, 0, 18, 18);
            pnlApprovalCard.Name = "pnlApprovalCard";
            pnlApprovalCard.Padding = new System.Windows.Forms.Padding(24);
            pnlApprovalCard.Size = new System.Drawing.Size(760, 250);
            pnlApprovalCard.TabIndex = 6;
            // 
            // flpSettings
            // 
            flpSettings.BackColor = System.Drawing.Color.Transparent;
            flpSettings.Controls.Add(lblApprovalTitle);
            flpSettings.Controls.Add(rdbAutomatic);
            flpSettings.Controls.Add(rdbStaffApproval);
            flpSettings.Controls.Add(lblApprovalHint);
            flpSettings.Controls.Add(btnSave);
            flpSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            flpSettings.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flpSettings.Margin = new System.Windows.Forms.Padding(0);
            flpSettings.Name = "flpSettings";
            flpSettings.TabIndex = 5;
            flpSettings.WrapContents = false;
            // 
            // lblApprovalTitle
            // 
            lblApprovalTitle.AutoSize = true;
            lblApprovalTitle.BackColor = System.Drawing.Color.Transparent;
            lblApprovalTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblApprovalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblApprovalTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            lblApprovalTitle.Name = "lblApprovalTitle";
            lblApprovalTitle.TabIndex = 0;
            lblApprovalTitle.Text = "Rezervasyon onay modu";
            // 
            // rdbAutomatic
            // 
            rdbAutomatic.AutoSize = true;
            rdbAutomatic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            rdbAutomatic.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            rdbAutomatic.Name = "rdbAutomatic";
            rdbAutomatic.TabIndex = 1;
            rdbAutomatic.Text = "Otomatik onay: müsaitlik kontrolü başarılıysa misafir rezervasyonu hemen 'Onaylandı' olur.";
            // 
            // rdbStaffApproval
            // 
            rdbStaffApproval.AutoSize = true;
            rdbStaffApproval.Checked = true;
            rdbStaffApproval.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            rdbStaffApproval.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            rdbStaffApproval.Name = "rdbStaffApproval";
            rdbStaffApproval.TabIndex = 2;
            rdbStaffApproval.TabStop = true;
            rdbStaffApproval.Text = "Personel onayı: misafir talebi 'Onay Bekliyor' olur; resepsiyon onaylar veya reddeder.";
            // 
            // lblApprovalHint
            // 
            lblApprovalHint.AutoSize = true;
            lblApprovalHint.BackColor = System.Drawing.Color.Transparent;
            lblApprovalHint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblApprovalHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblApprovalHint.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            lblApprovalHint.Name = "lblApprovalHint";
            lblApprovalHint.TabIndex = 3;
            lblApprovalHint.Text = "Bekleyen talepler oda/tarih kilitlemez. Onay sırasında müsaitlik veritabanında yeniden kontrol edilir.";
            // 
            // btnSave
            // 
            btnSave.AutoSize = true;
            btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnSave.FlatAppearance.BorderSize = 1;
            btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnSave.Margin = new System.Windows.Forms.Padding(0, 16, 0, 0);
            btnSave.MinimumSize = new System.Drawing.Size(0, 34);
            btnSave.Name = "btnSave";
            btnSave.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnSave.TabIndex = 4;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // SettingsView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "SettingsView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += SettingsView_Load;
            pnlBody.ResumeLayout(false);
            pnlApprovalCard.ResumeLayout(false);
            flpSettings.ResumeLayout(false);
            flpSettings.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlApprovalCard;
        private System.Windows.Forms.FlowLayoutPanel flpSettings;
        private System.Windows.Forms.Label lblApprovalTitle;
        private System.Windows.Forms.RadioButton rdbAutomatic;
        private System.Windows.Forms.RadioButton rdbStaffApproval;
        private System.Windows.Forms.Label lblApprovalHint;
        private System.Windows.Forms.Button btnSave;
    }
}
