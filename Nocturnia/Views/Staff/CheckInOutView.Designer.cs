namespace Nocturnia.Views.Staff
{
    partial class CheckInOutView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            lblTitle = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            pnlToolbar = new System.Windows.Forms.Panel();
            pnlBody = new System.Windows.Forms.Panel();
            lblStatus = new System.Windows.Forms.Label();
            colArrivalsId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colArrivalsGuest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colArrivalsRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colArrivalsCheckIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colArrivalsCheckOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colArrivalsGuests = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInHouseId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInHouseGuest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInHouseRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInHouseCheckIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInHouseCheckOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colInHouseGuests = new System.Windows.Forms.DataGridViewTextBoxColumn();
            flpToolbar = new System.Windows.Forms.FlowLayoutPanel();
            btnRefresh = new System.Windows.Forms.Button();
            tlpSplit = new System.Windows.Forms.TableLayoutPanel();
            tlpArrivals = new System.Windows.Forms.TableLayoutPanel();
            lblArrivalsTitle = new System.Windows.Forms.Label();
            flpArrivalsButtons = new System.Windows.Forms.FlowLayoutPanel();
            btnCheckIn = new System.Windows.Forms.Button();
            btnArrivalDetails = new System.Windows.Forms.Button();
            dgvArrivals = new System.Windows.Forms.DataGridView();
            tlpInHouse = new System.Windows.Forms.TableLayoutPanel();
            lblInHouseTitle = new System.Windows.Forms.Label();
            flpInHouseButtons = new System.Windows.Forms.FlowLayoutPanel();
            btnCheckOut = new System.Windows.Forms.Button();
            btnFolio = new System.Windows.Forms.Button();
            dgvInHouse = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvArrivals).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInHouse).BeginInit();
            pnlToolbar.SuspendLayout();
            pnlBody.SuspendLayout();
            flpToolbar.SuspendLayout();
            tlpSplit.SuspendLayout();
            tlpArrivals.SuspendLayout();
            flpArrivalsButtons.SuspendLayout();
            tlpInHouse.SuspendLayout();
            flpInHouseButtons.SuspendLayout();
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
            lblTitle.Text = "Giriş / Çıkış";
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
            lblDescription.Text = "Check-in odanın 'Müsait' olmasını, check-out ise folio bakiyesinin sıfır olmasını gerektirir.";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = System.Drawing.Color.Transparent;
            pnlToolbar.Controls.Add(flpToolbar);
            pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlToolbar.Location = new System.Drawing.Point(28, 96);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new System.Drawing.Size(844, 52);
            pnlToolbar.TabIndex = 2;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = System.Drawing.Color.Transparent;
            pnlBody.Controls.Add(tlpSplit);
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
            // colArrivalsId
            // 
            colArrivalsId.DataPropertyName = "Id";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colArrivalsId.DefaultCellStyle = dataGridViewCellStyle1;
            colArrivalsId.FillWeight = 8F;
            colArrivalsId.HeaderText = "No";
            colArrivalsId.Name = "colArrivalsId";
            colArrivalsId.ReadOnly = true;
            // 
            // colArrivalsGuest
            // 
            colArrivalsGuest.DataPropertyName = "Guest";
            colArrivalsGuest.FillWeight = 26F;
            colArrivalsGuest.HeaderText = "Misafir";
            colArrivalsGuest.Name = "colArrivalsGuest";
            colArrivalsGuest.ReadOnly = true;
            // 
            // colArrivalsRoom
            // 
            colArrivalsRoom.DataPropertyName = "Room";
            colArrivalsRoom.FillWeight = 24F;
            colArrivalsRoom.HeaderText = "Oda";
            colArrivalsRoom.Name = "colArrivalsRoom";
            colArrivalsRoom.ReadOnly = true;
            // 
            // colArrivalsCheckIn
            // 
            colArrivalsCheckIn.DataPropertyName = "CheckIn";
            colArrivalsCheckIn.FillWeight = 14F;
            colArrivalsCheckIn.HeaderText = "Giriş";
            colArrivalsCheckIn.Name = "colArrivalsCheckIn";
            colArrivalsCheckIn.ReadOnly = true;
            // 
            // colArrivalsCheckOut
            // 
            colArrivalsCheckOut.DataPropertyName = "CheckOut";
            colArrivalsCheckOut.FillWeight = 14F;
            colArrivalsCheckOut.HeaderText = "Çıkış";
            colArrivalsCheckOut.Name = "colArrivalsCheckOut";
            colArrivalsCheckOut.ReadOnly = true;
            // 
            // colArrivalsGuests
            // 
            colArrivalsGuests.DataPropertyName = "Guests";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colArrivalsGuests.DefaultCellStyle = dataGridViewCellStyle2;
            colArrivalsGuests.FillWeight = 8F;
            colArrivalsGuests.HeaderText = "Kişi";
            colArrivalsGuests.Name = "colArrivalsGuests";
            colArrivalsGuests.ReadOnly = true;
            // 
            // colInHouseId
            // 
            colInHouseId.DataPropertyName = "Id";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colInHouseId.DefaultCellStyle = dataGridViewCellStyle3;
            colInHouseId.FillWeight = 8F;
            colInHouseId.HeaderText = "No";
            colInHouseId.Name = "colInHouseId";
            colInHouseId.ReadOnly = true;
            // 
            // colInHouseGuest
            // 
            colInHouseGuest.DataPropertyName = "Guest";
            colInHouseGuest.FillWeight = 26F;
            colInHouseGuest.HeaderText = "Misafir";
            colInHouseGuest.Name = "colInHouseGuest";
            colInHouseGuest.ReadOnly = true;
            // 
            // colInHouseRoom
            // 
            colInHouseRoom.DataPropertyName = "Room";
            colInHouseRoom.FillWeight = 24F;
            colInHouseRoom.HeaderText = "Oda";
            colInHouseRoom.Name = "colInHouseRoom";
            colInHouseRoom.ReadOnly = true;
            // 
            // colInHouseCheckIn
            // 
            colInHouseCheckIn.DataPropertyName = "CheckIn";
            colInHouseCheckIn.FillWeight = 14F;
            colInHouseCheckIn.HeaderText = "Giriş";
            colInHouseCheckIn.Name = "colInHouseCheckIn";
            colInHouseCheckIn.ReadOnly = true;
            // 
            // colInHouseCheckOut
            // 
            colInHouseCheckOut.DataPropertyName = "CheckOut";
            colInHouseCheckOut.FillWeight = 14F;
            colInHouseCheckOut.HeaderText = "Çıkış";
            colInHouseCheckOut.Name = "colInHouseCheckOut";
            colInHouseCheckOut.ReadOnly = true;
            // 
            // colInHouseGuests
            // 
            colInHouseGuests.DataPropertyName = "Guests";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colInHouseGuests.DefaultCellStyle = dataGridViewCellStyle4;
            colInHouseGuests.FillWeight = 8F;
            colInHouseGuests.HeaderText = "Kişi";
            colInHouseGuests.Name = "colInHouseGuests";
            colInHouseGuests.ReadOnly = true;
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = System.Drawing.Color.Transparent;
            flpToolbar.Controls.Add(btnRefresh);
            flpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            flpToolbar.Location = new System.Drawing.Point(0, 0);
            flpToolbar.Margin = new System.Windows.Forms.Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Size = new System.Drawing.Size(844, 52);
            flpToolbar.TabIndex = 11;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnRefresh.MinimumSize = new System.Drawing.Size(0, 34);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // tlpSplit
            // 
            tlpSplit.BackColor = System.Drawing.Color.Transparent;
            tlpSplit.ColumnCount = 2;
            tlpSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpSplit.Controls.Add(tlpArrivals, 0, 0);
            tlpSplit.Controls.Add(tlpInHouse, 1, 0);
            tlpSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpSplit.Location = new System.Drawing.Point(0, 0);
            tlpSplit.Name = "tlpSplit";
            tlpSplit.RowCount = 1;
            tlpSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpSplit.Size = new System.Drawing.Size(844, 406);
            tlpSplit.TabIndex = 0;
            // 
            // tlpArrivals
            // 
            tlpArrivals.BackColor = System.Drawing.Color.Transparent;
            tlpArrivals.ColumnCount = 1;
            tlpArrivals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpArrivals.Controls.Add(lblArrivalsTitle, 0, 0);
            tlpArrivals.Controls.Add(flpArrivalsButtons, 0, 1);
            tlpArrivals.Controls.Add(dgvArrivals, 0, 2);
            tlpArrivals.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpArrivals.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            tlpArrivals.Name = "tlpArrivals";
            tlpArrivals.RowCount = 3;
            tlpArrivals.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpArrivals.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpArrivals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpArrivals.TabIndex = 4;
            // 
            // lblArrivalsTitle
            // 
            lblArrivalsTitle.AutoSize = true;
            lblArrivalsTitle.BackColor = System.Drawing.Color.Transparent;
            lblArrivalsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblArrivalsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblArrivalsTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            lblArrivalsTitle.Name = "lblArrivalsTitle";
            lblArrivalsTitle.TabIndex = 2;
            lblArrivalsTitle.Text = "Bugün gelecekler";
            // 
            // flpArrivalsButtons
            // 
            flpArrivalsButtons.AutoSize = true;
            flpArrivalsButtons.BackColor = System.Drawing.Color.Transparent;
            flpArrivalsButtons.Controls.Add(btnCheckIn);
            flpArrivalsButtons.Controls.Add(btnArrivalDetails);
            flpArrivalsButtons.Margin = new System.Windows.Forms.Padding(0);
            flpArrivalsButtons.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            flpArrivalsButtons.Name = "flpArrivalsButtons";
            flpArrivalsButtons.TabIndex = 3;
            // 
            // btnCheckIn
            // 
            btnCheckIn.AutoSize = true;
            btnCheckIn.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnCheckIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnCheckIn.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCheckIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnCheckIn.FlatAppearance.BorderSize = 1;
            btnCheckIn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnCheckIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnCheckIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCheckIn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnCheckIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnCheckIn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnCheckIn.MinimumSize = new System.Drawing.Size(0, 34);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnCheckIn.TabIndex = 0;
            btnCheckIn.Text = "Check-in Yap";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnArrivalDetails
            // 
            btnArrivalDetails.AutoSize = true;
            btnArrivalDetails.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnArrivalDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnArrivalDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            btnArrivalDetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnArrivalDetails.FlatAppearance.BorderSize = 1;
            btnArrivalDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnArrivalDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnArrivalDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnArrivalDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnArrivalDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnArrivalDetails.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnArrivalDetails.MinimumSize = new System.Drawing.Size(0, 34);
            btnArrivalDetails.Name = "btnArrivalDetails";
            btnArrivalDetails.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnArrivalDetails.TabIndex = 1;
            btnArrivalDetails.Text = "Detay";
            btnArrivalDetails.UseVisualStyleBackColor = false;
            btnArrivalDetails.Click += btnArrivalDetails_Click;
            // 
            // dgvArrivals
            // 
            dgvArrivals.AllowUserToAddRows = false;
            dgvArrivals.AllowUserToDeleteRows = false;
            dgvArrivals.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            dgvArrivals.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvArrivals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvArrivals.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dgvArrivals.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvArrivals.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvArrivals.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvArrivals.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvArrivals.ColumnHeadersHeight = 38;
            dgvArrivals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvArrivals.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colArrivalsId, colArrivalsGuest, colArrivalsRoom, colArrivalsCheckIn, colArrivalsCheckOut, colArrivalsGuests });
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(66)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvArrivals.DefaultCellStyle = dataGridViewCellStyle7;
            dgvArrivals.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvArrivals.EnableHeadersVisualStyles = false;
            dgvArrivals.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dgvArrivals.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            dgvArrivals.MultiSelect = false;
            dgvArrivals.Name = "dgvArrivals";
            dgvArrivals.ReadOnly = true;
            dgvArrivals.RowHeadersVisible = false;
            dgvArrivals.RowTemplate.Height = 34;
            dgvArrivals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvArrivals.TabIndex = 2;
            // 
            // tlpInHouse
            // 
            tlpInHouse.BackColor = System.Drawing.Color.Transparent;
            tlpInHouse.ColumnCount = 1;
            tlpInHouse.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpInHouse.Controls.Add(lblInHouseTitle, 0, 0);
            tlpInHouse.Controls.Add(flpInHouseButtons, 0, 1);
            tlpInHouse.Controls.Add(dgvInHouse, 0, 2);
            tlpInHouse.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpInHouse.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            tlpInHouse.Name = "tlpInHouse";
            tlpInHouse.RowCount = 3;
            tlpInHouse.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpInHouse.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpInHouse.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpInHouse.TabIndex = 9;
            // 
            // lblInHouseTitle
            // 
            lblInHouseTitle.AutoSize = true;
            lblInHouseTitle.BackColor = System.Drawing.Color.Transparent;
            lblInHouseTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblInHouseTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblInHouseTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            lblInHouseTitle.Name = "lblInHouseTitle";
            lblInHouseTitle.TabIndex = 7;
            lblInHouseTitle.Text = "Konaklayan misafirler";
            // 
            // flpInHouseButtons
            // 
            flpInHouseButtons.AutoSize = true;
            flpInHouseButtons.BackColor = System.Drawing.Color.Transparent;
            flpInHouseButtons.Controls.Add(btnCheckOut);
            flpInHouseButtons.Controls.Add(btnFolio);
            flpInHouseButtons.Margin = new System.Windows.Forms.Padding(0);
            flpInHouseButtons.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            flpInHouseButtons.Name = "flpInHouseButtons";
            flpInHouseButtons.TabIndex = 8;
            // 
            // btnCheckOut
            // 
            btnCheckOut.AutoSize = true;
            btnCheckOut.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnCheckOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnCheckOut.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCheckOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnCheckOut.FlatAppearance.BorderSize = 1;
            btnCheckOut.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnCheckOut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnCheckOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCheckOut.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnCheckOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnCheckOut.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnCheckOut.MinimumSize = new System.Drawing.Size(0, 34);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnCheckOut.TabIndex = 5;
            btnCheckOut.Text = "Check-out Yap";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // btnFolio
            // 
            btnFolio.AutoSize = true;
            btnFolio.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnFolio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnFolio.Cursor = System.Windows.Forms.Cursors.Hand;
            btnFolio.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnFolio.FlatAppearance.BorderSize = 1;
            btnFolio.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnFolio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnFolio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnFolio.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnFolio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnFolio.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnFolio.MinimumSize = new System.Drawing.Size(0, 34);
            btnFolio.Name = "btnFolio";
            btnFolio.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnFolio.TabIndex = 6;
            btnFolio.Text = "Folio";
            btnFolio.UseVisualStyleBackColor = false;
            btnFolio.Click += btnFolio_Click;
            // 
            // dgvInHouse
            // 
            dgvInHouse.AllowUserToAddRows = false;
            dgvInHouse.AllowUserToDeleteRows = false;
            dgvInHouse.AllowUserToResizeRows = false;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            dgvInHouse.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            dgvInHouse.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvInHouse.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dgvInHouse.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvInHouse.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInHouse.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle9.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvInHouse.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvInHouse.ColumnHeadersHeight = 38;
            dgvInHouse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvInHouse.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colInHouseId, colInHouseGuest, colInHouseRoom, colInHouseCheckIn, colInHouseCheckOut, colInHouseGuests });
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle10.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(66)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvInHouse.DefaultCellStyle = dataGridViewCellStyle10;
            dgvInHouse.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvInHouse.EnableHeadersVisualStyles = false;
            dgvInHouse.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dgvInHouse.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            dgvInHouse.MultiSelect = false;
            dgvInHouse.Name = "dgvInHouse";
            dgvInHouse.ReadOnly = true;
            dgvInHouse.RowHeadersVisible = false;
            dgvInHouse.RowTemplate.Height = 34;
            dgvInHouse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvInHouse.TabIndex = 2;
            // 
            // CheckInOutView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "CheckInOutView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += CheckInOutView_Load;
            ((System.ComponentModel.ISupportInitialize)dgvArrivals).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInHouse).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            tlpSplit.ResumeLayout(false);
            tlpSplit.PerformLayout();
            tlpArrivals.ResumeLayout(false);
            tlpArrivals.PerformLayout();
            flpArrivalsButtons.ResumeLayout(false);
            flpArrivalsButtons.PerformLayout();
            tlpInHouse.ResumeLayout(false);
            tlpInHouse.PerformLayout();
            flpInHouseButtons.ResumeLayout(false);
            flpInHouseButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArrivalsId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArrivalsGuest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArrivalsRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArrivalsCheckIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArrivalsCheckOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArrivalsGuests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInHouseId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInHouseGuest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInHouseRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInHouseCheckIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInHouseCheckOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInHouseGuests;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tlpSplit;
        private System.Windows.Forms.TableLayoutPanel tlpArrivals;
        private System.Windows.Forms.Label lblArrivalsTitle;
        private System.Windows.Forms.FlowLayoutPanel flpArrivalsButtons;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Button btnArrivalDetails;
        private System.Windows.Forms.DataGridView dgvArrivals;
        private System.Windows.Forms.TableLayoutPanel tlpInHouse;
        private System.Windows.Forms.Label lblInHouseTitle;
        private System.Windows.Forms.FlowLayoutPanel flpInHouseButtons;
        private System.Windows.Forms.Button btnCheckOut;
        private System.Windows.Forms.Button btnFolio;
        private System.Windows.Forms.DataGridView dgvInHouse;
    }
}
