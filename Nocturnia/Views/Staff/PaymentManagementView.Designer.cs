namespace Nocturnia.Views.Staff
{
    partial class PaymentManagementView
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
            lblTitle = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            pnlToolbar = new System.Windows.Forms.Panel();
            pnlBody = new System.Windows.Forms.Panel();
            lblStatus = new System.Windows.Forms.Label();
            colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colGuest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCheckOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            flpToolbar = new System.Windows.Forms.FlowLayoutPanel();
            btnAddCharge = new System.Windows.Forms.Button();
            btnTakePayment = new System.Windows.Forms.Button();
            btnStatement = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();
            tlpSplit = new System.Windows.Forms.TableLayoutPanel();
            tlpLeft = new System.Windows.Forms.TableLayoutPanel();
            lblFoliosTitle = new System.Windows.Forms.Label();
            dgvFolios = new System.Windows.Forms.DataGridView();
            folioPanel = new Nocturnia.Controls.FolioPanel();
            ((System.ComponentModel.ISupportInitialize)dgvFolios).BeginInit();
            pnlToolbar.SuspendLayout();
            pnlBody.SuspendLayout();
            flpToolbar.SuspendLayout();
            tlpSplit.SuspendLayout();
            tlpLeft.SuspendLayout();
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
            lblTitle.Text = "Folio ve Ödeme";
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
            lblDescription.Text = "Ek hizmetler folio'ya borç yazılır. Ödeme birden fazla parça halinde alınabilir.";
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
            // colRoom
            // 
            colRoom.DataPropertyName = "Room";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            colRoom.DefaultCellStyle = dataGridViewCellStyle1;
            colRoom.FillWeight = 22F;
            colRoom.HeaderText = "Oda";
            colRoom.Name = "colRoom";
            colRoom.ReadOnly = true;
            // 
            // colGuest
            // 
            colGuest.DataPropertyName = "Guest";
            colGuest.FillWeight = 48F;
            colGuest.HeaderText = "Misafir";
            colGuest.Name = "colGuest";
            colGuest.ReadOnly = true;
            // 
            // colCheckOut
            // 
            colCheckOut.DataPropertyName = "CheckOut";
            colCheckOut.FillWeight = 30F;
            colCheckOut.HeaderText = "Çıkış";
            colCheckOut.Name = "colCheckOut";
            colCheckOut.ReadOnly = true;
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = System.Drawing.Color.Transparent;
            flpToolbar.Controls.Add(btnAddCharge);
            flpToolbar.Controls.Add(btnTakePayment);
            flpToolbar.Controls.Add(btnStatement);
            flpToolbar.Controls.Add(btnRefresh);
            flpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            flpToolbar.Location = new System.Drawing.Point(0, 0);
            flpToolbar.Margin = new System.Windows.Forms.Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Size = new System.Drawing.Size(844, 52);
            flpToolbar.TabIndex = 5;
            // 
            // btnAddCharge
            // 
            btnAddCharge.AutoSize = true;
            btnAddCharge.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnAddCharge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnAddCharge.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddCharge.Enabled = false;
            btnAddCharge.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnAddCharge.FlatAppearance.BorderSize = 1;
            btnAddCharge.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnAddCharge.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnAddCharge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddCharge.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnAddCharge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnAddCharge.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnAddCharge.MinimumSize = new System.Drawing.Size(0, 34);
            btnAddCharge.Name = "btnAddCharge";
            btnAddCharge.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnAddCharge.TabIndex = 1;
            btnAddCharge.Text = "Hizmet Ekle";
            btnAddCharge.UseVisualStyleBackColor = false;
            btnAddCharge.Click += btnAddCharge_Click;
            // 
            // btnTakePayment
            // 
            btnTakePayment.AutoSize = true;
            btnTakePayment.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnTakePayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnTakePayment.Cursor = System.Windows.Forms.Cursors.Hand;
            btnTakePayment.Enabled = false;
            btnTakePayment.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnTakePayment.FlatAppearance.BorderSize = 1;
            btnTakePayment.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnTakePayment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnTakePayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTakePayment.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnTakePayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnTakePayment.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnTakePayment.MinimumSize = new System.Drawing.Size(0, 34);
            btnTakePayment.Name = "btnTakePayment";
            btnTakePayment.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnTakePayment.TabIndex = 2;
            btnTakePayment.Text = "Ödeme Al";
            btnTakePayment.UseVisualStyleBackColor = false;
            btnTakePayment.Click += btnTakePayment_Click;
            // 
            // btnStatement
            // 
            btnStatement.AutoSize = true;
            btnStatement.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnStatement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnStatement.Cursor = System.Windows.Forms.Cursors.Hand;
            btnStatement.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnStatement.FlatAppearance.BorderSize = 1;
            btnStatement.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnStatement.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnStatement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStatement.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnStatement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnStatement.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnStatement.MinimumSize = new System.Drawing.Size(0, 34);
            btnStatement.Name = "btnStatement";
            btnStatement.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnStatement.TabIndex = 3;
            btnStatement.Text = "Döküm / Yazdır";
            btnStatement.UseVisualStyleBackColor = false;
            btnStatement.Click += btnStatement_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnRefresh.BackColor = System.Drawing.Color.Transparent;
            btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnRefresh.MinimumSize = new System.Drawing.Size(0, 34);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // tlpSplit
            // 
            tlpSplit.BackColor = System.Drawing.Color.Transparent;
            tlpSplit.ColumnCount = 2;
            tlpSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            tlpSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpSplit.Controls.Add(tlpLeft, 0, 0);
            tlpSplit.Controls.Add(folioPanel, 1, 0);
            tlpSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpSplit.Location = new System.Drawing.Point(0, 0);
            tlpSplit.Name = "tlpSplit";
            tlpSplit.RowCount = 1;
            tlpSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpSplit.Size = new System.Drawing.Size(844, 406);
            tlpSplit.TabIndex = 0;
            // 
            // tlpLeft
            // 
            tlpLeft.BackColor = System.Drawing.Color.Transparent;
            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpLeft.Controls.Add(lblFoliosTitle, 0, 0);
            tlpLeft.Controls.Add(dgvFolios, 0, 1);
            tlpLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpLeft.Margin = new System.Windows.Forms.Padding(0, 0, 20, 0);
            tlpLeft.Name = "tlpLeft";
            tlpLeft.RowCount = 2;
            tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpLeft.TabIndex = 0;
            // 
            // lblFoliosTitle
            // 
            lblFoliosTitle.AutoSize = true;
            lblFoliosTitle.BackColor = System.Drawing.Color.Transparent;
            lblFoliosTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblFoliosTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblFoliosTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            lblFoliosTitle.Name = "lblFoliosTitle";
            lblFoliosTitle.TabIndex = 0;
            lblFoliosTitle.Text = "Açık folio'lar (konaklayanlar)";
            // 
            // dgvFolios
            // 
            dgvFolios.AllowUserToAddRows = false;
            dgvFolios.AllowUserToDeleteRows = false;
            dgvFolios.AllowUserToResizeRows = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            dgvFolios.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvFolios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvFolios.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dgvFolios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvFolios.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvFolios.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvFolios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvFolios.ColumnHeadersHeight = 38;
            dgvFolios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvFolios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colRoom, colGuest, colCheckOut });
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(66)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvFolios.DefaultCellStyle = dataGridViewCellStyle4;
            dgvFolios.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvFolios.EnableHeadersVisualStyles = false;
            dgvFolios.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dgvFolios.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            dgvFolios.MultiSelect = false;
            dgvFolios.Name = "dgvFolios";
            dgvFolios.ReadOnly = true;
            dgvFolios.RowHeadersVisible = false;
            dgvFolios.RowTemplate.Height = 34;
            dgvFolios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvFolios.TabIndex = 1;
            dgvFolios.SelectionChanged += dgvFolios_SelectionChanged;
            // 
            // folioPanel
            // 
            folioPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            folioPanel.Name = "folioPanel";
            folioPanel.TabIndex = 1;
            // 
            // PaymentManagementView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "PaymentManagementView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += PaymentManagementView_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFolios).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            tlpSplit.ResumeLayout(false);
            tlpSplit.PerformLayout();
            tlpLeft.ResumeLayout(false);
            tlpLeft.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGuest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCheckOut;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Button btnAddCharge;
        private System.Windows.Forms.Button btnTakePayment;
        private System.Windows.Forms.Button btnStatement;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tlpSplit;
        private System.Windows.Forms.TableLayoutPanel tlpLeft;
        private System.Windows.Forms.Label lblFoliosTitle;
        private System.Windows.Forms.DataGridView dgvFolios;
        private Nocturnia.Controls.FolioPanel folioPanel;
    }
}
