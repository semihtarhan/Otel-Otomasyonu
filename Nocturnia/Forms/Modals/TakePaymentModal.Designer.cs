namespace Nocturnia.Forms.Modals
{
    partial class TakePaymentModal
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
            lblBalance = new System.Windows.Forms.Label();
            lblBalanceValue = new System.Windows.Forms.Label();
            lblAmount = new System.Windows.Forms.Label();
            nudAmount = new System.Windows.Forms.NumericUpDown();
            lblMethod = new System.Windows.Forms.Label();
            flpMethod = new System.Windows.Forms.FlowLayoutPanel();
            rdbCash = new System.Windows.Forms.RadioButton();
            rdbCard = new System.Windows.Forms.RadioButton();
            lblCardResult = new System.Windows.Forms.Label();
            flpCardResult = new System.Windows.Forms.FlowLayoutPanel();
            rdbCardApproved = new System.Windows.Forms.RadioButton();
            rdbCardDeclined = new System.Windows.Forms.RadioButton();
            lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)nudAmount).BeginInit();
            pnlContent.SuspendLayout();
            pnlFooter.SuspendLayout();
            tlpFields.SuspendLayout();
            flpMethod.SuspendLayout();
            flpCardResult.SuspendLayout();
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
            lblHeader.Text = "Ödeme Al";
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
            btnSave.Text = "Ödemeyi Kaydet";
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
            tlpFields.Controls.Add(lblBalance, 0, 0);
            tlpFields.Controls.Add(lblBalanceValue, 1, 0);
            tlpFields.Controls.Add(lblAmount, 0, 1);
            tlpFields.Controls.Add(nudAmount, 1, 1);
            tlpFields.Controls.Add(lblMethod, 0, 2);
            tlpFields.Controls.Add(flpMethod, 1, 2);
            tlpFields.Controls.Add(lblCardResult, 0, 3);
            tlpFields.Controls.Add(flpCardResult, 1, 3);
            tlpFields.Controls.Add(lblHint, 1, 4);
            tlpFields.Dock = System.Windows.Forms.DockStyle.Top;
            tlpFields.Location = new System.Drawing.Point(22, 16);
            tlpFields.Name = "tlpFields";
            tlpFields.RowCount = 5;
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.Size = new System.Drawing.Size(480, 200);
            tlpFields.TabIndex = 0;
            // 
            // lblBalance
            // 
            lblBalance.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblBalance.AutoSize = true;
            lblBalance.BackColor = System.Drawing.Color.Transparent;
            lblBalance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblBalance.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblBalance.Name = "lblBalance";
            lblBalance.TabIndex = 6;
            lblBalance.Text = "Kalan bakiye";
            // 
            // lblBalanceValue
            // 
            lblBalanceValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblBalanceValue.AutoSize = true;
            lblBalanceValue.BackColor = System.Drawing.Color.Transparent;
            lblBalanceValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblBalanceValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblBalanceValue.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblBalanceValue.Name = "lblBalanceValue";
            lblBalanceValue.TabIndex = 7;
            lblBalanceValue.Text = "0,00 ₺";
            // 
            // lblAmount
            // 
            lblAmount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblAmount.AutoSize = true;
            lblAmount.BackColor = System.Drawing.Color.Transparent;
            lblAmount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblAmount.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblAmount.Name = "lblAmount";
            lblAmount.TabIndex = 8;
            lblAmount.Text = "Ödeme tutarı (₺)";
            // 
            // nudAmount
            // 
            nudAmount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            nudAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            nudAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudAmount.DecimalPlaces = 2;
            nudAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            nudAmount.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudAmount.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            nudAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudAmount.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudAmount.Name = "nudAmount";
            nudAmount.Size = new System.Drawing.Size(160, 25);
            nudAmount.TabIndex = 9;
            nudAmount.ThousandsSeparator = true;
            nudAmount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMethod
            // 
            lblMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblMethod.AutoSize = true;
            lblMethod.BackColor = System.Drawing.Color.Transparent;
            lblMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblMethod.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblMethod.Name = "lblMethod";
            lblMethod.TabIndex = 10;
            lblMethod.Text = "Yöntem";
            // 
            // flpMethod
            // 
            flpMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            flpMethod.AutoSize = true;
            flpMethod.BackColor = System.Drawing.Color.Transparent;
            flpMethod.Controls.Add(rdbCash);
            flpMethod.Controls.Add(rdbCard);
            flpMethod.Margin = new System.Windows.Forms.Padding(0);
            flpMethod.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            flpMethod.Name = "flpMethod";
            flpMethod.TabIndex = 2;
            // 
            // rdbCash
            // 
            rdbCash.AutoSize = true;
            rdbCash.Checked = true;
            rdbCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            rdbCash.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            rdbCash.Name = "rdbCash";
            rdbCash.TabIndex = 0;
            rdbCash.TabStop = true;
            rdbCash.Text = "Nakit";
            // 
            // rdbCard
            // 
            rdbCard.AutoSize = true;
            rdbCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            rdbCard.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            rdbCard.Name = "rdbCard";
            rdbCard.TabIndex = 1;
            rdbCard.Text = "Kart (simülasyon)";
            rdbCard.CheckedChanged += rdbCard_CheckedChanged;
            // 
            // lblCardResult
            // 
            lblCardResult.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblCardResult.AutoSize = true;
            lblCardResult.BackColor = System.Drawing.Color.Transparent;
            lblCardResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCardResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblCardResult.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblCardResult.Name = "lblCardResult";
            lblCardResult.TabIndex = 11;
            lblCardResult.Text = "Kart sonucu";
            // 
            // flpCardResult
            // 
            flpCardResult.Anchor = System.Windows.Forms.AnchorStyles.Left;
            flpCardResult.AutoSize = true;
            flpCardResult.BackColor = System.Drawing.Color.Transparent;
            flpCardResult.Controls.Add(rdbCardApproved);
            flpCardResult.Controls.Add(rdbCardDeclined);
            flpCardResult.Enabled = false;
            flpCardResult.Margin = new System.Windows.Forms.Padding(0);
            flpCardResult.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            flpCardResult.Name = "flpCardResult";
            flpCardResult.TabIndex = 5;
            // 
            // rdbCardApproved
            // 
            rdbCardApproved.AutoSize = true;
            rdbCardApproved.Checked = true;
            rdbCardApproved.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            rdbCardApproved.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            rdbCardApproved.Name = "rdbCardApproved";
            rdbCardApproved.TabIndex = 3;
            rdbCardApproved.TabStop = true;
            rdbCardApproved.Text = "Onaylandı";
            // 
            // rdbCardDeclined
            // 
            rdbCardDeclined.AutoSize = true;
            rdbCardDeclined.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            rdbCardDeclined.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            rdbCardDeclined.Name = "rdbCardDeclined";
            rdbCardDeclined.TabIndex = 4;
            rdbCardDeclined.Text = "Reddedildi";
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
            lblHint.Text = "Kısmi ödeme yapılabilir; tutar kalan bakiyeyi aşamaz.\nKart simülasyonunda gerçek kart bilgisi alınmaz.";
            // 
            // TakePaymentModal
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(524, 391);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(480, 320);
            Name = "TakePaymentModal";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Ödeme Al";
            ((System.ComponentModel.ISupportInitialize)nudAmount).EndInit();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            flpMethod.ResumeLayout(false);
            flpMethod.PerformLayout();
            flpCardResult.ResumeLayout(false);
            flpCardResult.PerformLayout();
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
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label lblBalanceValue;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.NumericUpDown nudAmount;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.FlowLayoutPanel flpMethod;
        private System.Windows.Forms.RadioButton rdbCash;
        private System.Windows.Forms.RadioButton rdbCard;
        private System.Windows.Forms.Label lblCardResult;
        private System.Windows.Forms.FlowLayoutPanel flpCardResult;
        private System.Windows.Forms.RadioButton rdbCardApproved;
        private System.Windows.Forms.RadioButton rdbCardDeclined;
        private System.Windows.Forms.Label lblHint;
    }
}
