namespace Nocturnia.Forms.Modals
{
    partial class RoomEditorModal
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
            lblNumber = new System.Windows.Forms.Label();
            txtNumber = new System.Windows.Forms.TextBox();
            lblType = new System.Windows.Forms.Label();
            cmbType = new System.Windows.Forms.ComboBox();
            lblFloor = new System.Windows.Forms.Label();
            nudFloor = new System.Windows.Forms.NumericUpDown();
            lblCapacity = new System.Windows.Forms.Label();
            nudCapacity = new System.Windows.Forms.NumericUpDown();
            chkCustomRate = new System.Windows.Forms.CheckBox();
            lblCustomRate = new System.Windows.Forms.Label();
            nudCustomRate = new System.Windows.Forms.NumericUpDown();
            chkActive = new System.Windows.Forms.CheckBox();
            lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)nudFloor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCustomRate).BeginInit();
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
            lblHeader.Text = "Oda";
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
            tlpFields.Controls.Add(lblNumber, 0, 0);
            tlpFields.Controls.Add(txtNumber, 1, 0);
            tlpFields.Controls.Add(lblType, 0, 1);
            tlpFields.Controls.Add(cmbType, 1, 1);
            tlpFields.Controls.Add(lblFloor, 0, 2);
            tlpFields.Controls.Add(nudFloor, 1, 2);
            tlpFields.Controls.Add(lblCapacity, 0, 3);
            tlpFields.Controls.Add(nudCapacity, 1, 3);
            tlpFields.Controls.Add(chkCustomRate, 1, 4);
            tlpFields.Controls.Add(lblCustomRate, 0, 5);
            tlpFields.Controls.Add(nudCustomRate, 1, 5);
            tlpFields.Controls.Add(chkActive, 1, 6);
            tlpFields.Controls.Add(lblHint, 1, 7);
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
            // lblNumber
            // 
            lblNumber.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblNumber.AutoSize = true;
            lblNumber.BackColor = System.Drawing.Color.Transparent;
            lblNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblNumber.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblNumber.Name = "lblNumber";
            lblNumber.TabIndex = 0;
            lblNumber.Text = "Oda numarası";
            // 
            // txtNumber
            // 
            txtNumber.Anchor = System.Windows.Forms.AnchorStyles.Left;
            txtNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtNumber.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new System.Drawing.Size(140, 25);
            txtNumber.TabIndex = 1;
            // 
            // lblType
            // 
            lblType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblType.AutoSize = true;
            lblType.BackColor = System.Drawing.Color.Transparent;
            lblType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblType.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblType.Name = "lblType";
            lblType.TabIndex = 2;
            lblType.Text = "Kategori";
            // 
            // cmbType
            // 
            cmbType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            cmbType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            cmbType.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            cmbType.Name = "cmbType";
            cmbType.Size = new System.Drawing.Size(240, 25);
            cmbType.TabIndex = 3;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            // 
            // lblFloor
            // 
            lblFloor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblFloor.AutoSize = true;
            lblFloor.BackColor = System.Drawing.Color.Transparent;
            lblFloor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblFloor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblFloor.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblFloor.Name = "lblFloor";
            lblFloor.TabIndex = 4;
            lblFloor.Text = "Kat";
            // 
            // nudFloor
            // 
            nudFloor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            nudFloor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            nudFloor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudFloor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            nudFloor.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            nudFloor.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudFloor.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudFloor.Name = "nudFloor";
            nudFloor.Size = new System.Drawing.Size(90, 25);
            nudFloor.TabIndex = 5;
            nudFloor.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblCapacity
            // 
            lblCapacity.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblCapacity.AutoSize = true;
            lblCapacity.BackColor = System.Drawing.Color.Transparent;
            lblCapacity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCapacity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblCapacity.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.TabIndex = 6;
            lblCapacity.Text = "Kapasite (kişi)";
            // 
            // nudCapacity
            // 
            nudCapacity.Anchor = System.Windows.Forms.AnchorStyles.Left;
            nudCapacity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            nudCapacity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudCapacity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            nudCapacity.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            nudCapacity.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCapacity.Name = "nudCapacity";
            nudCapacity.Size = new System.Drawing.Size(90, 25);
            nudCapacity.TabIndex = 7;
            nudCapacity.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // chkCustomRate
            // 
            chkCustomRate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            chkCustomRate.AutoSize = true;
            chkCustomRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            chkCustomRate.Name = "chkCustomRate";
            chkCustomRate.TabIndex = 8;
            chkCustomRate.Text = "Odaya özel fiyat uygula";
            chkCustomRate.CheckedChanged += chkCustomRate_CheckedChanged;
            // 
            // lblCustomRate
            // 
            lblCustomRate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblCustomRate.AutoSize = true;
            lblCustomRate.BackColor = System.Drawing.Color.Transparent;
            lblCustomRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCustomRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblCustomRate.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblCustomRate.Name = "lblCustomRate";
            lblCustomRate.TabIndex = 9;
            lblCustomRate.Text = "Özel gecelik fiyat";
            // 
            // nudCustomRate
            // 
            nudCustomRate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            nudCustomRate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            nudCustomRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudCustomRate.DecimalPlaces = 2;
            nudCustomRate.Enabled = false;
            nudCustomRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            nudCustomRate.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudCustomRate.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            nudCustomRate.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudCustomRate.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCustomRate.Name = "nudCustomRate";
            nudCustomRate.Size = new System.Drawing.Size(160, 25);
            nudCustomRate.TabIndex = 10;
            nudCustomRate.ThousandsSeparator = true;
            nudCustomRate.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // chkActive
            // 
            chkActive.Anchor = System.Windows.Forms.AnchorStyles.Left;
            chkActive.AutoSize = true;
            chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            chkActive.Checked = true;
            chkActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            chkActive.Name = "chkActive";
            chkActive.TabIndex = 11;
            chkActive.Text = "Satışa açık (aktif)";
            // 
            // lblHint
            // 
            lblHint.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblHint.AutoSize = true;
            lblHint.BackColor = System.Drawing.Color.Transparent;
            lblHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblHint.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblHint.MaximumSize = new System.Drawing.Size(340, 0);
            lblHint.Name = "lblHint";
            lblHint.TabIndex = 12;
            lblHint.Text = "Özel fiyat boşsa kategori fiyatı kullanılır.\nFiyat değişikliği mevcut rezervasyonları etkilemez.";
            // 
            // RoomEditorModal
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(524, 481);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(480, 320);
            Name = "RoomEditorModal";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Oda";
            Shown += RoomEditorModal_Shown;
            ((System.ComponentModel.ISupportInitialize)nudFloor).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCustomRate).EndInit();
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
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.NumericUpDown nudFloor;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.NumericUpDown nudCapacity;
        private System.Windows.Forms.CheckBox chkCustomRate;
        private System.Windows.Forms.Label lblCustomRate;
        private System.Windows.Forms.NumericUpDown nudCustomRate;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblHint;
    }
}
