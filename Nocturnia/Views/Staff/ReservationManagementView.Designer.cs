namespace Nocturnia.Views.Staff
{
    partial class ReservationManagementView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            lblTitle = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            pnlToolbar = new System.Windows.Forms.Panel();
            pnlBody = new System.Windows.Forms.Panel();
            lblStatus = new System.Windows.Forms.Label();
            colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colGuest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCheckIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCheckOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNights = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colGuests = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            flpToolbar = new System.Windows.Forms.FlowLayoutPanel();
            lblSearch = new System.Windows.Forms.Label();
            txtSearch = new System.Windows.Forms.TextBox();
            lblStatusFilter = new System.Windows.Forms.Label();
            cmbStatus = new System.Windows.Forms.ComboBox();
            lblFrom = new System.Windows.Forms.Label();
            dtpFrom = new System.Windows.Forms.DateTimePicker();
            lblTo = new System.Windows.Forms.Label();
            dtpTo = new System.Windows.Forms.DateTimePicker();
            btnFilter = new System.Windows.Forms.Button();
            btnNew = new System.Windows.Forms.Button();
            btnDetails = new System.Windows.Forms.Button();
            btnApprove = new System.Windows.Forms.Button();
            btnReject = new System.Windows.Forms.Button();
            dgvReservations = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            pnlToolbar.SuspendLayout();
            pnlBody.SuspendLayout();
            flpToolbar.SuspendLayout();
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
            lblTitle.Text = "Rezervasyonlar";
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
            lblDescription.Text = "Bekleyen talepler tarih kilitlemez; onay sırasında müsaitlik veritabanında yeniden kontrol edilir.";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = System.Drawing.Color.Transparent;
            pnlToolbar.Controls.Add(flpToolbar);
            pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlToolbar.Location = new System.Drawing.Point(28, 96);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new System.Drawing.Size(844, 96);
            pnlToolbar.TabIndex = 2;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = System.Drawing.Color.Transparent;
            pnlBody.Controls.Add(dgvReservations);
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
            // colId
            // 
            colId.DataPropertyName = "Id";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colId.DefaultCellStyle = dataGridViewCellStyle1;
            colId.FillWeight = 6F;
            colId.HeaderText = "No";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colGuest
            // 
            colGuest.DataPropertyName = "Guest";
            colGuest.FillWeight = 18F;
            colGuest.HeaderText = "Misafir";
            colGuest.Name = "colGuest";
            colGuest.ReadOnly = true;
            // 
            // colRoom
            // 
            colRoom.DataPropertyName = "Room";
            colRoom.FillWeight = 16F;
            colRoom.HeaderText = "Oda";
            colRoom.Name = "colRoom";
            colRoom.ReadOnly = true;
            // 
            // colCheckIn
            // 
            colCheckIn.DataPropertyName = "CheckIn";
            colCheckIn.FillWeight = 10F;
            colCheckIn.HeaderText = "Giriş";
            colCheckIn.Name = "colCheckIn";
            colCheckIn.ReadOnly = true;
            // 
            // colCheckOut
            // 
            colCheckOut.DataPropertyName = "CheckOut";
            colCheckOut.FillWeight = 10F;
            colCheckOut.HeaderText = "Çıkış";
            colCheckOut.Name = "colCheckOut";
            colCheckOut.ReadOnly = true;
            // 
            // colNights
            // 
            colNights.DataPropertyName = "Nights";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colNights.DefaultCellStyle = dataGridViewCellStyle2;
            colNights.FillWeight = 6F;
            colNights.HeaderText = "Gece";
            colNights.Name = "colNights";
            colNights.ReadOnly = true;
            // 
            // colGuests
            // 
            colGuests.DataPropertyName = "Guests";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colGuests.DefaultCellStyle = dataGridViewCellStyle3;
            colGuests.FillWeight = 6F;
            colGuests.HeaderText = "Kişi";
            colGuests.Name = "colGuests";
            colGuests.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.DataPropertyName = "Total";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            colTotal.DefaultCellStyle = dataGridViewCellStyle4;
            colTotal.FillWeight = 12F;
            colTotal.HeaderText = "Tutar (₺)";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 14F;
            colStatus.HeaderText = "Durum";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = System.Drawing.Color.Transparent;
            flpToolbar.Controls.Add(lblSearch);
            flpToolbar.Controls.Add(txtSearch);
            flpToolbar.Controls.Add(lblStatusFilter);
            flpToolbar.Controls.Add(cmbStatus);
            flpToolbar.Controls.Add(lblFrom);
            flpToolbar.Controls.Add(dtpFrom);
            flpToolbar.Controls.Add(lblTo);
            flpToolbar.Controls.Add(dtpTo);
            flpToolbar.Controls.Add(btnFilter);
            flpToolbar.Controls.Add(btnNew);
            flpToolbar.Controls.Add(btnDetails);
            flpToolbar.Controls.Add(btnApprove);
            flpToolbar.Controls.Add(btnReject);
            flpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            flpToolbar.Location = new System.Drawing.Point(0, 0);
            flpToolbar.Margin = new System.Windows.Forms.Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Size = new System.Drawing.Size(844, 52);
            flpToolbar.TabIndex = 13;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.BackColor = System.Drawing.Color.Transparent;
            lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblSearch.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Ara";
            // 
            // txtSearch
            // 
            txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtSearch.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtSearch.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Misafir, oda no veya rezervasyon no";
            txtSearch.Size = new System.Drawing.Size(240, 25);
            txtSearch.TabIndex = 1;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.BackColor = System.Drawing.Color.Transparent;
            lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblStatusFilter.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.TabIndex = 2;
            lblStatusFilter.Text = "Durum";
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            cmbStatus.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new System.Drawing.Size(170, 25);
            cmbStatus.TabIndex = 3;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.BackColor = System.Drawing.Color.Transparent;
            lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblFrom.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblFrom.Name = "lblFrom";
            lblFrom.TabIndex = 4;
            lblFrom.Text = "Başlangıç";
            // 
            // dtpFrom
            // 
            dtpFrom.Checked = false;
            dtpFrom.CustomFormat = "dd.MM.yyyy";
            dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFrom.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.ShowCheckBox = true;
            dtpFrom.Size = new System.Drawing.Size(140, 25);
            dtpFrom.TabIndex = 5;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.BackColor = System.Drawing.Color.Transparent;
            lblTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblTo.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblTo.Name = "lblTo";
            lblTo.TabIndex = 6;
            lblTo.Text = "Bitiş";
            // 
            // dtpTo
            // 
            dtpTo.Checked = false;
            dtpTo.CustomFormat = "dd.MM.yyyy";
            dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpTo.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            dtpTo.Name = "dtpTo";
            dtpTo.ShowCheckBox = true;
            dtpTo.Size = new System.Drawing.Size(140, 25);
            dtpTo.TabIndex = 7;
            // 
            // btnFilter
            // 
            btnFilter.AutoSize = true;
            btnFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            btnFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnFilter.FlatAppearance.BorderSize = 1;
            btnFilter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnFilter.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnFilter.MinimumSize = new System.Drawing.Size(0, 34);
            btnFilter.Name = "btnFilter";
            btnFilter.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnFilter.TabIndex = 8;
            btnFilter.Text = "Filtrele";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnNew
            // 
            btnNew.AutoSize = true;
            btnNew.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNew.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnNew.FlatAppearance.BorderSize = 1;
            btnNew.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnNew.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNew.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnNew.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnNew.MinimumSize = new System.Drawing.Size(0, 34);
            btnNew.Name = "btnNew";
            btnNew.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnNew.TabIndex = 9;
            btnNew.Text = "Yeni Rezervasyon";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnDetails
            // 
            btnDetails.AutoSize = true;
            btnDetails.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnDetails.FlatAppearance.BorderSize = 1;
            btnDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnDetails.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnDetails.MinimumSize = new System.Drawing.Size(0, 34);
            btnDetails.Name = "btnDetails";
            btnDetails.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnDetails.TabIndex = 10;
            btnDetails.Text = "Detay";
            btnDetails.UseVisualStyleBackColor = false;
            btnDetails.Click += btnDetails_Click;
            // 
            // btnApprove
            // 
            btnApprove.AutoSize = true;
            btnApprove.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnApprove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnApprove.Cursor = System.Windows.Forms.Cursors.Hand;
            btnApprove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnApprove.FlatAppearance.BorderSize = 1;
            btnApprove.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnApprove.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnApprove.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnApprove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnApprove.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnApprove.MinimumSize = new System.Drawing.Size(0, 34);
            btnApprove.Name = "btnApprove";
            btnApprove.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnApprove.TabIndex = 11;
            btnApprove.Text = "Onayla";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReject
            // 
            btnReject.AutoSize = true;
            btnReject.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnReject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            btnReject.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReject.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(108)))), ((int)(((byte)(108)))));
            btnReject.FlatAppearance.BorderSize = 1;
            btnReject.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(48)))), ((int)(((byte)(57)))));
            btnReject.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(48)))), ((int)(((byte)(57)))));
            btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReject.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnReject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(108)))), ((int)(((byte)(108)))));
            btnReject.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnReject.MinimumSize = new System.Drawing.Size(0, 34);
            btnReject.Name = "btnReject";
            btnReject.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnReject.TabIndex = 12;
            btnReject.Text = "Reddet";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Click += btnReject_Click;
            // 
            // dgvReservations
            // 
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dgvReservations.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            dgvReservations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvReservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dgvReservations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvReservations.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReservations.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvReservations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvReservations.ColumnHeadersHeight = 38;
            dgvReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReservations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colGuest, colRoom, colCheckIn, colCheckOut, colNights, colGuests, colTotal, colStatus });
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(66)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvReservations.DefaultCellStyle = dataGridViewCellStyle7;
            dgvReservations.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvReservations.EnableHeadersVisualStyles = false;
            dgvReservations.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dgvReservations.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            dgvReservations.MultiSelect = false;
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowTemplate.Height = 34;
            dgvReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.TabIndex = 0;
            dgvReservations.CellFormatting += dgvReservations_CellFormatting;
            dgvReservations.CellDoubleClick += dgvReservations_CellDoubleClick;
            // 
            // ReservationManagementView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "ReservationManagementView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += ReservationManagementView_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGuest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCheckIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCheckOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNights;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGuests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.DataGridView dgvReservations;
    }
}
