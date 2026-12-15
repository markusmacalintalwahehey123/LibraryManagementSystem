namespace LibraryManagementSystem.User
{
    partial class BorrowedBookCard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            pnlStatusIndicator = new Panel();
            lblBookTitle = new Label();
            lblAuthor = new Label();
            lblBorrowDateTitle = new Label();
            lblBorrowDateValue = new Label();
            lblDueDateTitle = new Label();
            lblDueDateValue = new Label();
            lblBookStatus = new Label();
            SuspendLayout();
            // 
            // pnlStatusIndicator
            // 
            pnlStatusIndicator.BackColor = Color.FromArgb(148, 98, 0);
            pnlStatusIndicator.Dock = DockStyle.Left;
            pnlStatusIndicator.Location = new Point(0, 0);
            pnlStatusIndicator.Name = "pnlStatusIndicator";
            pnlStatusIndicator.Size = new Size(5, 88);
            pnlStatusIndicator.TabIndex = 0;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.BackColor = Color.Transparent;
            lblBookTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookTitle.ForeColor = Color.FromArgb(21, 62, 103);
            lblBookTitle.Location = new Point(20, 18);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(86, 20);
            lblBookTitle.TabIndex = 1;
            lblBookTitle.Text = "Clean Code";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.BackColor = Color.Transparent;
            lblAuthor.ForeColor = Color.FromArgb(100, 116, 139);
            lblAuthor.Location = new Point(20, 48);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(94, 15);
            lblAuthor.TabIndex = 2;
            lblAuthor.Text = "Robert C. Martin";
            // 
            // lblBorrowDateTitle
            // 
            lblBorrowDateTitle.AutoSize = true;
            lblBorrowDateTitle.BackColor = Color.Transparent;
            lblBorrowDateTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblBorrowDateTitle.Location = new Point(320, 18);
            lblBorrowDateTitle.Name = "lblBorrowDateTitle";
            lblBorrowDateTitle.Size = new Size(85, 15);
            lblBorrowDateTitle.TabIndex = 3;
            lblBorrowDateTitle.Text = "Borrowed Date";
            // 
            // lblBorrowDateValue
            // 
            lblBorrowDateValue.AutoSize = true;
            lblBorrowDateValue.BackColor = Color.Transparent;
            lblBorrowDateValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBorrowDateValue.ForeColor = Color.FromArgb(21, 62, 103);
            lblBorrowDateValue.Location = new Point(320, 48);
            lblBorrowDateValue.Name = "lblBorrowDateValue";
            lblBorrowDateValue.Size = new Size(87, 17);
            lblBorrowDateValue.TabIndex = 4;
            lblBorrowDateValue.Text = "Nov 20, 2026";
            // 
            // lblDueDateTitle
            // 
            lblDueDateTitle.AutoSize = true;
            lblDueDateTitle.BackColor = Color.Transparent;
            lblDueDateTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblDueDateTitle.Location = new Point(500, 18);
            lblDueDateTitle.Name = "lblDueDateTitle";
            lblDueDateTitle.Size = new Size(55, 15);
            lblDueDateTitle.TabIndex = 5;
            lblDueDateTitle.Text = "Due Date";
            // 
            // lblDueDateValue
            // 
            lblDueDateValue.AutoSize = true;
            lblDueDateValue.BackColor = Color.Transparent;
            lblDueDateValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDueDateValue.ForeColor = Color.FromArgb(21, 62, 103);
            lblDueDateValue.Location = new Point(500, 48);
            lblDueDateValue.Name = "lblDueDateValue";
            lblDueDateValue.Size = new Size(87, 17);
            lblDueDateValue.TabIndex = 6;
            lblDueDateValue.Text = "Nov 27, 2026";
            // 
            // lblBookStatus
            // 
            lblBookStatus.BackColor = Color.FromArgb(255, 244, 214);
            lblBookStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookStatus.ForeColor = Color.FromArgb(148, 98, 0);
            lblBookStatus.Location = new Point(695, 28);
            lblBookStatus.Name = "lblBookStatus";
            lblBookStatus.Size = new Size(125, 32);
            lblBookStatus.TabIndex = 7;
            lblBookStatus.Text = "Due Soon";
            lblBookStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BorrowedBookCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblBookStatus);
            Controls.Add(lblDueDateValue);
            Controls.Add(lblDueDateTitle);
            Controls.Add(lblBorrowDateValue);
            Controls.Add(lblBorrowDateTitle);
            Controls.Add(lblAuthor);
            Controls.Add(lblBookTitle);
            Controls.Add(pnlStatusIndicator);
            Margin = new Padding(0, 0, 0, 10);
            Name = "BorrowedBookCard";
            Size = new Size(840, 88);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlStatusIndicator;
        private Label lblBookTitle;
        private Label lblAuthor;
        private Label lblBorrowDateTitle;
        private Label lblBorrowDateValue;
        private Label lblDueDateTitle;
        private Label lblDueDateValue;
        private Label lblBookStatus;
    }
}
