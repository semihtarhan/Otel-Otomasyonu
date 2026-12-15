namespace Nocturnia.Views.Guest
{
    partial class GuestDashboardView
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
            flpActions = new System.Windows.Forms.FlowLayoutPanel();
            btnRooms = new System.Windows.Forms.Button();
            btnReservations = new System.Windows.Forms.Button();
            btnServices = new System.Windows.Forms.Button();
            btnFolio = new System.Windows.Forms.Button();
            pnlUpcoming = new System.Windows.Forms.Panel();
            lblEmpty = new System.Windows.Forms.Label();
            lblNextTotal = new System.Windows.Forms.Label();
            lblNextStatus = new System.Windows.Forms.Label();
            lblNextDates = new System.Windows.Forms.Label();
            lblNextTitle = new System.Windows.Forms.Label();
            pnlNextImage = new System.Windows.Forms.Panel();
            lblUpcomingTitle = new System.Windows.Forms.Label();
            flpCards = new System.Windows.Forms.FlowLayoutPanel();
            activeCard = new Nocturnia.Controls.Shared.MetricCardControl();
            pendingCard = new Nocturnia.Controls.Shared.MetricCardControl();
            balanceCard = new Nocturnia.Controls.Shared.MetricCardControl();
            pnlToolbar.SuspendLayout();
            pnlBody.SuspendLayout();
            flpActions.SuspendLayout();
            pnlUpcoming.SuspendLayout();
            flpCards.SuspendLayout();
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
            lblTitle.Text = "Hoş geldiniz";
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
            lblDescription.Text = "Konaklamanızı buradan planlayın ve takip edin.";
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = System.Drawing.Color.Transparent;
            pnlToolbar.Controls.Add(flpActions);
            pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            pnlToolbar.Location = new System.Drawing.Point(28, 96);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new System.Drawing.Size(844, 52);
            pnlToolbar.TabIndex = 2;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = System.Drawing.Color.Transparent;
            pnlBody.Controls.Add(pnlUpcoming);
            pnlBody.Controls.Add(lblUpcomingTitle);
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
            // flpActions
            // 
            flpActions.BackColor = System.Drawing.Color.Transparent;
            flpActions.Controls.Add(btnRooms);
            flpActions.Controls.Add(btnReservations);
            flpActions.Controls.Add(btnServices);
            flpActions.Controls.Add(btnFolio);
            flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            flpActions.Location = new System.Drawing.Point(0, 0);
            flpActions.Margin = new System.Windows.Forms.Padding(0);
            flpActions.Name = "flpActions";
            flpActions.Size = new System.Drawing.Size(844, 52);
            flpActions.TabIndex = 4;
            // 
            // btnRooms
            // 
            btnRooms.AutoSize = true;
            btnRooms.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRooms.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnRooms.FlatAppearance.BorderSize = 1;
            btnRooms.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnRooms.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRooms.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnRooms.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnRooms.MinimumSize = new System.Drawing.Size(0, 34);
            btnRooms.Name = "btnRooms";
            btnRooms.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnRooms.TabIndex = 0;
            btnRooms.Text = "Oda Ara";
            btnRooms.UseVisualStyleBackColor = false;
            btnRooms.Click += btnRooms_Click;
            // 
            // btnReservations
            // 
            btnReservations.AutoSize = true;
            btnReservations.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnReservations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnReservations.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReservations.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnReservations.FlatAppearance.BorderSize = 1;
            btnReservations.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnReservations.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnReservations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReservations.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnReservations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnReservations.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnReservations.MinimumSize = new System.Drawing.Size(0, 34);
            btnReservations.Name = "btnReservations";
            btnReservations.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnReservations.TabIndex = 1;
            btnReservations.Text = "Rezervasyonlarım";
            btnReservations.UseVisualStyleBackColor = false;
            btnReservations.Click += btnReservations_Click;
            // 
            // btnServices
            // 
            btnServices.AutoSize = true;
            btnServices.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnServices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnServices.Cursor = System.Windows.Forms.Cursors.Hand;
            btnServices.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnServices.FlatAppearance.BorderSize = 1;
            btnServices.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnServices.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnServices.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnServices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnServices.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnServices.MinimumSize = new System.Drawing.Size(0, 34);
            btnServices.Name = "btnServices";
            btnServices.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnServices.TabIndex = 2;
            btnServices.Text = "Otel Hizmetleri";
            btnServices.UseVisualStyleBackColor = false;
            btnServices.Click += btnServices_Click;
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
            btnFolio.TabIndex = 3;
            btnFolio.Text = "Hesabım";
            btnFolio.UseVisualStyleBackColor = false;
            btnFolio.Click += btnFolio_Click;
            // 
            // pnlUpcoming
            // 
            pnlUpcoming.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            pnlUpcoming.Controls.Add(lblEmpty);
            pnlUpcoming.Controls.Add(lblNextTotal);
            pnlUpcoming.Controls.Add(lblNextStatus);
            pnlUpcoming.Controls.Add(lblNextDates);
            pnlUpcoming.Controls.Add(lblNextTitle);
            pnlUpcoming.Controls.Add(pnlNextImage);
            pnlUpcoming.Dock = System.Windows.Forms.DockStyle.Top;
            pnlUpcoming.Name = "pnlUpcoming";
            pnlUpcoming.Size = new System.Drawing.Size(844, 170);
            pnlUpcoming.TabIndex = 16;
            // 
            // lblEmpty
            // 
            lblEmpty.AutoSize = true;
            lblEmpty.BackColor = System.Drawing.Color.Transparent;
            lblEmpty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblEmpty.Location = new System.Drawing.Point(22, 22);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.TabIndex = 15;
            lblEmpty.Text = "Planlanmış bir konaklamanız yok.\nOda Ara ekranından tarih seçerek müsait odaları görebilirsiniz.";
            lblEmpty.Visible = false;
            // 
            // lblNextTotal
            // 
            lblNextTotal.AutoSize = true;
            lblNextTotal.BackColor = System.Drawing.Color.Transparent;
            lblNextTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 162);
            lblNextTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            lblNextTotal.Location = new System.Drawing.Point(200, 122);
            lblNextTotal.Name = "lblNextTotal";
            lblNextTotal.TabIndex = 14;
            lblNextTotal.Text = "Konaklama tutarı: 12.000,00 ₺";
            // 
            // lblNextStatus
            // 
            lblNextStatus.AutoSize = true;
            lblNextStatus.BackColor = System.Drawing.Color.Transparent;
            lblNextStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblNextStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(185)))), ((int)(((byte)(138)))));
            lblNextStatus.Location = new System.Drawing.Point(200, 84);
            lblNextStatus.Name = "lblNextStatus";
            lblNextStatus.TabIndex = 13;
            lblNextStatus.Text = "● Onaylandı";
            // 
            // lblNextDates
            // 
            lblNextDates.AutoSize = true;
            lblNextDates.BackColor = System.Drawing.Color.Transparent;
            lblNextDates.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblNextDates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblNextDates.Location = new System.Drawing.Point(200, 52);
            lblNextDates.Name = "lblNextDates";
            lblNextDates.TabIndex = 12;
            lblNextDates.Text = "15.12.2026  →  18.12.2026   ·   3 gece · 2 kişi";
            // 
            // lblNextTitle
            // 
            lblNextTitle.AutoSize = true;
            lblNextTitle.BackColor = System.Drawing.Color.Transparent;
            lblNextTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblNextTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblNextTitle.Location = new System.Drawing.Point(200, 20);
            lblNextTitle.Name = "lblNextTitle";
            lblNextTitle.TabIndex = 11;
            lblNextTitle.Text = "Deluxe · Oda 201";
            // 
            // pnlNextImage
            // 
            pnlNextImage.Dock = System.Windows.Forms.DockStyle.Left;
            pnlNextImage.Name = "pnlNextImage";
            pnlNextImage.Size = new System.Drawing.Size(180, 170);
            pnlNextImage.TabIndex = 10;
            pnlNextImage.Paint += pnlNextImage_Paint;
            pnlNextImage.Resize += pnlNextImage_Resize;
            // 
            // lblUpcomingTitle
            // 
            lblUpcomingTitle.AutoSize = true;
            lblUpcomingTitle.BackColor = System.Drawing.Color.Transparent;
            lblUpcomingTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblUpcomingTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblUpcomingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblUpcomingTitle.Name = "lblUpcomingTitle";
            lblUpcomingTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            lblUpcomingTitle.TabIndex = 9;
            lblUpcomingTitle.Text = "Sıradaki konaklamanız";
            // 
            // flpCards
            // 
            flpCards.AutoSize = true;
            flpCards.BackColor = System.Drawing.Color.Transparent;
            flpCards.Controls.Add(activeCard);
            flpCards.Controls.Add(pendingCard);
            flpCards.Controls.Add(balanceCard);
            flpCards.Dock = System.Windows.Forms.DockStyle.Top;
            flpCards.Margin = new System.Windows.Forms.Padding(0);
            flpCards.Name = "flpCards";
            flpCards.TabIndex = 8;
            // 
            // activeCard
            // 
            activeCard.Accent = Nocturnia.Controls.AccentRole.Success;
            activeCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            activeCard.Margin = new System.Windows.Forms.Padding(0, 0, 18, 18);
            activeCard.Name = "activeCard";
            activeCard.Size = new System.Drawing.Size(210, 112);
            activeCard.TabIndex = 5;
            activeCard.Title = "Aktif rezervasyon";
            // 
            // pendingCard
            // 
            pendingCard.Accent = Nocturnia.Controls.AccentRole.Warning;
            pendingCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            pendingCard.Margin = new System.Windows.Forms.Padding(0, 0, 18, 18);
            pendingCard.Name = "pendingCard";
            pendingCard.Size = new System.Drawing.Size(210, 112);
            pendingCard.TabIndex = 6;
            pendingCard.Title = "Onay bekleyen";
            // 
            // balanceCard
            // 
            balanceCard.Accent = Nocturnia.Controls.AccentRole.Accent;
            balanceCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            balanceCard.Margin = new System.Windows.Forms.Padding(0, 0, 18, 18);
            balanceCard.Name = "balanceCard";
            balanceCard.Size = new System.Drawing.Size(210, 112);
            balanceCard.TabIndex = 7;
            balanceCard.Title = "Açık bakiye";
            // 
            // GuestDashboardView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            Controls.Add(pnlBody);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "GuestDashboardView";
            Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            Size = new System.Drawing.Size(900, 600);
            Load += GuestDashboardView_Load;
            pnlToolbar.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            pnlUpcoming.ResumeLayout(false);
            pnlUpcoming.PerformLayout();
            flpCards.ResumeLayout(false);
            flpCards.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnRooms;
        private System.Windows.Forms.Button btnReservations;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnFolio;
        private System.Windows.Forms.Panel pnlUpcoming;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Label lblNextTotal;
        private System.Windows.Forms.Label lblNextStatus;
        private System.Windows.Forms.Label lblNextDates;
        private System.Windows.Forms.Label lblNextTitle;
        private System.Windows.Forms.Panel pnlNextImage;
        private System.Windows.Forms.Label lblUpcomingTitle;
        private System.Windows.Forms.FlowLayoutPanel flpCards;
        private Nocturnia.Controls.Shared.MetricCardControl activeCard;
        private Nocturnia.Controls.Shared.MetricCardControl pendingCard;
        private Nocturnia.Controls.Shared.MetricCardControl balanceCard;
    }
}
