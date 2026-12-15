namespace Nocturnia.Forms.Modals
{
    partial class ReservationDetailModal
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
            lblHeader = new System.Windows.Forms.Label();
            pnlContent = new System.Windows.Forms.Panel();
            pnlFooter = new System.Windows.Forms.Panel();
            btnCancel = new System.Windows.Forms.Button();
            pnlFooterSpacer = new System.Windows.Forms.Panel();
            btnClose = new System.Windows.Forms.Button();
            summaryControl = new Nocturnia.Controls.Shared.ReservationSummaryControl();
            flpActions = new System.Windows.Forms.FlowLayoutPanel();
            btnCancelReservation = new System.Windows.Forms.Button();
            btnReject = new System.Windows.Forms.Button();
            btnApprove = new System.Windows.Forms.Button();
            btnNoShow = new System.Windows.Forms.Button();
            btnCheckIn = new System.Windows.Forms.Button();
            btnFolio = new System.Windows.Forms.Button();
            pnlContent.SuspendLayout();
            pnlFooter.SuspendLayout();
            flpActions.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = false;
            lblHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            lblHeader.Location = new System.Drawing.Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            lblHeader.Size = new System.Drawing.Size(544, 52);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Rezervasyon";
            lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            pnlContent.Controls.Add(summaryControl);
            pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(0, 52);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new System.Windows.Forms.Padding(22, 16, 22, 8);
            pnlContent.Size = new System.Drawing.Size(544, 367);
            pnlContent.TabIndex = 1;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(pnlFooterSpacer);
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Controls.Add(flpActions);
            pnlFooter.Controls.SetChildIndex(flpActions, 0);
            pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlFooter.Location = new System.Drawing.Point(0, 419);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            pnlFooter.Size = new System.Drawing.Size(544, 62);
            pnlFooter.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.AutoSize = true;
            btnCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnCancel.Dock = System.Windows.Forms.DockStyle.Right;
            btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnCancel.Location = new System.Drawing.Point(338, 12);
            btnCancel.Margin = new System.Windows.Forms.Padding(0);
            btnCancel.MinimumSize = new System.Drawing.Size(0, 34);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnCancel.Size = new System.Drawing.Size(84, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Vazgeç";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Visible = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // pnlFooterSpacer
            // 
            pnlFooterSpacer.BackColor = System.Drawing.Color.Transparent;
            pnlFooterSpacer.Dock = System.Windows.Forms.DockStyle.Right;
            pnlFooterSpacer.Location = new System.Drawing.Point(422, 12);
            pnlFooterSpacer.Name = "pnlFooterSpacer";
            pnlFooterSpacer.Size = new System.Drawing.Size(8, 38);
            pnlFooterSpacer.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.AutoSize = true;
            btnClose.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnClose.Location = new System.Drawing.Point(430, 12);
            btnClose.Margin = new System.Windows.Forms.Padding(0);
            btnClose.MinimumSize = new System.Drawing.Size(0, 34);
            btnClose.Name = "btnClose";
            btnClose.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnClose.Size = new System.Drawing.Size(98, 38);
            btnClose.TabIndex = 0;
            btnClose.Text = "Kapat";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // summaryControl
            // 
            summaryControl.Dock = System.Windows.Forms.DockStyle.Top;
            summaryControl.Location = new System.Drawing.Point(22, 16);
            summaryControl.Name = "summaryControl";
            summaryControl.TabIndex = 0;
            // 
            // flpActions
            // 
            flpActions.BackColor = System.Drawing.Color.Transparent;
            flpActions.Controls.Add(btnCancelReservation);
            flpActions.Controls.Add(btnReject);
            flpActions.Controls.Add(btnApprove);
            flpActions.Controls.Add(btnNoShow);
            flpActions.Controls.Add(btnCheckIn);
            flpActions.Controls.Add(btnFolio);
            flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            flpActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            flpActions.Margin = new System.Windows.Forms.Padding(0);
            flpActions.Name = "flpActions";
            flpActions.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            flpActions.TabIndex = 6;
            flpActions.WrapContents = false;
            // 
            // btnCancelReservation
            // 
            btnCancelReservation.AutoSize = true;
            btnCancelReservation.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnCancelReservation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            btnCancelReservation.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancelReservation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(108)))), ((int)(((byte)(108)))));
            btnCancelReservation.FlatAppearance.BorderSize = 1;
            btnCancelReservation.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(48)))), ((int)(((byte)(57)))));
            btnCancelReservation.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(48)))), ((int)(((byte)(57)))));
            btnCancelReservation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancelReservation.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnCancelReservation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(108)))), ((int)(((byte)(108)))));
            btnCancelReservation.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnCancelReservation.MinimumSize = new System.Drawing.Size(0, 34);
            btnCancelReservation.Name = "btnCancelReservation";
            btnCancelReservation.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnCancelReservation.TabIndex = 0;
            btnCancelReservation.Text = "İptal Et";
            btnCancelReservation.UseVisualStyleBackColor = false;
            btnCancelReservation.Visible = false;
            btnCancelReservation.Click += btnCancelReservation_Click;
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
            btnReject.TabIndex = 1;
            btnReject.Text = "Reddet";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Visible = false;
            btnReject.Click += btnReject_Click;
            // 
            // btnApprove
            // 
            btnApprove.AutoSize = true;
            btnApprove.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnApprove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnApprove.Cursor = System.Windows.Forms.Cursors.Hand;
            btnApprove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(164)))), ((int)(((byte)(109)))));
            btnApprove.FlatAppearance.BorderSize = 1;
            btnApprove.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnApprove.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(131)))));
            btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnApprove.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnApprove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            btnApprove.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnApprove.MinimumSize = new System.Drawing.Size(0, 34);
            btnApprove.Name = "btnApprove";
            btnApprove.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnApprove.TabIndex = 2;
            btnApprove.Text = "Onayla";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Visible = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnNoShow
            // 
            btnNoShow.AutoSize = true;
            btnNoShow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            btnNoShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(48)))), ((int)(((byte)(59)))));
            btnNoShow.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNoShow.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(59)))), ((int)(((byte)(71)))));
            btnNoShow.FlatAppearance.BorderSize = 1;
            btnNoShow.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnNoShow.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            btnNoShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNoShow.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 162);
            btnNoShow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            btnNoShow.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            btnNoShow.MinimumSize = new System.Drawing.Size(0, 34);
            btnNoShow.Name = "btnNoShow";
            btnNoShow.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
            btnNoShow.TabIndex = 3;
            btnNoShow.Text = "Gelmedi";
            btnNoShow.UseVisualStyleBackColor = false;
            btnNoShow.Visible = false;
            btnNoShow.Click += btnNoShow_Click;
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
            btnCheckIn.TabIndex = 4;
            btnCheckIn.Text = "Check-in";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Visible = false;
            btnCheckIn.Click += btnCheckIn_Click;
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
            btnFolio.TabIndex = 5;
            btnFolio.Text = "Folio";
            btnFolio.UseVisualStyleBackColor = false;
            btnFolio.Visible = false;
            btnFolio.Click += btnFolio_Click;
            // 
            // ReservationDetailModal
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            CancelButton = btnClose;
            ClientSize = new System.Drawing.Size(584, 501);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(lblHeader);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(240)))), ((int)(((byte)(234)))));
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(480, 320);
            Name = "ReservationDetailModal";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Rezervasyon";
            Shown += ReservationDetailModal_Shown;
            pnlContent.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlFooterSpacer;
        private System.Windows.Forms.Button btnClose;
        private Nocturnia.Controls.Shared.ReservationSummaryControl summaryControl;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnCancelReservation;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnNoShow;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Button btnFolio;
    }
}
