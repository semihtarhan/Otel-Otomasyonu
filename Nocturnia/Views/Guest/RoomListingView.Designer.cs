namespace Nocturnia.Views.Guest
{
    partial class RoomListingView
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
            lblTitle = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            pnlToolbar = new System.Windows.Forms.Panel();
            pnlBody = new System.Windows.Forms.Panel();
            lblStatus = new System.Windows.Forms.Label();
            flpToolbar = new System.Windows.Forms.FlowLayoutPanel();
            lblCheckIn = new System.Windows.Forms.Label();
            dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            lblCheckOut = new System.Windows.Forms.Label();
            dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            lblGuests = new System.Windows.Forms.Label();
            nudGuests = new System.Windows.Forms.NumericUpDown();
            btnSearch = new System.Windows.Forms.Button();
            flpCards = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)nudGuests).BeginInit();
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
            lblTitle.Text = "Oda Ara";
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
            lblDescription.Text = "Giriş-çıkış tarihi ve kişi sayısı seçin; yalnızca bu tarihlerde müsait odalar listelenir.";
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
            pnlBody.Controls.Add(flpCards);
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
            // flpToolbar
            // 
            flpToolbar.BackColor = System.Drawing.Color.Transparent;
            flpToolbar.Controls.Add(lblCheckIn);
            flpToolbar.Controls.Add(dtpCheckIn);
            flpToolbar.Controls.Add(lblCheckOut);
            flpToolbar.Controls.Add(dtpCheckOut);
            flpToolbar.Controls.Add(lblGuests);
            flpToolbar.Controls.Add(nudGuests);
            flpToolbar.Controls.Add(btnSearch);
            flpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            flpToolbar.Location = new System.Drawing.Point(0, 0);
            flpToolbar.Margin = new System.Windows.Forms.Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Size = new System.Drawing.Size(844, 52);
            flpToolbar.TabIndex = 7;
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.BackColor = System.Drawing.Color.Transparent;
            lblCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCheckIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblCheckIn.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.TabIndex = 0;
            lblCheckIn.Text = "Giriş";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.CustomFormat = "dd.MM.yyyy";
            dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpCheckIn.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new System.Drawing.Size(130, 25);
            dtpCheckIn.TabIndex = 1;
            dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.BackColor = System.Drawing.Color.Transparent;
            lblCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCheckOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblCheckOut.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.TabIndex = 2;
            lblCheckOut.Text = "Çıkış";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.CustomFormat = "dd.MM.yyyy";
            dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpCheckOut.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new System.Drawing.Size(130, 25);
            dtpCheckOut.TabIndex = 3;
            // 
            // lblGuests
            // 
            lblGuests.AutoSize = true;
            lblGuests.BackColor = System.Drawing.Color.Transparent;
            lblGuests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblGuests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblGuests.Margin = new System.Windows.Forms.Padding(0, 9, 6, 0);
            lblGuests.Name = "lblGuests";
            lblGuests.TabIndex = 4;
            lblGuests.Text = "Kişi";
            // 
            // nudGuests
            // 
            nudGuests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(31)))), ((int)(((byte)(38)))));
            nudGuests.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudGuests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            nudGuests.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            nudGuests.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            nudGuests.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudGuests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudGuests.Name = "nudGuests";
            nudGuests.Size = new System.Drawing.Size(70, 25);
            nudGuests.TabIndex = 5;
            nudGuests.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // btnSearch
            // 
            btnSearch.AutoSize = true;
            btnSearch.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnSearch.FlatAppearance.BorderSize = 1;
            btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnSearch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnSearch.MinimumSize = new System.Drawing.Size(0, 34);
            btnSearch.Name = "btnSearch";
            btnSearch.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Müsait Odaları Ara";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // flpCards
            // 
            flpCards.AutoScroll = true;
            flpCards.BackColor = System.Drawing.Color.Transparent;
            flpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            flpCards.Name = "flpCards";
            flpCards.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            flpCards.TabIndex = 0;
            // 
            // RoomListingView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "RoomListingView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += RoomListingView_Load;
            ((System.ComponentModel.ISupportInitialize)nudGuests).EndInit();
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
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.Label lblGuests;
        private System.Windows.Forms.NumericUpDown nudGuests;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.FlowLayoutPanel flpCards;
    }
}
