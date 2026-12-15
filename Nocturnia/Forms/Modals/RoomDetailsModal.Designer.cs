namespace Nocturnia.Forms.Modals
{
    partial class RoomDetailsModal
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
            lblDescription = new System.Windows.Forms.Label();
            lblDescriptionValue = new System.Windows.Forms.Label();
            lblCapacity = new System.Windows.Forms.Label();
            lblCapacityValue = new System.Windows.Forms.Label();
            lblDates = new System.Windows.Forms.Label();
            lblDatesValue = new System.Windows.Forms.Label();
            lblGuests = new System.Windows.Forms.Label();
            lblGuestsValue = new System.Windows.Forms.Label();
            lblRate = new System.Windows.Forms.Label();
            lblRateValue = new System.Windows.Forms.Label();
            lblTotal = new System.Windows.Forms.Label();
            lblTotalValue = new System.Windows.Forms.Label();
            lblNote = new System.Windows.Forms.Label();
            lblNoteValue = new System.Windows.Forms.Label();
            pnlImage = new System.Windows.Forms.Panel();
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
            lblHeader.Text = "Oda Detayı";
            lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            pnlContent.Controls.Add(tlpFields);
            pnlContent.Controls.Add(pnlImage);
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
            btnSave.Text = "Rezervasyon Yap";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // tlpFields
            // 
            tlpFields.AutoSize = true;
            tlpFields.BackColor = System.Drawing.Color.Transparent;
            tlpFields.ColumnCount = 2;
            tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpFields.Controls.Add(lblDescription, 0, 0);
            tlpFields.Controls.Add(lblDescriptionValue, 1, 0);
            tlpFields.Controls.Add(lblCapacity, 0, 1);
            tlpFields.Controls.Add(lblCapacityValue, 1, 1);
            tlpFields.Controls.Add(lblDates, 0, 2);
            tlpFields.Controls.Add(lblDatesValue, 1, 2);
            tlpFields.Controls.Add(lblGuests, 0, 3);
            tlpFields.Controls.Add(lblGuestsValue, 1, 3);
            tlpFields.Controls.Add(lblRate, 0, 4);
            tlpFields.Controls.Add(lblRateValue, 1, 4);
            tlpFields.Controls.Add(lblTotal, 0, 5);
            tlpFields.Controls.Add(lblTotalValue, 1, 5);
            tlpFields.Controls.Add(lblNote, 0, 6);
            tlpFields.Controls.Add(lblNoteValue, 1, 6);
            tlpFields.Dock = System.Windows.Forms.DockStyle.Top;
            tlpFields.Location = new System.Drawing.Point(22, 186);
            tlpFields.Name = "tlpFields";
            tlpFields.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            tlpFields.RowCount = 7;
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpFields.Size = new System.Drawing.Size(480, 280);
            tlpFields.TabIndex = 0;
            // 
            // lblDescription
            // 
            lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblDescription.AutoSize = true;
            lblDescription.BackColor = System.Drawing.Color.Transparent;
            lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblDescription.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblDescription.Name = "lblDescription";
            lblDescription.TabIndex = 0;
            lblDescription.Text = "Açıklama";
            // 
            // lblDescriptionValue
            // 
            lblDescriptionValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblDescriptionValue.AutoSize = true;
            lblDescriptionValue.BackColor = System.Drawing.Color.Transparent;
            lblDescriptionValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblDescriptionValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblDescriptionValue.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblDescriptionValue.MaximumSize = new System.Drawing.Size(360, 0);
            lblDescriptionValue.Name = "lblDescriptionValue";
            lblDescriptionValue.TabIndex = 1;
            lblDescriptionValue.Text = "-";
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
            lblCapacity.TabIndex = 2;
            lblCapacity.Text = "Kapasite";
            // 
            // lblCapacityValue
            // 
            lblCapacityValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblCapacityValue.AutoSize = true;
            lblCapacityValue.BackColor = System.Drawing.Color.Transparent;
            lblCapacityValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCapacityValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblCapacityValue.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblCapacityValue.Name = "lblCapacityValue";
            lblCapacityValue.TabIndex = 3;
            lblCapacityValue.Text = "2 kişi · 1. kat";
            // 
            // lblDates
            // 
            lblDates.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblDates.AutoSize = true;
            lblDates.BackColor = System.Drawing.Color.Transparent;
            lblDates.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblDates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblDates.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblDates.Name = "lblDates";
            lblDates.TabIndex = 4;
            lblDates.Text = "Tarihler";
            // 
            // lblDatesValue
            // 
            lblDatesValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblDatesValue.AutoSize = true;
            lblDatesValue.BackColor = System.Drawing.Color.Transparent;
            lblDatesValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblDatesValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblDatesValue.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblDatesValue.Name = "lblDatesValue";
            lblDatesValue.TabIndex = 5;
            lblDatesValue.Text = "15.12.2026 → 18.12.2026 (3 gece)";
            // 
            // lblGuests
            // 
            lblGuests.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblGuests.AutoSize = true;
            lblGuests.BackColor = System.Drawing.Color.Transparent;
            lblGuests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblGuests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblGuests.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblGuests.Name = "lblGuests";
            lblGuests.TabIndex = 6;
            lblGuests.Text = "Kişi sayısı";
            // 
            // lblGuestsValue
            // 
            lblGuestsValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblGuestsValue.AutoSize = true;
            lblGuestsValue.BackColor = System.Drawing.Color.Transparent;
            lblGuestsValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblGuestsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblGuestsValue.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblGuestsValue.Name = "lblGuestsValue";
            lblGuestsValue.TabIndex = 7;
            lblGuestsValue.Text = "2";
            // 
            // lblRate
            // 
            lblRate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblRate.AutoSize = true;
            lblRate.BackColor = System.Drawing.Color.Transparent;
            lblRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblRate.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblRate.Name = "lblRate";
            lblRate.TabIndex = 8;
            lblRate.Text = "Gecelik fiyat";
            // 
            // lblRateValue
            // 
            lblRateValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblRateValue.AutoSize = true;
            lblRateValue.BackColor = System.Drawing.Color.Transparent;
            lblRateValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblRateValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblRateValue.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblRateValue.Name = "lblRateValue";
            lblRateValue.TabIndex = 9;
            lblRateValue.Text = "2.500,00 ₺";
            // 
            // lblTotal
            // 
            lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.BackColor = System.Drawing.Color.Transparent;
            lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblTotal.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblTotal.Name = "lblTotal";
            lblTotal.TabIndex = 10;
            lblTotal.Text = "Toplam";
            // 
            // lblTotalValue
            // 
            lblTotalValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblTotalValue.AutoSize = true;
            lblTotalValue.BackColor = System.Drawing.Color.Transparent;
            lblTotalValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblTotalValue.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.TabIndex = 11;
            lblTotalValue.Text = "7.500,00 ₺";
            // 
            // lblNote
            // 
            lblNote.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblNote.AutoSize = true;
            lblNote.BackColor = System.Drawing.Color.Transparent;
            lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblNote.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblNote.Name = "lblNote";
            lblNote.TabIndex = 12;
            lblNote.Text = "Not";
            // 
            // lblNoteValue
            // 
            lblNoteValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblNoteValue.AutoSize = true;
            lblNoteValue.BackColor = System.Drawing.Color.Transparent;
            lblNoteValue.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblNoteValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblNoteValue.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblNoteValue.MaximumSize = new System.Drawing.Size(360, 0);
            lblNoteValue.Name = "lblNoteValue";
            lblNoteValue.TabIndex = 13;
            lblNoteValue.Text = "Ödeme check-in sonrası resepsiyonda alınır. Otel onay modundaysa talebiniz personel onayından sonra kesinleşir.";
            // 
            // pnlImage
            // 
            pnlImage.Dock = System.Windows.Forms.DockStyle.Top;
            pnlImage.Name = "pnlImage";
            pnlImage.Size = new System.Drawing.Size(580, 170);
            pnlImage.TabIndex = 1;
            pnlImage.Paint += pnlImage_Paint;
            pnlImage.Resize += pnlImage_Resize;
            // 
            // RoomDetailsModal
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(604, 561);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(480, 320);
            Name = "RoomDetailsModal";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Oda Detayı";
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
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDescriptionValue;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.Label lblCapacityValue;
        private System.Windows.Forms.Label lblDates;
        private System.Windows.Forms.Label lblDatesValue;
        private System.Windows.Forms.Label lblGuests;
        private System.Windows.Forms.Label lblGuestsValue;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Label lblRateValue;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblNoteValue;
        private System.Windows.Forms.Panel pnlImage;
    }
}
