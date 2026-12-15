namespace Nocturnia.Forms.Modals
{
    partial class EmployeeEditorModal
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
            lblHeader = new System.Windows.Forms.Label();
            pnlContent = new System.Windows.Forms.Panel();
            pnlFooter = new System.Windows.Forms.Panel();
            btnCancel = new System.Windows.Forms.Button();
            pnlFooterSpacer = new System.Windows.Forms.Panel();
            btnSave = new System.Windows.Forms.Button();
            tlpFields = new System.Windows.Forms.TableLayoutPanel();
            lblFirstName = new System.Windows.Forms.Label();
            txtFirstName = new System.Windows.Forms.TextBox();
            lblLastName = new System.Windows.Forms.Label();
            txtLastName = new System.Windows.Forms.TextBox();
            lblPhone = new System.Windows.Forms.Label();
            txtPhone = new System.Windows.Forms.TextBox();
            lblEmail = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            lblRole = new System.Windows.Forms.Label();
            cmbRole = new System.Windows.Forms.ComboBox();
            lblHireDate = new System.Windows.Forms.Label();
            dtpHire = new System.Windows.Forms.DateTimePicker();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            chkActive = new System.Windows.Forms.CheckBox();
            pnlContent.SuspendLayout();
            pnlFooter.SuspendLayout();
            tlpFields.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = false;
            lblHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblHeader.Location = new System.Drawing.Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            lblHeader.Size = new System.Drawing.Size(544, 52);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Personel";
            lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            pnlContent.Controls.Add(tlpFields);
            pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(0, 52);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new System.Windows.Forms.Padding(22, 16, 22, 8);
            pnlContent.Size = new System.Drawing.Size(544, 367);
            pnlContent.TabIndex = 1;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(pnlFooterSpacer);
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlFooter.Location = new System.Drawing.Point(0, 419);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            pnlFooter.Size = new System.Drawing.Size(544, 62);
            pnlFooter.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.AutoSize = true;
            btnCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnCancel.Dock = System.Windows.Forms.DockStyle.Right;
            btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnCancel.Location = new System.Drawing.Point(338, 12);
            btnCancel.Margin = new System.Windows.Forms.Padding(0);
            btnCancel.MinimumSize = new System.Drawing.Size(0, 34);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnCancel.Size = new System.Drawing.Size(84, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Vazgeç";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // pnlFooterSpacer
            // 
            pnlFooterSpacer.BackColor = System.Drawing.Color.Transparent;
            pnlFooterSpacer.Dock = System.Windows.Forms.DockStyle.Right;
            pnlFooterSpacer.Location = new System.Drawing.Point(422, 12);
            pnlFooterSpacer.Name = "pnlFooterSpacer";
            pnlFooterSpacer.Size = new System.Drawing.Size(8, 38);
            pnlFooterSpacer.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.AutoSize = true;
            btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSave.Dock = System.Windows.Forms.DockStyle.Right;
            btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnSave.FlatAppearance.BorderSize = 1;
            btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnSave.Location = new System.Drawing.Point(430, 12);
            btnSave.Margin = new System.Windows.Forms.Padding(0);
            btnSave.MinimumSize = new System.Drawing.Size(0, 34);
            btnSave.Name = "btnSave";
            btnSave.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnSave.Size = new System.Drawing.Size(98, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // tlpFields
            // 
            tlpFields.AutoSize = true;
            tlpFields.BackColor = System.Drawing.Color.Transparent;
            tlpFields.ColumnCount = 2;
            tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpFields.Controls.Add(lblFirstName, 0, 0);
            tlpFields.Controls.Add(txtFirstName, 1, 0);
            tlpFields.Controls.Add(lblLastName, 0, 1);
            tlpFields.Controls.Add(txtLastName, 1, 1);
            tlpFields.Controls.Add(lblPhone, 0, 2);
            tlpFields.Controls.Add(txtPhone, 1, 2);
            tlpFields.Controls.Add(lblEmail, 0, 3);
            tlpFields.Controls.Add(txtEmail, 1, 3);
            tlpFields.Controls.Add(lblRole, 0, 4);
            tlpFields.Controls.Add(cmbRole, 1, 4);
            tlpFields.Controls.Add(lblHireDate, 0, 5);
            tlpFields.Controls.Add(dtpHire, 1, 5);
            tlpFields.Controls.Add(lblPassword, 0, 6);
            tlpFields.Controls.Add(txtPassword, 1, 6);
            tlpFields.Controls.Add(chkActive, 1, 7);
            tlpFields.Dock = System.Windows.Forms.DockStyle.Top;
            tlpFields.Location = new System.Drawing.Point(22, 16);
            tlpFields.Name = "tlpFields";
            tlpFields.RowCount = 8;
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.Size = new System.Drawing.Size(480, 320);
            tlpFields.TabIndex = 0;
            // 
            // lblFirstName
            // 
            lblFirstName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblFirstName.AutoSize = true;
            lblFirstName.BackColor = System.Drawing.Color.Transparent;
            lblFirstName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblFirstName.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "Ad";
            // 
            // txtFirstName
            // 
            txtFirstName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtFirstName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtFirstName.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new System.Drawing.Size(260, 25);
            txtFirstName.TabIndex = 1;
            // 
            // lblLastName
            // 
            lblLastName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblLastName.AutoSize = true;
            lblLastName.BackColor = System.Drawing.Color.Transparent;
            lblLastName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblLastName.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblLastName.Name = "lblLastName";
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Soyad";
            // 
            // txtLastName
            // 
            txtLastName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtLastName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtLastName.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new System.Drawing.Size(260, 25);
            txtLastName.TabIndex = 3;
            // 
            // lblPhone
            // 
            lblPhone.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblPhone.AutoSize = true;
            lblPhone.BackColor = System.Drawing.Color.Transparent;
            lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblPhone.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblPhone.Name = "lblPhone";
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Telefon";
            // 
            // txtPhone
            // 
            txtPhone.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtPhone.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new System.Drawing.Size(260, 25);
            txtPhone.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.BackColor = System.Drawing.Color.Transparent;
            lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblEmail.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblEmail.Name = "lblEmail";
            lblEmail.TabIndex = 6;
            lblEmail.Text = "E-posta (giriş)";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtEmail.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new System.Drawing.Size(260, 25);
            txtEmail.TabIndex = 7;
            // 
            // lblRole
            // 
            lblRole.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblRole.AutoSize = true;
            lblRole.BackColor = System.Drawing.Color.Transparent;
            lblRole.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblRole.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblRole.Name = "lblRole";
            lblRole.TabIndex = 8;
            lblRole.Text = "Rol";
            // 
            // cmbRole
            // 
            cmbRole.Anchor = System.Windows.Forms.AnchorStyles.Left;
            cmbRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            cmbRole.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new System.Drawing.Size(260, 25);
            cmbRole.TabIndex = 9;
            // 
            // lblHireDate
            // 
            lblHireDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblHireDate.AutoSize = true;
            lblHireDate.BackColor = System.Drawing.Color.Transparent;
            lblHireDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblHireDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblHireDate.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblHireDate.Name = "lblHireDate";
            lblHireDate.TabIndex = 10;
            lblHireDate.Text = "İşe giriş";
            // 
            // dtpHire
            // 
            dtpHire.Anchor = System.Windows.Forms.AnchorStyles.Left;
            dtpHire.CustomFormat = "dd.MM.yyyy";
            dtpHire.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpHire.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            dtpHire.Name = "dtpHire";
            dtpHire.Size = new System.Drawing.Size(140, 25);
            dtpHire.TabIndex = 11;
            // 
            // lblPassword
            // 
            lblPassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblPassword.AutoSize = true;
            lblPassword.BackColor = System.Drawing.Color.Transparent;
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblPassword.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblPassword.Name = "lblPassword";
            lblPassword.TabIndex = 12;
            lblPassword.Text = "Parola";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtPassword.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "En az 8 karakter, harf ve rakam";
            txtPassword.Size = new System.Drawing.Size(260, 25);
            txtPassword.TabIndex = 13;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkActive
            // 
            chkActive.Anchor = System.Windows.Forms.AnchorStyles.Left;
            chkActive.AutoSize = true;
            chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            chkActive.Checked = true;
            chkActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            chkActive.Name = "chkActive";
            chkActive.TabIndex = 14;
            chkActive.Text = "Aktif (giriş yapabilir)";
            // 
            // EmployeeEditorModal
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(544, 521);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(480, 320);
            Name = "EmployeeEditorModal";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Personel";
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlFooterSpacer;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblHireDate;
        private System.Windows.Forms.DateTimePicker dtpHire;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkActive;
    }
}
