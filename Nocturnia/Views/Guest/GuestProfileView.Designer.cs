namespace Nocturnia.Views.Guest
{
    partial class GuestProfileView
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
            flpCards = new System.Windows.Forms.FlowLayoutPanel();
            pnlProfileCard = new System.Windows.Forms.Panel();
            flpProfile = new System.Windows.Forms.FlowLayoutPanel();
            lblProfileTitle = new System.Windows.Forms.Label();
            lblFirstName = new System.Windows.Forms.Label();
            txtFirstName = new System.Windows.Forms.TextBox();
            lblLastName = new System.Windows.Forms.Label();
            txtLastName = new System.Windows.Forms.TextBox();
            lblPhone = new System.Windows.Forms.Label();
            txtPhone = new System.Windows.Forms.TextBox();
            lblEmail = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            btnSaveProfile = new System.Windows.Forms.Button();
            pnlPasswordCard = new System.Windows.Forms.Panel();
            flpPassword = new System.Windows.Forms.FlowLayoutPanel();
            lblPasswordTitle = new System.Windows.Forms.Label();
            lblCurrentPassword = new System.Windows.Forms.Label();
            txtCurrentPassword = new System.Windows.Forms.TextBox();
            lblNewPassword = new System.Windows.Forms.Label();
            txtNewPassword = new System.Windows.Forms.TextBox();
            lblConfirmPassword = new System.Windows.Forms.Label();
            txtConfirmPassword = new System.Windows.Forms.TextBox();
            btnChangePassword = new System.Windows.Forms.Button();
            pnlBody.SuspendLayout();
            flpCards.SuspendLayout();
            pnlProfileCard.SuspendLayout();
            flpProfile.SuspendLayout();
            pnlPasswordCard.SuspendLayout();
            flpPassword.SuspendLayout();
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
            lblTitle.Text = "Profilim";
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
            lblDescription.Text = "İletişim bilgilerinizi güncelleyin. Giriş e-postanız değiştirilemez.";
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
            pnlBody.Controls.Add(flpCards);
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
            // flpCards
            // 
            flpCards.AutoScroll = true;
            flpCards.BackColor = System.Drawing.Color.Transparent;
            flpCards.Controls.Add(pnlProfileCard);
            flpCards.Controls.Add(pnlPasswordCard);
            flpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            flpCards.Name = "flpCards";
            flpCards.TabIndex = 20;
            // 
            // pnlProfileCard
            // 
            pnlProfileCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            pnlProfileCard.Controls.Add(flpProfile);
            pnlProfileCard.Margin = new System.Windows.Forms.Padding(0, 0, 18, 18);
            pnlProfileCard.Name = "pnlProfileCard";
            pnlProfileCard.Padding = new System.Windows.Forms.Padding(24);
            pnlProfileCard.Size = new System.Drawing.Size(380, 400);
            pnlProfileCard.TabIndex = 21;
            // 
            // flpProfile
            // 
            flpProfile.BackColor = System.Drawing.Color.Transparent;
            flpProfile.Controls.Add(lblProfileTitle);
            flpProfile.Controls.Add(lblFirstName);
            flpProfile.Controls.Add(txtFirstName);
            flpProfile.Controls.Add(lblLastName);
            flpProfile.Controls.Add(txtLastName);
            flpProfile.Controls.Add(lblPhone);
            flpProfile.Controls.Add(txtPhone);
            flpProfile.Controls.Add(lblEmail);
            flpProfile.Controls.Add(txtEmail);
            flpProfile.Controls.Add(btnSaveProfile);
            flpProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            flpProfile.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flpProfile.Margin = new System.Windows.Forms.Padding(0);
            flpProfile.Name = "flpProfile";
            flpProfile.TabIndex = 10;
            flpProfile.WrapContents = false;
            // 
            // lblProfileTitle
            // 
            lblProfileTitle.AutoSize = true;
            lblProfileTitle.BackColor = System.Drawing.Color.Transparent;
            lblProfileTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblProfileTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblProfileTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            lblProfileTitle.Name = "lblProfileTitle";
            lblProfileTitle.TabIndex = 0;
            lblProfileTitle.Text = "Kişisel bilgiler";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.BackColor = System.Drawing.Color.Transparent;
            lblFirstName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblFirstName.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.TabIndex = 1;
            lblFirstName.Text = "Ad";
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtFirstName.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtFirstName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new System.Drawing.Size(300, 25);
            txtFirstName.Size = new System.Drawing.Size(300, 25);
            txtFirstName.TabIndex = 2;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.BackColor = System.Drawing.Color.Transparent;
            lblLastName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblLastName.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            lblLastName.Name = "lblLastName";
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Soyad";
            // 
            // txtLastName
            // 
            txtLastName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtLastName.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtLastName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new System.Drawing.Size(300, 25);
            txtLastName.Size = new System.Drawing.Size(300, 25);
            txtLastName.TabIndex = 4;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.BackColor = System.Drawing.Color.Transparent;
            lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblPhone.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            lblPhone.Name = "lblPhone";
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Telefon";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtPhone.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtPhone.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new System.Drawing.Size(300, 25);
            txtPhone.Size = new System.Drawing.Size(300, 25);
            txtPhone.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = System.Drawing.Color.Transparent;
            lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblEmail.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            lblEmail.Name = "lblEmail";
            lblEmail.TabIndex = 7;
            lblEmail.Text = "E-posta";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtEmail.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtEmail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new System.Drawing.Size(300, 25);
            txtEmail.Size = new System.Drawing.Size(300, 25);
            txtEmail.TabIndex = 8;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.AutoSize = true;
            btnSaveProfile.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnSaveProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnSaveProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSaveProfile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnSaveProfile.FlatAppearance.BorderSize = 1;
            btnSaveProfile.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnSaveProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnSaveProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnSaveProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnSaveProfile.Margin = new System.Windows.Forms.Padding(0, 16, 0, 0);
            btnSaveProfile.MinimumSize = new System.Drawing.Size(0, 34);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnSaveProfile.TabIndex = 9;
            btnSaveProfile.Text = "Bilgileri Kaydet";
            btnSaveProfile.UseVisualStyleBackColor = false;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // pnlPasswordCard
            // 
            pnlPasswordCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            pnlPasswordCard.Controls.Add(flpPassword);
            pnlPasswordCard.Margin = new System.Windows.Forms.Padding(0, 0, 18, 18);
            pnlPasswordCard.Name = "pnlPasswordCard";
            pnlPasswordCard.Padding = new System.Windows.Forms.Padding(24);
            pnlPasswordCard.Size = new System.Drawing.Size(380, 400);
            pnlPasswordCard.TabIndex = 22;
            // 
            // flpPassword
            // 
            flpPassword.BackColor = System.Drawing.Color.Transparent;
            flpPassword.Controls.Add(lblPasswordTitle);
            flpPassword.Controls.Add(lblCurrentPassword);
            flpPassword.Controls.Add(txtCurrentPassword);
            flpPassword.Controls.Add(lblNewPassword);
            flpPassword.Controls.Add(txtNewPassword);
            flpPassword.Controls.Add(lblConfirmPassword);
            flpPassword.Controls.Add(txtConfirmPassword);
            flpPassword.Controls.Add(btnChangePassword);
            flpPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            flpPassword.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flpPassword.Margin = new System.Windows.Forms.Padding(0);
            flpPassword.Name = "flpPassword";
            flpPassword.TabIndex = 19;
            flpPassword.WrapContents = false;
            // 
            // lblPasswordTitle
            // 
            lblPasswordTitle.AutoSize = true;
            lblPasswordTitle.BackColor = System.Drawing.Color.Transparent;
            lblPasswordTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblPasswordTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblPasswordTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            lblPasswordTitle.Name = "lblPasswordTitle";
            lblPasswordTitle.TabIndex = 11;
            lblPasswordTitle.Text = "Parola değiştir";
            // 
            // lblCurrentPassword
            // 
            lblCurrentPassword.AutoSize = true;
            lblCurrentPassword.BackColor = System.Drawing.Color.Transparent;
            lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblCurrentPassword.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            lblCurrentPassword.Name = "lblCurrentPassword";
            lblCurrentPassword.TabIndex = 12;
            lblCurrentPassword.Text = "Mevcut parola";
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtCurrentPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtCurrentPassword.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtCurrentPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new System.Drawing.Size(300, 25);
            txtCurrentPassword.Size = new System.Drawing.Size(300, 25);
            txtCurrentPassword.TabIndex = 13;
            txtCurrentPassword.UseSystemPasswordChar = true;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.BackColor = System.Drawing.Color.Transparent;
            lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblNewPassword.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.TabIndex = 14;
            lblNewPassword.Text = "Yeni parola";
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtNewPassword.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtNewPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PlaceholderText = "En az 8 karakter, harf ve rakam";
            txtNewPassword.Size = new System.Drawing.Size(300, 25);
            txtNewPassword.Size = new System.Drawing.Size(300, 25);
            txtNewPassword.TabIndex = 15;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblConfirmPassword.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.TabIndex = 16;
            lblConfirmPassword.Text = "Yeni parola (tekrar)";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtConfirmPassword.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtConfirmPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new System.Drawing.Size(300, 25);
            txtConfirmPassword.Size = new System.Drawing.Size(300, 25);
            txtConfirmPassword.TabIndex = 17;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnChangePassword
            // 
            btnChangePassword.AutoSize = true;
            btnChangePassword.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnChangePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            btnChangePassword.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnChangePassword.FlatAppearance.BorderSize = 1;
            btnChangePassword.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnChangePassword.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnChangePassword.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnChangePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnChangePassword.Margin = new System.Windows.Forms.Padding(0, 16, 0, 0);
            btnChangePassword.MinimumSize = new System.Drawing.Size(0, 34);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnChangePassword.TabIndex = 18;
            btnChangePassword.Text = "Parolayı Değiştir";
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // GuestProfileView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "GuestProfileView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += GuestProfileView_Load;
            pnlBody.ResumeLayout(false);
            flpCards.ResumeLayout(false);
            flpCards.PerformLayout();
            pnlProfileCard.ResumeLayout(false);
            flpProfile.ResumeLayout(false);
            flpProfile.PerformLayout();
            pnlPasswordCard.ResumeLayout(false);
            flpPassword.ResumeLayout(false);
            flpPassword.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel flpCards;
        private System.Windows.Forms.Panel pnlProfileCard;
        private System.Windows.Forms.FlowLayoutPanel flpProfile;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.Panel pnlPasswordCard;
        private System.Windows.Forms.FlowLayoutPanel flpPassword;
        private System.Windows.Forms.Label lblPasswordTitle;
        private System.Windows.Forms.Label lblCurrentPassword;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnChangePassword;
    }
}
