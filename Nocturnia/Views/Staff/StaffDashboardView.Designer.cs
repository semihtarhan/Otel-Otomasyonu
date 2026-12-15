namespace Nocturnia.Views.Staff
{
    partial class StaffDashboardView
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
            btnRefresh = new System.Windows.Forms.Button();
            flpLayout = new System.Windows.Forms.FlowLayoutPanel();
            lblRoomsTitle = new System.Windows.Forms.Label();
            flpRooms = new System.Windows.Forms.FlowLayoutPanel();
            totalCard = new Nocturnia.Controls.Shared.MetricCardControl();
            availableCard = new Nocturnia.Controls.Shared.MetricCardControl();
            occupiedCard = new Nocturnia.Controls.Shared.MetricCardControl();
            cleaningCard = new Nocturnia.Controls.Shared.MetricCardControl();
            maintenanceCard = new Nocturnia.Controls.Shared.MetricCardControl();
            lblOperationsTitle = new System.Windows.Forms.Label();
            flpOperations = new System.Windows.Forms.FlowLayoutPanel();
            arrivalsCard = new Nocturnia.Controls.Shared.MetricCardControl();
            departuresCard = new Nocturnia.Controls.Shared.MetricCardControl();
            activeCard = new Nocturnia.Controls.Shared.MetricCardControl();
            pendingCard = new Nocturnia.Controls.Shared.MetricCardControl();
            occupancyCard = new Nocturnia.Controls.Shared.MetricCardControl();
            lblCollectionsTitle = new System.Windows.Forms.Label();
            flpCollections = new System.Windows.Forms.FlowLayoutPanel();
            todayCollectionCard = new Nocturnia.Controls.Shared.MetricCardControl();
            monthCollectionCard = new Nocturnia.Controls.Shared.MetricCardControl();
            lblBoardTitle = new System.Windows.Forms.Label();
            flpBoard = new System.Windows.Forms.FlowLayoutPanel();
            pnlToolbar.SuspendLayout();
            pnlBody.SuspendLayout();
            flpToolbar.SuspendLayout();
            flpLayout.SuspendLayout();
            flpRooms.SuspendLayout();
            flpOperations.SuspendLayout();
            flpCollections.SuspendLayout();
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
            lblTitle.Text = "Gösterge Paneli";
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
            lblDescription.Text = "Tahsilat yalnızca başarılı ödemelerden hesaplanır.";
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
            pnlBody.Controls.Add(flpLayout);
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
            flpToolbar.Controls.Add(btnRefresh);
            flpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            flpToolbar.Location = new System.Drawing.Point(0, 0);
            flpToolbar.Margin = new System.Windows.Forms.Padding(0);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Size = new System.Drawing.Size(844, 52);
            flpToolbar.TabIndex = 22;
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
            btnRefresh.TabIndex = 21;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // flpLayout
            // 
            flpLayout.AutoScroll = true;
            flpLayout.BackColor = System.Drawing.Color.Transparent;
            flpLayout.Controls.Add(lblRoomsTitle);
            flpLayout.Controls.Add(flpRooms);
            flpLayout.Controls.Add(lblOperationsTitle);
            flpLayout.Controls.Add(flpOperations);
            flpLayout.Controls.Add(lblCollectionsTitle);
            flpLayout.Controls.Add(flpCollections);
            flpLayout.Controls.Add(lblBoardTitle);
            flpLayout.Controls.Add(flpBoard);
            flpLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            flpLayout.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flpLayout.Location = new System.Drawing.Point(0, 0);
            flpLayout.Margin = new System.Windows.Forms.Padding(0);
            flpLayout.Name = "flpLayout";
            flpLayout.Size = new System.Drawing.Size(844, 406);
            flpLayout.TabIndex = 20;
            flpLayout.WrapContents = false;
            // 
            // lblRoomsTitle
            // 
            lblRoomsTitle.AutoSize = true;
            lblRoomsTitle.BackColor = System.Drawing.Color.Transparent;
            lblRoomsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblRoomsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblRoomsTitle.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            lblRoomsTitle.Name = "lblRoomsTitle";
            lblRoomsTitle.TabIndex = 0;
            lblRoomsTitle.Text = "Odalar (fiziksel durum)";
            // 
            // flpRooms
            // 
            flpRooms.AutoSize = true;
            flpRooms.BackColor = System.Drawing.Color.Transparent;
            flpRooms.Controls.Add(totalCard);
            flpRooms.Controls.Add(availableCard);
            flpRooms.Controls.Add(occupiedCard);
            flpRooms.Controls.Add(cleaningCard);
            flpRooms.Controls.Add(maintenanceCard);
            flpRooms.Margin = new System.Windows.Forms.Padding(0);
            flpRooms.Name = "flpRooms";
            flpRooms.TabIndex = 6;
            // 
            // totalCard
            // 
            totalCard.Accent = Nocturnia.Controls.AccentRole.Accent;
            totalCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            totalCard.Name = "totalCard";
            totalCard.Size = new System.Drawing.Size(200, 112);
            totalCard.TabIndex = 1;
            totalCard.Title = "Toplam oda";
            // 
            // availableCard
            // 
            availableCard.Accent = Nocturnia.Controls.AccentRole.Success;
            availableCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            availableCard.Name = "availableCard";
            availableCard.Size = new System.Drawing.Size(200, 112);
            availableCard.TabIndex = 2;
            availableCard.Title = "Müsait";
            // 
            // occupiedCard
            // 
            occupiedCard.Accent = Nocturnia.Controls.AccentRole.Info;
            occupiedCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            occupiedCard.Name = "occupiedCard";
            occupiedCard.Size = new System.Drawing.Size(200, 112);
            occupiedCard.TabIndex = 3;
            occupiedCard.Title = "Dolu";
            // 
            // cleaningCard
            // 
            cleaningCard.Accent = Nocturnia.Controls.AccentRole.Warning;
            cleaningCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            cleaningCard.Name = "cleaningCard";
            cleaningCard.Size = new System.Drawing.Size(200, 112);
            cleaningCard.TabIndex = 4;
            cleaningCard.Title = "Temizlikte";
            // 
            // maintenanceCard
            // 
            maintenanceCard.Accent = Nocturnia.Controls.AccentRole.Danger;
            maintenanceCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            maintenanceCard.Name = "maintenanceCard";
            maintenanceCard.Size = new System.Drawing.Size(200, 112);
            maintenanceCard.TabIndex = 5;
            maintenanceCard.Title = "Bakımda";
            // 
            // lblOperationsTitle
            // 
            lblOperationsTitle.AutoSize = true;
            lblOperationsTitle.BackColor = System.Drawing.Color.Transparent;
            lblOperationsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblOperationsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblOperationsTitle.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            lblOperationsTitle.Name = "lblOperationsTitle";
            lblOperationsTitle.TabIndex = 7;
            lblOperationsTitle.Text = "Bugünkü operasyon";
            // 
            // flpOperations
            // 
            flpOperations.AutoSize = true;
            flpOperations.BackColor = System.Drawing.Color.Transparent;
            flpOperations.Controls.Add(arrivalsCard);
            flpOperations.Controls.Add(departuresCard);
            flpOperations.Controls.Add(activeCard);
            flpOperations.Controls.Add(pendingCard);
            flpOperations.Controls.Add(occupancyCard);
            flpOperations.Margin = new System.Windows.Forms.Padding(0);
            flpOperations.Name = "flpOperations";
            flpOperations.TabIndex = 13;
            // 
            // arrivalsCard
            // 
            arrivalsCard.Accent = Nocturnia.Controls.AccentRole.Success;
            arrivalsCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            arrivalsCard.Name = "arrivalsCard";
            arrivalsCard.Size = new System.Drawing.Size(200, 112);
            arrivalsCard.TabIndex = 8;
            arrivalsCard.Title = "Bugün giriş";
            // 
            // departuresCard
            // 
            departuresCard.Accent = Nocturnia.Controls.AccentRole.Info;
            departuresCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            departuresCard.Name = "departuresCard";
            departuresCard.Size = new System.Drawing.Size(200, 112);
            departuresCard.TabIndex = 9;
            departuresCard.Title = "Bugün çıkış";
            // 
            // activeCard
            // 
            activeCard.Accent = Nocturnia.Controls.AccentRole.Accent;
            activeCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            activeCard.Name = "activeCard";
            activeCard.Size = new System.Drawing.Size(200, 112);
            activeCard.TabIndex = 10;
            activeCard.Title = "Aktif rezervasyon";
            // 
            // pendingCard
            // 
            pendingCard.Accent = Nocturnia.Controls.AccentRole.Warning;
            pendingCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            pendingCard.Name = "pendingCard";
            pendingCard.Size = new System.Drawing.Size(200, 112);
            pendingCard.TabIndex = 11;
            pendingCard.Title = "Onay bekleyen";
            // 
            // occupancyCard
            // 
            occupancyCard.Accent = Nocturnia.Controls.AccentRole.Accent;
            occupancyCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            occupancyCard.Name = "occupancyCard";
            occupancyCard.Size = new System.Drawing.Size(200, 112);
            occupancyCard.TabIndex = 12;
            occupancyCard.Title = "Doluluk oranı";
            // 
            // lblCollectionsTitle
            // 
            lblCollectionsTitle.AutoSize = true;
            lblCollectionsTitle.BackColor = System.Drawing.Color.Transparent;
            lblCollectionsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblCollectionsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblCollectionsTitle.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            lblCollectionsTitle.Name = "lblCollectionsTitle";
            lblCollectionsTitle.TabIndex = 14;
            lblCollectionsTitle.Text = "Tahsilat";
            // 
            // flpCollections
            // 
            flpCollections.AutoSize = true;
            flpCollections.BackColor = System.Drawing.Color.Transparent;
            flpCollections.Controls.Add(todayCollectionCard);
            flpCollections.Controls.Add(monthCollectionCard);
            flpCollections.Margin = new System.Windows.Forms.Padding(0);
            flpCollections.Name = "flpCollections";
            flpCollections.TabIndex = 17;
            // 
            // todayCollectionCard
            // 
            todayCollectionCard.Accent = Nocturnia.Controls.AccentRole.Success;
            todayCollectionCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            todayCollectionCard.Name = "todayCollectionCard";
            todayCollectionCard.Size = new System.Drawing.Size(200, 112);
            todayCollectionCard.TabIndex = 15;
            todayCollectionCard.Title = "Bugünkü tahsilat";
            // 
            // monthCollectionCard
            // 
            monthCollectionCard.Accent = Nocturnia.Controls.AccentRole.Success;
            monthCollectionCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            monthCollectionCard.Name = "monthCollectionCard";
            monthCollectionCard.Size = new System.Drawing.Size(200, 112);
            monthCollectionCard.TabIndex = 16;
            monthCollectionCard.Title = "Bu ayki tahsilat";
            // 
            // lblBoardTitle
            // 
            lblBoardTitle.AutoSize = true;
            lblBoardTitle.BackColor = System.Drawing.Color.Transparent;
            lblBoardTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblBoardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblBoardTitle.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            lblBoardTitle.Name = "lblBoardTitle";
            lblBoardTitle.TabIndex = 18;
            lblBoardTitle.Text = "Oda durum tahtası";
            // 
            // flpBoard
            // 
            flpBoard.AutoSize = true;
            flpBoard.BackColor = System.Drawing.Color.Transparent;
            flpBoard.Margin = new System.Windows.Forms.Padding(0);
            flpBoard.MaximumSize = new System.Drawing.Size(1150, 0);
            flpBoard.Name = "flpBoard";
            flpBoard.TabIndex = 19;
            // 
            // StaffDashboardView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "StaffDashboardView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += StaffDashboardView_Load;
            pnlToolbar.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            flpLayout.ResumeLayout(false);
            flpLayout.PerformLayout();
            flpRooms.ResumeLayout(false);
            flpRooms.PerformLayout();
            flpOperations.ResumeLayout(false);
            flpOperations.PerformLayout();
            flpCollections.ResumeLayout(false);
            flpCollections.PerformLayout();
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
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.FlowLayoutPanel flpLayout;
        private System.Windows.Forms.Label lblRoomsTitle;
        private System.Windows.Forms.FlowLayoutPanel flpRooms;
        private Nocturnia.Controls.Shared.MetricCardControl totalCard;
        private Nocturnia.Controls.Shared.MetricCardControl availableCard;
        private Nocturnia.Controls.Shared.MetricCardControl occupiedCard;
        private Nocturnia.Controls.Shared.MetricCardControl cleaningCard;
        private Nocturnia.Controls.Shared.MetricCardControl maintenanceCard;
        private System.Windows.Forms.Label lblOperationsTitle;
        private System.Windows.Forms.FlowLayoutPanel flpOperations;
        private Nocturnia.Controls.Shared.MetricCardControl arrivalsCard;
        private Nocturnia.Controls.Shared.MetricCardControl departuresCard;
        private Nocturnia.Controls.Shared.MetricCardControl activeCard;
        private Nocturnia.Controls.Shared.MetricCardControl pendingCard;
        private Nocturnia.Controls.Shared.MetricCardControl occupancyCard;
        private System.Windows.Forms.Label lblCollectionsTitle;
        private System.Windows.Forms.FlowLayoutPanel flpCollections;
        private Nocturnia.Controls.Shared.MetricCardControl todayCollectionCard;
        private Nocturnia.Controls.Shared.MetricCardControl monthCollectionCard;
        private System.Windows.Forms.Label lblBoardTitle;
        private System.Windows.Forms.FlowLayoutPanel flpBoard;
    }
}
