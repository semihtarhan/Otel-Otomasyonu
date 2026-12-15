namespace Nocturnia.Controls
{
    partial class FolioPanel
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
            colChargeDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colChargeType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colChargeDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colChargeQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colChargeUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colChargeTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPaymentDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPaymentMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPaymentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPaymentAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            tlpLayout = new System.Windows.Forms.TableLayoutPanel();
            flpHeader = new System.Windows.Forms.FlowLayoutPanel();
            lblHeader = new System.Windows.Forms.Label();
            lblSubHeader = new System.Windows.Forms.Label();
            flpCards = new System.Windows.Forms.FlowLayoutPanel();
            totalCard = new Nocturnia.Controls.Shared.MetricCardControl();
            paidCard = new Nocturnia.Controls.Shared.MetricCardControl();
            balanceCard = new Nocturnia.Controls.Shared.MetricCardControl();
            lblChargesTitle = new System.Windows.Forms.Label();
            dgvCharges = new System.Windows.Forms.DataGridView();
            lblPaymentsTitle = new System.Windows.Forms.Label();
            dgvPayments = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCharges).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            tlpLayout.SuspendLayout();
            flpHeader.SuspendLayout();
            flpCards.SuspendLayout();
            SuspendLayout();
            // 
            // colChargeDate
            // 
            colChargeDate.DataPropertyName = "Date";
            colChargeDate.FillWeight = 18F;
            colChargeDate.HeaderText = "Tarih";
            colChargeDate.Name = "colChargeDate";
            colChargeDate.ReadOnly = true;
            // 
            // colChargeType
            // 
            colChargeType.DataPropertyName = "Type";
            colChargeType.FillWeight = 14F;
            colChargeType.HeaderText = "Tür";
            colChargeType.Name = "colChargeType";
            colChargeType.ReadOnly = true;
            // 
            // colChargeDescription
            // 
            colChargeDescription.DataPropertyName = "Description";
            colChargeDescription.FillWeight = 30F;
            colChargeDescription.HeaderText = "Açıklama";
            colChargeDescription.Name = "colChargeDescription";
            colChargeDescription.ReadOnly = true;
            // 
            // colChargeQuantity
            // 
            colChargeQuantity.DataPropertyName = "Quantity";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            colChargeQuantity.DefaultCellStyle = dataGridViewCellStyle1;
            colChargeQuantity.FillWeight = 10F;
            colChargeQuantity.HeaderText = "Miktar";
            colChargeQuantity.Name = "colChargeQuantity";
            colChargeQuantity.ReadOnly = true;
            // 
            // colChargeUnitPrice
            // 
            colChargeUnitPrice.DataPropertyName = "UnitPrice";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N2";
            colChargeUnitPrice.DefaultCellStyle = dataGridViewCellStyle2;
            colChargeUnitPrice.FillWeight = 14F;
            colChargeUnitPrice.HeaderText = "Birim Fiyat";
            colChargeUnitPrice.Name = "colChargeUnitPrice";
            colChargeUnitPrice.ReadOnly = true;
            // 
            // colChargeTotal
            // 
            colChargeTotal.DataPropertyName = "Total";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            colChargeTotal.DefaultCellStyle = dataGridViewCellStyle3;
            colChargeTotal.FillWeight = 14F;
            colChargeTotal.HeaderText = "Tutar";
            colChargeTotal.Name = "colChargeTotal";
            colChargeTotal.ReadOnly = true;
            // 
            // colPaymentDate
            // 
            colPaymentDate.DataPropertyName = "Date";
            colPaymentDate.FillWeight = 25F;
            colPaymentDate.HeaderText = "Tarih";
            colPaymentDate.Name = "colPaymentDate";
            colPaymentDate.ReadOnly = true;
            // 
            // colPaymentMethod
            // 
            colPaymentMethod.DataPropertyName = "Method";
            colPaymentMethod.FillWeight = 25F;
            colPaymentMethod.HeaderText = "Yöntem";
            colPaymentMethod.Name = "colPaymentMethod";
            colPaymentMethod.ReadOnly = true;
            // 
            // colPaymentStatus
            // 
            colPaymentStatus.DataPropertyName = "Status";
            colPaymentStatus.FillWeight = 25F;
            colPaymentStatus.HeaderText = "Durum";
            colPaymentStatus.Name = "colPaymentStatus";
            colPaymentStatus.ReadOnly = true;
            // 
            // colPaymentAmount
            // 
            colPaymentAmount.DataPropertyName = "Amount";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            colPaymentAmount.DefaultCellStyle = dataGridViewCellStyle4;
            colPaymentAmount.FillWeight = 25F;
            colPaymentAmount.HeaderText = "Tutar";
            colPaymentAmount.Name = "colPaymentAmount";
            colPaymentAmount.ReadOnly = true;
            // 
            // tlpLayout
            // 
            tlpLayout.BackColor = System.Drawing.Color.Transparent;
            tlpLayout.ColumnCount = 1;
            tlpLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpLayout.Controls.Add(flpHeader, 0, 0);
            tlpLayout.Controls.Add(flpCards, 0, 1);
            tlpLayout.Controls.Add(lblChargesTitle, 0, 2);
            tlpLayout.Controls.Add(dgvCharges, 0, 3);
            tlpLayout.Controls.Add(lblPaymentsTitle, 0, 4);
            tlpLayout.Controls.Add(dgvPayments, 0, 5);
            tlpLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpLayout.Location = new System.Drawing.Point(0, 0);
            tlpLayout.Name = "tlpLayout";
            tlpLayout.RowCount = 6;
            tlpLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            tlpLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            tlpLayout.Size = new System.Drawing.Size(760, 560);
            tlpLayout.TabIndex = 0;
            // 
            // flpHeader
            // 
            flpHeader.AutoSize = true;
            flpHeader.BackColor = System.Drawing.Color.Transparent;
            flpHeader.Controls.Add(lblHeader);
            flpHeader.Controls.Add(lblSubHeader);
            flpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            flpHeader.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flpHeader.Name = "flpHeader";
            flpHeader.TabIndex = 0;
            flpHeader.WrapContents = false;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.BackColor = System.Drawing.Color.Transparent;
            lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblHeader.Name = "lblHeader";
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Folio";
            // 
            // lblSubHeader
            // 
            lblSubHeader.AutoSize = true;
            lblSubHeader.BackColor = System.Drawing.Color.Transparent;
            lblSubHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.TabIndex = 1;
            lblSubHeader.Text = "Konaklama bilgisi";
            // 
            // flpCards
            // 
            flpCards.AutoSize = true;
            flpCards.BackColor = System.Drawing.Color.Transparent;
            flpCards.Controls.Add(totalCard);
            flpCards.Controls.Add(paidCard);
            flpCards.Controls.Add(balanceCard);
            flpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            flpCards.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            flpCards.Name = "flpCards";
            flpCards.TabIndex = 1;
            // 
            // totalCard
            // 
            totalCard.Accent = Nocturnia.Controls.AccentRole.Accent;
            totalCard.Location = new System.Drawing.Point(0, 0);
            totalCard.Name = "totalCard";
            totalCard.Size = new System.Drawing.Size(200, 112);
            totalCard.TabIndex = 0;
            totalCard.Title = "Toplam ücret";
            // 
            // paidCard
            // 
            paidCard.Accent = Nocturnia.Controls.AccentRole.Success;
            paidCard.Location = new System.Drawing.Point(216, 0);
            paidCard.Name = "paidCard";
            paidCard.Size = new System.Drawing.Size(200, 112);
            paidCard.TabIndex = 0;
            paidCard.Title = "Ödenen";
            // 
            // balanceCard
            // 
            balanceCard.Accent = Nocturnia.Controls.AccentRole.Warning;
            balanceCard.Location = new System.Drawing.Point(432, 0);
            balanceCard.Name = "balanceCard";
            balanceCard.Size = new System.Drawing.Size(200, 112);
            balanceCard.TabIndex = 0;
            balanceCard.Title = "Kalan bakiye";
            // 
            // lblChargesTitle
            // 
            lblChargesTitle.AutoSize = true;
            lblChargesTitle.BackColor = System.Drawing.Color.Transparent;
            lblChargesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblChargesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblChargesTitle.Margin = new System.Windows.Forms.Padding(0, 8, 0, 4);
            lblChargesTitle.Name = "lblChargesTitle";
            lblChargesTitle.TabIndex = 2;
            lblChargesTitle.Text = "Ücretler (oda ve ek hizmetler)";
            // 
            // dgvCharges
            // 
            dgvCharges.AllowUserToAddRows = false;
            dgvCharges.AllowUserToDeleteRows = false;
            dgvCharges.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            dgvCharges.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvCharges.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvCharges.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dgvCharges.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvCharges.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCharges.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvCharges.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvCharges.ColumnHeadersHeight = 38;
            dgvCharges.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCharges.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colChargeDate, colChargeType, colChargeDescription, colChargeQuantity, colChargeUnitPrice, colChargeTotal });
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(66)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvCharges.DefaultCellStyle = dataGridViewCellStyle7;
            dgvCharges.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvCharges.EnableHeadersVisualStyles = false;
            dgvCharges.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dgvCharges.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            dgvCharges.MultiSelect = false;
            dgvCharges.Name = "dgvCharges";
            dgvCharges.ReadOnly = true;
            dgvCharges.RowHeadersVisible = false;
            dgvCharges.RowTemplate.Height = 34;
            dgvCharges.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvCharges.TabIndex = 3;
            // 
            // lblPaymentsTitle
            // 
            lblPaymentsTitle.AutoSize = true;
            lblPaymentsTitle.BackColor = System.Drawing.Color.Transparent;
            lblPaymentsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblPaymentsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblPaymentsTitle.Margin = new System.Windows.Forms.Padding(0, 8, 0, 4);
            lblPaymentsTitle.Name = "lblPaymentsTitle";
            lblPaymentsTitle.TabIndex = 4;
            lblPaymentsTitle.Text = "Ödemeler";
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AllowUserToDeleteRows = false;
            dgvPayments.AllowUserToResizeRows = false;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            dgvPayments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dgvPayments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvPayments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPayments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle9.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvPayments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvPayments.ColumnHeadersHeight = 38;
            dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colPaymentDate, colPaymentMethod, colPaymentStatus, colPaymentAmount });
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle10.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(66)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvPayments.DefaultCellStyle = dataGridViewCellStyle10;
            dgvPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvPayments.EnableHeadersVisualStyles = false;
            dgvPayments.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dgvPayments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            dgvPayments.MultiSelect = false;
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.RowTemplate.Height = 34;
            dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.TabIndex = 5;
            dgvPayments.CellFormatting += dgvPayments_CellFormatting;
            // 
            // FolioPanel
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(tlpLayout);
            Name = "FolioPanel";
            Size = new System.Drawing.Size(760, 560);
            ((System.ComponentModel.ISupportInitialize)dgvCharges).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            tlpLayout.ResumeLayout(false);
            tlpLayout.PerformLayout();
            flpHeader.ResumeLayout(false);
            flpHeader.PerformLayout();
            flpCards.ResumeLayout(false);
            flpCards.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridViewTextBoxColumn colChargeDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChargeType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChargeDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChargeQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChargeUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChargeTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentAmount;
        private System.Windows.Forms.TableLayoutPanel tlpLayout;
        private System.Windows.Forms.FlowLayoutPanel flpHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubHeader;
        private System.Windows.Forms.FlowLayoutPanel flpCards;
        private Nocturnia.Controls.Shared.MetricCardControl totalCard;
        private Nocturnia.Controls.Shared.MetricCardControl paidCard;
        private Nocturnia.Controls.Shared.MetricCardControl balanceCard;
        private System.Windows.Forms.Label lblChargesTitle;
        private System.Windows.Forms.DataGridView dgvCharges;
        private System.Windows.Forms.Label lblPaymentsTitle;
        private System.Windows.Forms.DataGridView dgvPayments;
    }
}
