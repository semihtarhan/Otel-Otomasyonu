namespace Nocturnia.Views.Staff
{
    partial class ServiceManagementView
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
            lblTitle = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            pnlToolbar = new System.Windows.Forms.Panel();
            pnlBody = new System.Windows.Forms.Panel();
            lblStatus = new System.Windows.Forms.Label();
            colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            flpToolbar = new System.Windows.Forms.FlowLayoutPanel();
            btnNew = new System.Windows.Forms.Button();
            btnEdit = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();
            dgvServices = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvServices).BeginInit();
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
            lblTitle.Text = "Hizmet Kataloğu";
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
            lblDescription.Text = "Fiyat değişikliği yalnızca bundan sonra eklenecek folio satırlarını etkiler.";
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
            pnlBody.Controls.Add(dgvServices);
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
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.FillWeight = 30F;
            colName.HeaderText = "Hizmet";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colDescription
            // 
            colDescription.DataPropertyName = "Description";
            colDescription.FillWeight = 45F;
            colDescription.HeaderText = "Açıklama";
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N2";
            colPrice.DefaultCellStyle = dataGridViewCellStyle1;
            colPrice.FillWeight = 15F;
            colPrice.HeaderText = "Birim fiyat (₺)";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colActive
            // 
            colActive.DataPropertyName = "Active";
            colActive.FillWeight = 10F;
            colActive.HeaderText = "Durum";
            colActive.Name = "colActive";
            colActive.ReadOnly = true;
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = System.Drawing.Color.Transparent;
            flpToolbar.Controls.Add(btnNew);
            flpToolbar.Controls.Add(btnEdit);
            flpToolbar.Controls.Add(btnRefresh);
            flpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            flpToolbar.Location = new System.Drawing.Point(0, 0);
            flpToolbar.Margin = new System.Windows.Forms.Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Size = new System.Drawing.Size(844, 52);
            flpToolbar.TabIndex = 0;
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
            btnNew.Location = new System.Drawing.Point(0, 0);
            btnNew.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnNew.MinimumSize = new System.Drawing.Size(0, 34);
            btnNew.Name = "btnNew";
            btnNew.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnNew.TabIndex = 0;
            btnNew.Text = "Yeni Hizmet";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.AutoSize = true;
            btnEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnEdit.FlatAppearance.BorderSize = 1;
            btnEdit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnEdit.Location = new System.Drawing.Point(120, 0);
            btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnEdit.MinimumSize = new System.Drawing.Size(0, 34);
            btnEdit.Name = "btnEdit";
            btnEdit.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Düzenle";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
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
            btnRefresh.Location = new System.Drawing.Point(220, 0);
            btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnRefresh.MinimumSize = new System.Drawing.Size(0, 34);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvServices
            // 
            dgvServices.AllowUserToAddRows = false;
            dgvServices.AllowUserToDeleteRows = false;
            dgvServices.AllowUserToResizeRows = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            dgvServices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvServices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvServices.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dgvServices.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvServices.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvServices.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvServices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvServices.ColumnHeadersHeight = 38;
            dgvServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvServices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colName, colDescription, colPrice, colActive });
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(66)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvServices.DefaultCellStyle = dataGridViewCellStyle4;
            dgvServices.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvServices.EnableHeadersVisualStyles = false;
            dgvServices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dgvServices.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            dgvServices.Location = new System.Drawing.Point(0, 0);
            dgvServices.MultiSelect = false;
            dgvServices.Name = "dgvServices";
            dgvServices.ReadOnly = true;
            dgvServices.RowHeadersVisible = false;
            dgvServices.RowTemplate.Height = 34;
            dgvServices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvServices.Size = new System.Drawing.Size(844, 406);
            dgvServices.TabIndex = 0;
            dgvServices.CellDoubleClick += dgvServices_CellDoubleClick;
            // 
            // ServiceManagementView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "ServiceManagementView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += ServiceManagementView_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServices).EndInit();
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActive;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvServices;
    }
}
