namespace Nocturnia.Forms.Shells
{
    partial class GuestShellForm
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
            pnlSidebar = new System.Windows.Forms.Panel();
            pnlMenu = new System.Windows.Forms.Panel();
            btnMenuProfile = new System.Windows.Forms.Button();
            btnMenuFolio = new System.Windows.Forms.Button();
            btnMenuServices = new System.Windows.Forms.Button();
            btnMenuReservations = new System.Windows.Forms.Button();
            btnMenuRooms = new System.Windows.Forms.Button();
            btnMenuDashboard = new System.Windows.Forms.Button();
            pnlLogout = new System.Windows.Forms.Panel();
            btnLogout = new System.Windows.Forms.Button();
            lblBrandSub = new System.Windows.Forms.Label();
            lblBrand = new System.Windows.Forms.Label();
            picLogo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlContent = new System.Windows.Forms.Panel();
            shellHeader = new Nocturnia.Controls.Shared.ShellHeaderControl();
            pnlSidebar.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlLogout.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            pnlSidebar.Controls.Add(pnlMenu);
            pnlSidebar.Controls.Add(pnlLogout);
            pnlSidebar.Controls.Add(lblBrandSub);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Controls.Add(picLogo);
            pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            pnlSidebar.Location = new System.Drawing.Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new System.Drawing.Size(232, 781);
            pnlSidebar.TabIndex = 0;
            // 
            // pnlMenu
            // 
            pnlMenu.AutoScroll = true;
            pnlMenu.BackColor = System.Drawing.Color.Transparent;
            pnlMenu.Controls.Add(btnMenuProfile);
            pnlMenu.Controls.Add(btnMenuFolio);
            pnlMenu.Controls.Add(btnMenuServices);
            pnlMenu.Controls.Add(btnMenuReservations);
            pnlMenu.Controls.Add(btnMenuRooms);
            pnlMenu.Controls.Add(btnMenuDashboard);
            pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMenu.Location = new System.Drawing.Point(0, 92);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Padding = new System.Windows.Forms.Padding(12, 12, 12, 0);
            pnlMenu.Size = new System.Drawing.Size(232, 625);
            pnlMenu.TabIndex = 2;
            // 
            // btnMenuProfile
            // 
            btnMenuProfile.BackColor = System.Drawing.Color.Transparent;
            btnMenuProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMenuProfile.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuProfile.FlatAppearance.BorderSize = 0;
            btnMenuProfile.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnMenuProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            btnMenuProfile.Location = new System.Drawing.Point(12, 222);
            btnMenuProfile.Name = "btnMenuProfile";
            btnMenuProfile.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btnMenuProfile.Size = new System.Drawing.Size(208, 42);
            btnMenuProfile.TabIndex = 5;
            btnMenuProfile.Text = "Profilim";
            btnMenuProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuProfile.UseVisualStyleBackColor = false;
            btnMenuProfile.Click += btnMenuProfile_Click;
            // 
            // btnMenuFolio
            // 
            btnMenuFolio.BackColor = System.Drawing.Color.Transparent;
            btnMenuFolio.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMenuFolio.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuFolio.FlatAppearance.BorderSize = 0;
            btnMenuFolio.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuFolio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuFolio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuFolio.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnMenuFolio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            btnMenuFolio.Location = new System.Drawing.Point(12, 180);
            btnMenuFolio.Name = "btnMenuFolio";
            btnMenuFolio.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btnMenuFolio.Size = new System.Drawing.Size(208, 42);
            btnMenuFolio.TabIndex = 4;
            btnMenuFolio.Text = "Hesabım (Folio)";
            btnMenuFolio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuFolio.UseVisualStyleBackColor = false;
            btnMenuFolio.Click += btnMenuFolio_Click;
            // 
            // btnMenuServices
            // 
            btnMenuServices.BackColor = System.Drawing.Color.Transparent;
            btnMenuServices.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMenuServices.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuServices.FlatAppearance.BorderSize = 0;
            btnMenuServices.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuServices.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuServices.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnMenuServices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            btnMenuServices.Location = new System.Drawing.Point(12, 138);
            btnMenuServices.Name = "btnMenuServices";
            btnMenuServices.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btnMenuServices.Size = new System.Drawing.Size(208, 42);
            btnMenuServices.TabIndex = 3;
            btnMenuServices.Text = "Otel Hizmetleri";
            btnMenuServices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuServices.UseVisualStyleBackColor = false;
            btnMenuServices.Click += btnMenuServices_Click;
            // 
            // btnMenuReservations
            // 
            btnMenuReservations.BackColor = System.Drawing.Color.Transparent;
            btnMenuReservations.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMenuReservations.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuReservations.FlatAppearance.BorderSize = 0;
            btnMenuReservations.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuReservations.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuReservations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuReservations.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnMenuReservations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            btnMenuReservations.Location = new System.Drawing.Point(12, 96);
            btnMenuReservations.Name = "btnMenuReservations";
            btnMenuReservations.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btnMenuReservations.Size = new System.Drawing.Size(208, 42);
            btnMenuReservations.TabIndex = 2;
            btnMenuReservations.Text = "Rezervasyonlarım";
            btnMenuReservations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuReservations.UseVisualStyleBackColor = false;
            btnMenuReservations.Click += btnMenuReservations_Click;
            // 
            // btnMenuRooms
            // 
            btnMenuRooms.BackColor = System.Drawing.Color.Transparent;
            btnMenuRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMenuRooms.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuRooms.FlatAppearance.BorderSize = 0;
            btnMenuRooms.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuRooms.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuRooms.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnMenuRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            btnMenuRooms.Location = new System.Drawing.Point(12, 54);
            btnMenuRooms.Name = "btnMenuRooms";
            btnMenuRooms.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btnMenuRooms.Size = new System.Drawing.Size(208, 42);
            btnMenuRooms.TabIndex = 1;
            btnMenuRooms.Text = "Oda Ara";
            btnMenuRooms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuRooms.UseVisualStyleBackColor = false;
            btnMenuRooms.Click += btnMenuRooms_Click;
            // 
            // btnMenuDashboard
            // 
            btnMenuDashboard.BackColor = System.Drawing.Color.Transparent;
            btnMenuDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMenuDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuDashboard.FlatAppearance.BorderSize = 0;
            btnMenuDashboard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnMenuDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnMenuDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            btnMenuDashboard.Location = new System.Drawing.Point(12, 12);
            btnMenuDashboard.Name = "btnMenuDashboard";
            btnMenuDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btnMenuDashboard.Size = new System.Drawing.Size(208, 42);
            btnMenuDashboard.TabIndex = 0;
            btnMenuDashboard.Text = "Ana Sayfa";
            btnMenuDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuDashboard.UseVisualStyleBackColor = false;
            btnMenuDashboard.Click += btnMenuDashboard_Click;
            // 
            // pnlLogout
            // 
            pnlLogout.BackColor = System.Drawing.Color.Transparent;
            pnlLogout.Controls.Add(btnLogout);
            pnlLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlLogout.Location = new System.Drawing.Point(0, 717);
            pnlLogout.Name = "pnlLogout";
            pnlLogout.Padding = new System.Windows.Forms.Padding(12, 8, 12, 12);
            pnlLogout.Size = new System.Drawing.Size(232, 64);
            pnlLogout.TabIndex = 3;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = System.Drawing.Color.Transparent;
            btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            btnLogout.Location = new System.Drawing.Point(12, 10);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btnLogout.Size = new System.Drawing.Size(208, 42);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Çıkış Yap";
            btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblBrandSub
            // 
            lblBrandSub.BackColor = System.Drawing.Color.Transparent;
            lblBrandSub.Dock = System.Windows.Forms.DockStyle.Top;
            lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(165)))), ((int)(((byte)(174)))));
            lblBrandSub.Location = new System.Drawing.Point(0, 58);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Padding = new System.Windows.Forms.Padding(24, 2, 0, 0);
            lblBrandSub.Size = new System.Drawing.Size(232, 34);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "MİSAFİR PORTALI";
            // 
            // picLogo
            // 
            picLogo.BackColor = System.Drawing.Color.Transparent;
            picLogo.Dock = System.Windows.Forms.DockStyle.Top;
            picLogo.Location = new System.Drawing.Point(0, 0);
            picLogo.Name = "picLogo";
            picLogo.Padding = new System.Windows.Forms.Padding(18, 10, 18, 0);
            picLogo.Size = new System.Drawing.Size(232, 58);
            picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            picLogo.Visible = false;
            // 
            // lblBrand
            // 
            lblBrand.BackColor = System.Drawing.Color.Transparent;
            lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
            lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            lblBrand.Location = new System.Drawing.Point(0, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            lblBrand.Size = new System.Drawing.Size(232, 58);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "NOCTURNIA";
            lblBrand.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(0, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new System.Drawing.Size(1344, 717);
            pnlContent.TabIndex = 2;
            // 
            // shellHeader
            // 
            shellHeader.Dock = System.Windows.Forms.DockStyle.Top;
            shellHeader.Location = new System.Drawing.Point(0, 0);
            shellHeader.Name = "shellHeader";
            shellHeader.Size = new System.Drawing.Size(1344, 64);
            shellHeader.TabIndex = 1;
            // 
            // GuestShellForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            ClientSize = new System.Drawing.Size(1344, 781);
            Controls.Add(pnlContent);
            Controls.Add(shellHeader);
            Controls.Add(pnlSidebar);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            MinimumSize = new System.Drawing.Size(1180, 720);
            Name = "GuestShellForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Nocturnia · Misafir Portalı";
            Load += GuestShellForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlMenu.ResumeLayout(false);
            pnlLogout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnMenuProfile;
        private System.Windows.Forms.Button btnMenuFolio;
        private System.Windows.Forms.Button btnMenuServices;
        private System.Windows.Forms.Button btnMenuReservations;
        private System.Windows.Forms.Button btnMenuRooms;
        private System.Windows.Forms.Button btnMenuDashboard;
        private System.Windows.Forms.Panel pnlLogout;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Panel pnlContent;
        private Nocturnia.Controls.Shared.ShellHeaderControl shellHeader;
    }
}
