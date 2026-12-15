namespace Nocturnia.Forms.Modals
{
    partial class CreateReservationModal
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
            lblGuestSearch = new System.Windows.Forms.Label();
            flpGuestSearch = new System.Windows.Forms.FlowLayoutPanel();
            txtGuestSearch = new System.Windows.Forms.TextBox();
            btnGuestSearch = new System.Windows.Forms.Button();
            lblGuest = new System.Windows.Forms.Label();
            cmbGuest = new System.Windows.Forms.ComboBox();
            lblCheckIn = new System.Windows.Forms.Label();
            dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            lblCheckOut = new System.Windows.Forms.Label();
            dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            lblCount = new System.Windows.Forms.Label();
            nudCount = new System.Windows.Forms.NumericUpDown();
            btnRooms = new System.Windows.Forms.Button();
            lblRoom = new System.Windows.Forms.Label();
            cmbRoom = new System.Windows.Forms.ComboBox();
            lblSummary = new System.Windows.Forms.Label();
            lblSummaryValue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)nudCount).BeginInit();
            pnlContent.SuspendLayout();
            pnlFooter.SuspendLayout();
            tlpFields.SuspendLayout();
            flpGuestSearch.SuspendLayout();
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
            lblHeader.Text = "Yeni Rezervasyon";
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
            btnSave.Text = "Rezervasyonu Oluştur";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // tlpFields
            // 
            tlpFields.AutoSize = true;
            tlpFields.BackColor = System.Drawing.Color.Transparent;
            tlpFields.ColumnCount = 2;
            tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpFields.Controls.Add(lblGuestSearch, 0, 0);
            tlpFields.Controls.Add(flpGuestSearch, 1, 0);
            tlpFields.Controls.Add(lblGuest, 0, 1);
            tlpFields.Controls.Add(cmbGuest, 1, 1);
            tlpFields.Controls.Add(lblCheckIn, 0, 2);
            tlpFields.Controls.Add(dtpCheckIn, 1, 2);
            tlpFields.Controls.Add(lblCheckOut, 0, 3);
            tlpFields.Controls.Add(dtpCheckOut, 1, 3);
            tlpFields.Controls.Add(lblCount, 0, 4);
            tlpFields.Controls.Add(nudCount, 1, 4);
            tlpFields.Controls.Add(btnRooms, 1, 5);
            tlpFields.Controls.Add(lblRoom, 0, 6);
            tlpFields.Controls.Add(cmbRoom, 1, 6);
            tlpFields.Controls.Add(lblSummary, 0, 7);
            tlpFields.Controls.Add(lblSummaryValue, 1, 7);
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
            // lblGuestSearch
            // 
            lblGuestSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblGuestSearch.AutoSize = true;
            lblGuestSearch.BackColor = System.Drawing.Color.Transparent;
            lblGuestSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblGuestSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblGuestSearch.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblGuestSearch.Name = "lblGuestSearch";
            lblGuestSearch.TabIndex = 3;
            lblGuestSearch.Text = "Misafir ara";
            // 
            // flpGuestSearch
            // 
            flpGuestSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
            flpGuestSearch.AutoSize = true;
            flpGuestSearch.BackColor = System.Drawing.Color.Transparent;
            flpGuestSearch.Controls.Add(txtGuestSearch);
            flpGuestSearch.Controls.Add(btnGuestSearch);
            flpGuestSearch.Margin = new System.Windows.Forms.Padding(0);
            flpGuestSearch.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            flpGuestSearch.Name = "flpGuestSearch";
            flpGuestSearch.TabIndex = 2;
            // 
            // txtGuestSearch
            // 
            txtGuestSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtGuestSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtGuestSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtGuestSearch.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtGuestSearch.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            txtGuestSearch.Name = "txtGuestSearch";
            txtGuestSearch.PlaceholderText = "Ad, telefon veya e-posta";
            txtGuestSearch.Size = new System.Drawing.Size(220, 25);
            txtGuestSearch.TabIndex = 0;
            // 
            // btnGuestSearch
            // 
            btnGuestSearch.AutoSize = true;
            btnGuestSearch.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnGuestSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnGuestSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuestSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnGuestSearch.FlatAppearance.BorderSize = 1;
            btnGuestSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnGuestSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnGuestSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuestSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnGuestSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnGuestSearch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnGuestSearch.MinimumSize = new System.Drawing.Size(0, 34);
            btnGuestSearch.Name = "btnGuestSearch";
            btnGuestSearch.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnGuestSearch.TabIndex = 1;
            btnGuestSearch.Text = "Ara";
            btnGuestSearch.UseVisualStyleBackColor = false;
            btnGuestSearch.Click += btnGuestSearch_Click;
            // 
            // lblGuest
            // 
            lblGuest.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblGuest.AutoSize = true;
            lblGuest.BackColor = System.Drawing.Color.Transparent;
            lblGuest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblGuest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblGuest.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblGuest.Name = "lblGuest";
            lblGuest.TabIndex = 4;
            lblGuest.Text = "Misafir";
            // 
            // cmbGuest
            // 
            cmbGuest.Anchor = System.Windows.Forms.AnchorStyles.Left;
            cmbGuest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            cmbGuest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbGuest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            cmbGuest.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            cmbGuest.Name = "cmbGuest";
            cmbGuest.Size = new System.Drawing.Size(360, 25);
            cmbGuest.TabIndex = 5;
            // 
            // lblCheckIn
            // 
            lblCheckIn.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblCheckIn.AutoSize = true;
            lblCheckIn.BackColor = System.Drawing.Color.Transparent;
            lblCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCheckIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblCheckIn.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.TabIndex = 6;
            lblCheckIn.Text = "Giriş";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Anchor = System.Windows.Forms.AnchorStyles.Left;
            dtpCheckIn.CustomFormat = "dd.MM.yyyy";
            dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpCheckIn.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new System.Drawing.Size(140, 25);
            dtpCheckIn.TabIndex = 7;
            dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;
            // 
            // lblCheckOut
            // 
            lblCheckOut.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblCheckOut.AutoSize = true;
            lblCheckOut.BackColor = System.Drawing.Color.Transparent;
            lblCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCheckOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblCheckOut.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.TabIndex = 8;
            lblCheckOut.Text = "Çıkış";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Anchor = System.Windows.Forms.AnchorStyles.Left;
            dtpCheckOut.CustomFormat = "dd.MM.yyyy";
            dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpCheckOut.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new System.Drawing.Size(140, 25);
            dtpCheckOut.TabIndex = 9;
            dtpCheckOut.ValueChanged += criteria_Changed;
            // 
            // lblCount
            // 
            lblCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblCount.AutoSize = true;
            lblCount.BackColor = System.Drawing.Color.Transparent;
            lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblCount.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblCount.Name = "lblCount";
            lblCount.TabIndex = 10;
            lblCount.Text = "Kişi sayısı";
            // 
            // nudCount
            // 
            nudCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            nudCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            nudCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            nudCount.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            nudCount.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCount.Name = "nudCount";
            nudCount.Size = new System.Drawing.Size(90, 25);
            nudCount.TabIndex = 11;
            nudCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudCount.ValueChanged += criteria_Changed;
            // 
            // btnRooms
            // 
            btnRooms.Anchor = System.Windows.Forms.AnchorStyles.Left;
            btnRooms.AutoSize = true;
            btnRooms.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRooms.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnRooms.FlatAppearance.BorderSize = 1;
            btnRooms.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnRooms.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRooms.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnRooms.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            btnRooms.MinimumSize = new System.Drawing.Size(0, 34);
            btnRooms.Name = "btnRooms";
            btnRooms.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnRooms.TabIndex = 12;
            btnRooms.Text = "Müsait Odaları Listele";
            btnRooms.UseVisualStyleBackColor = false;
            btnRooms.Click += btnRooms_Click;
            // 
            // lblRoom
            // 
            lblRoom.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblRoom.AutoSize = true;
            lblRoom.BackColor = System.Drawing.Color.Transparent;
            lblRoom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblRoom.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblRoom.Name = "lblRoom";
            lblRoom.TabIndex = 13;
            lblRoom.Text = "Oda";
            // 
            // cmbRoom
            // 
            cmbRoom.Anchor = System.Windows.Forms.AnchorStyles.Left;
            cmbRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            cmbRoom.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            cmbRoom.Name = "cmbRoom";
            cmbRoom.Size = new System.Drawing.Size(360, 25);
            cmbRoom.TabIndex = 14;
            cmbRoom.SelectedIndexChanged += cmbRoom_SelectedIndexChanged;
            // 
            // lblSummary
            // 
            lblSummary.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblSummary.AutoSize = true;
            lblSummary.BackColor = System.Drawing.Color.Transparent;
            lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblSummary.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            lblSummary.Name = "lblSummary";
            lblSummary.TabIndex = 15;
            lblSummary.Text = "Özet";
            // 
            // lblSummaryValue
            // 
            lblSummaryValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblSummaryValue.AutoSize = true;
            lblSummaryValue.BackColor = System.Drawing.Color.Transparent;
            lblSummaryValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblSummaryValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblSummaryValue.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            lblSummaryValue.MaximumSize = new System.Drawing.Size(380, 0);
            lblSummaryValue.Name = "lblSummaryValue";
            lblSummaryValue.TabIndex = 16;
            lblSummaryValue.Text = "Müsait odaları listeleyip bir oda seçin.";
            // 
            // CreateReservationModal
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(624, 521);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(480, 320);
            Name = "CreateReservationModal";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yeni Rezervasyon";
            Shown += CreateReservationModal_Shown;
            ((System.ComponentModel.ISupportInitialize)nudCount).EndInit();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            flpGuestSearch.ResumeLayout(false);
            flpGuestSearch.PerformLayout();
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
        private System.Windows.Forms.Label lblGuestSearch;
        private System.Windows.Forms.FlowLayoutPanel flpGuestSearch;
        private System.Windows.Forms.TextBox txtGuestSearch;
        private System.Windows.Forms.Button btnGuestSearch;
        private System.Windows.Forms.Label lblGuest;
        private System.Windows.Forms.ComboBox cmbGuest;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.Button btnRooms;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.ComboBox cmbRoom;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblSummaryValue;
    }
}
