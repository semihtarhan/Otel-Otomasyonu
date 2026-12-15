namespace Nocturnia.Views.Staff
{
    partial class HousekeepingView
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
            colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colRoomStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colAssigned = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            flpManage = new System.Windows.Forms.FlowLayoutPanel();
            lblAssignee = new System.Windows.Forms.Label();
            cmbAssignee = new System.Windows.Forms.ComboBox();
            btnAssign = new System.Windows.Forms.Button();
            lblRoom = new System.Windows.Forms.Label();
            cmbRoom = new System.Windows.Forms.ComboBox();
            lblNote = new System.Windows.Forms.Label();
            txtNote = new System.Windows.Forms.TextBox();
            btnCreateTask = new System.Windows.Forms.Button();
            flpMain = new System.Windows.Forms.FlowLayoutPanel();
            chkOpenOnly = new System.Windows.Forms.CheckBox();
            btnAdvance = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();
            dgvTasks = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            pnlToolbar.SuspendLayout();
            pnlBody.SuspendLayout();
            flpManage.SuspendLayout();
            flpMain.SuspendLayout();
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
            lblTitle.Text = "Kat Hizmetleri";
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
            lblDescription.Text = "Check-out sonrası görevler otomatik açılır. Kontrol adımını müdür veya yönetici onaylar.";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = System.Drawing.Color.Transparent;
            pnlToolbar.Controls.Add(flpManage);
            pnlToolbar.Controls.Add(flpMain);
            pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlToolbar.Location = new System.Drawing.Point(28, 96);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new System.Drawing.Size(844, 96);
            pnlToolbar.TabIndex = 2;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = System.Drawing.Color.Transparent;
            pnlBody.Controls.Add(dgvTasks);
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
            colRoom.FillWeight = 8F;
            colRoom.HeaderText = "Oda";
            colRoom.Name = "colRoom";
            colRoom.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 14F;
            colStatus.HeaderText = "Görev durumu";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colRoomStatus
            // 
            colRoomStatus.DataPropertyName = "RoomStatus";
            colRoomStatus.FillWeight = 12F;
            colRoomStatus.HeaderText = "Oda durumu";
            colRoomStatus.Name = "colRoomStatus";
            colRoomStatus.ReadOnly = true;
            // 
            // colAssigned
            // 
            colAssigned.DataPropertyName = "Assigned";
            colAssigned.FillWeight = 16F;
            colAssigned.HeaderText = "Atanan";
            colAssigned.Name = "colAssigned";
            colAssigned.ReadOnly = true;
            // 
            // colNote
            // 
            colNote.DataPropertyName = "Note";
            colNote.FillWeight = 32F;
            colNote.HeaderText = "Not";
            colNote.Name = "colNote";
            colNote.ReadOnly = true;
            // 
            // colCreated
            // 
            colCreated.DataPropertyName = "Created";
            colCreated.FillWeight = 18F;
            colCreated.HeaderText = "Açılış";
            colCreated.Name = "colCreated";
            colCreated.ReadOnly = true;
            // 
            // flpManage
            // 
            flpManage.BackColor = System.Drawing.Color.Transparent;
            flpManage.Controls.Add(lblAssignee);
            flpManage.Controls.Add(cmbAssignee);
            flpManage.Controls.Add(btnAssign);
            flpManage.Controls.Add(lblRoom);
            flpManage.Controls.Add(cmbRoom);
            flpManage.Controls.Add(lblNote);
            flpManage.Controls.Add(txtNote);
            flpManage.Controls.Add(btnCreateTask);
            flpManage.Dock = System.Windows.Forms.DockStyle.Fill;
            flpManage.Margin = new System.Windows.Forms.Padding(0);
            flpManage.Name = "flpManage";
            flpManage.TabIndex = 12;
            // 
            // lblAssignee
            // 
            lblAssignee.AutoSize = true;
            lblAssignee.BackColor = System.Drawing.Color.Transparent;
            lblAssignee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblAssignee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblAssignee.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblAssignee.Name = "lblAssignee";
            lblAssignee.TabIndex = 4;
            lblAssignee.Text = "Personel";
            // 
            // cmbAssignee
            // 
            cmbAssignee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            cmbAssignee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbAssignee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbAssignee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            cmbAssignee.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            cmbAssignee.Name = "cmbAssignee";
            cmbAssignee.Size = new System.Drawing.Size(200, 25);
            cmbAssignee.TabIndex = 5;
            // 
            // btnAssign
            // 
            btnAssign.AutoSize = true;
            btnAssign.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnAssign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnAssign.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAssign.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnAssign.FlatAppearance.BorderSize = 1;
            btnAssign.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnAssign.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAssign.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnAssign.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnAssign.Margin = new System.Windows.Forms.Padding(0, 0, 20, 0);
            btnAssign.MinimumSize = new System.Drawing.Size(0, 34);
            btnAssign.Name = "btnAssign";
            btnAssign.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnAssign.TabIndex = 6;
            btnAssign.Text = "Ata";
            btnAssign.UseVisualStyleBackColor = false;
            btnAssign.Click += btnAssign_Click;
            // 
            // lblRoom
            // 
            lblRoom.AutoSize = true;
            lblRoom.BackColor = System.Drawing.Color.Transparent;
            lblRoom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblRoom.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblRoom.Name = "lblRoom";
            lblRoom.TabIndex = 7;
            lblRoom.Text = "Oda";
            // 
            // cmbRoom
            // 
            cmbRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cmbRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            cmbRoom.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            cmbRoom.Name = "cmbRoom";
            cmbRoom.Size = new System.Drawing.Size(110, 25);
            cmbRoom.TabIndex = 8;
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.BackColor = System.Drawing.Color.Transparent;
            lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblNote.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblNote.Name = "lblNote";
            lblNote.TabIndex = 9;
            lblNote.Text = "Not";
            // 
            // txtNote
            // 
            txtNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            txtNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            txtNote.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            txtNote.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            txtNote.Name = "txtNote";
            txtNote.PlaceholderText = "Not (isteğe bağlı)";
            txtNote.Size = new System.Drawing.Size(200, 25);
            txtNote.TabIndex = 10;
            // 
            // btnCreateTask
            // 
            btnCreateTask.AutoSize = true;
            btnCreateTask.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnCreateTask.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnCreateTask.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCreateTask.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnCreateTask.FlatAppearance.BorderSize = 1;
            btnCreateTask.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnCreateTask.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnCreateTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCreateTask.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnCreateTask.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnCreateTask.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnCreateTask.MinimumSize = new System.Drawing.Size(0, 34);
            btnCreateTask.Name = "btnCreateTask";
            btnCreateTask.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnCreateTask.TabIndex = 11;
            btnCreateTask.Text = "Görev Aç";
            btnCreateTask.UseVisualStyleBackColor = false;
            btnCreateTask.Click += btnCreateTask_Click;
            // 
            // flpMain
            // 
            flpMain.BackColor = System.Drawing.Color.Transparent;
            flpMain.Controls.Add(chkOpenOnly);
            flpMain.Controls.Add(btnAdvance);
            flpMain.Controls.Add(btnRefresh);
            flpMain.Dock = System.Windows.Forms.DockStyle.Top;
            flpMain.Margin = new System.Windows.Forms.Padding(0);
            flpMain.Name = "flpMain";
            flpMain.Size = new System.Drawing.Size(844, 44);
            flpMain.TabIndex = 3;
            // 
            // chkOpenOnly
            // 
            chkOpenOnly.AutoSize = true;
            chkOpenOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            chkOpenOnly.Checked = true;
            chkOpenOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            chkOpenOnly.Margin = new System.Windows.Forms.Padding(0, 8, 12, 0);
            chkOpenOnly.Name = "chkOpenOnly";
            chkOpenOnly.TabIndex = 0;
            chkOpenOnly.Text = "Yalnızca açık görevler";
            chkOpenOnly.CheckedChanged += chkOpenOnly_CheckedChanged;
            // 
            // btnAdvance
            // 
            btnAdvance.AutoSize = true;
            btnAdvance.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnAdvance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnAdvance.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAdvance.Enabled = false;
            btnAdvance.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnAdvance.FlatAppearance.BorderSize = 1;
            btnAdvance.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnAdvance.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnAdvance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdvance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnAdvance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnAdvance.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnAdvance.MinimumSize = new System.Drawing.Size(0, 34);
            btnAdvance.Name = "btnAdvance";
            btnAdvance.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnAdvance.TabIndex = 1;
            btnAdvance.Text = "Sonraki Adım";
            btnAdvance.UseVisualStyleBackColor = false;
            btnAdvance.Click += btnAdvance_Click;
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
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvTasks
            // 
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.AllowUserToDeleteRows = false;
            dgvTasks.AllowUserToResizeRows = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            dgvTasks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvTasks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dgvTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvTasks.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTasks.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvTasks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvTasks.ColumnHeadersHeight = 38;
            dgvTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTasks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colRoom, colStatus, colRoomStatus, colAssigned, colNote, colCreated });
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(66)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvTasks.DefaultCellStyle = dataGridViewCellStyle4;
            dgvTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvTasks.EnableHeadersVisualStyles = false;
            dgvTasks.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            dgvTasks.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            dgvTasks.MultiSelect = false;
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.RowTemplate.Height = 34;
            dgvTasks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.TabIndex = 0;
            dgvTasks.CellFormatting += dgvTasks_CellFormatting;
            dgvTasks.SelectionChanged += dgvTasks_SelectionChanged;
            // 
            // HousekeepingView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "HousekeepingView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += HousekeepingView_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            flpManage.ResumeLayout(false);
            flpManage.PerformLayout();
            flpMain.ResumeLayout(false);
            flpMain.PerformLayout();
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAssigned;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreated;
        private System.Windows.Forms.FlowLayoutPanel flpManage;
        private System.Windows.Forms.Label lblAssignee;
        private System.Windows.Forms.ComboBox cmbAssignee;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.ComboBox cmbRoom;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Button btnCreateTask;
        private System.Windows.Forms.FlowLayoutPanel flpMain;
        private System.Windows.Forms.CheckBox chkOpenOnly;
        private System.Windows.Forms.Button btnAdvance;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvTasks;
    }
}
