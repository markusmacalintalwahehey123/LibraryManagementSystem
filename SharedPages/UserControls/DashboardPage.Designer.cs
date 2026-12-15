namespace SuperAdmin_Form.SuperAdmin.UserControls
{
    partial class DashboardPage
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardPage));
            pnlDashMain = new Panel();
            pnlRecentAct = new Panel();
            dgvRecentActivity = new DataGridView();
            colDateTime = new DataGridViewTextBoxColumn();
            colUser = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colDetails = new DataGridViewTextBoxColumn();
            lblRecentAct = new Label();
            pnlOverdueReturns = new Panel();
            lblOverdueSubtitle = new Label();
            lblOverdueValue = new Label();
            lblOverdueTitle = new Label();
            pnlPendingReq = new Panel();
            lblPendingSubtitle = new Label();
            lblPendingValue = new Label();
            lblPendingTitle = new Label();
            pnlAvailBooks = new Panel();
            lblAvailBooksSubtitle = new Label();
            lblAvailBooksValue = new Label();
            lblAvailBooksTitle = new Label();
            pnlTotalBooks = new Panel();
            lblTotalBooksSubtitle = new Label();
            lblTotalBooksValue = new Label();
            lblTotalBooksTitle = new Label();
            pnlHeaderLine = new Panel();
            pnlHeaderDashB = new Panel();
            lblSubtitle = new Label();
            lblWelcomeSA = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pnlDashMain.SuspendLayout();
            pnlRecentAct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).BeginInit();
            pnlOverdueReturns.SuspendLayout();
            pnlPendingReq.SuspendLayout();
            pnlAvailBooks.SuspendLayout();
            pnlTotalBooks.SuspendLayout();
            pnlHeaderDashB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // pnlDashMain
            // 
            pnlDashMain.BackColor = Color.FromArgb(245, 248, 252);
            pnlDashMain.BorderStyle = BorderStyle.FixedSingle;
            pnlDashMain.Controls.Add(pnlRecentAct);
            pnlDashMain.Controls.Add(pnlOverdueReturns);
            pnlDashMain.Controls.Add(pnlPendingReq);
            pnlDashMain.Controls.Add(pnlAvailBooks);
            pnlDashMain.Controls.Add(pnlTotalBooks);
            pnlDashMain.Controls.Add(pnlHeaderLine);
            pnlDashMain.Controls.Add(pnlHeaderDashB);
            pnlDashMain.Location = new Point(0, 0);
            pnlDashMain.Margin = new Padding(0);
            pnlDashMain.Name = "pnlDashMain";
            pnlDashMain.Size = new Size(958, 705);
            pnlDashMain.TabIndex = 2;
            // 
            // pnlRecentAct
            // 
            pnlRecentAct.BackColor = Color.White;
            pnlRecentAct.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentAct.Controls.Add(dgvRecentActivity);
            pnlRecentAct.Controls.Add(lblRecentAct);
            pnlRecentAct.Location = new Point(10, 261);
            pnlRecentAct.Name = "pnlRecentAct";
            pnlRecentAct.Size = new Size(935, 415);
            pnlRecentAct.TabIndex = 6;
            // 
            // dgvRecentActivity
            // 
            dgvRecentActivity.AllowUserToAddRows = false;
            dgvRecentActivity.AllowUserToDeleteRows = false;
            dgvRecentActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentActivity.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(234, 242, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(23, 63, 104);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 239, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRecentActivity.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecentActivity.ColumnHeadersHeight = 38;
            dgvRecentActivity.Columns.AddRange(new DataGridViewColumn[] { colDateTime, colUser, colAction, colDetails });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 75, 99);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRecentActivity.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRecentActivity.EnableHeadersVisualStyles = false;
            dgvRecentActivity.Location = new Point(15, 42);
            dgvRecentActivity.MultiSelect = false;
            dgvRecentActivity.Name = "dgvRecentActivity";
            dgvRecentActivity.ReadOnly = true;
            dgvRecentActivity.RowHeadersVisible = false;
            dgvRecentActivity.RowTemplate.Height = 35;
            dgvRecentActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentActivity.Size = new Size(904, 358);
            dgvRecentActivity.TabIndex = 1;
            // 
            // colDateTime
            // 
            colDateTime.HeaderText = "Date & Time";
            colDateTime.Name = "colDateTime";
            colDateTime.ReadOnly = true;
            // 
            // colUser
            // 
            colUser.HeaderText = "User";
            colUser.Name = "colUser";
            colUser.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.HeaderText = "Action";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            // 
            // colDetails
            // 
            colDetails.HeaderText = "Details";
            colDetails.Name = "colDetails";
            colDetails.ReadOnly = true;
            // 
            // lblRecentAct
            // 
            lblRecentAct.AutoSize = true;
            lblRecentAct.BackColor = Color.Transparent;
            lblRecentAct.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentAct.ForeColor = Color.FromArgb(23, 63, 104);
            lblRecentAct.Image = (Image)resources.GetObject("lblRecentAct.Image");
            lblRecentAct.ImageAlign = ContentAlignment.MiddleLeft;
            lblRecentAct.Location = new Point(20, 10);
            lblRecentAct.Name = "lblRecentAct";
            lblRecentAct.Size = new Size(168, 25);
            lblRecentAct.TabIndex = 0;
            lblRecentAct.Text = "     Recent Activity";
            // 
            // pnlOverdueReturns
            // 
            pnlOverdueReturns.BackColor = Color.FromArgb(252, 235, 236);
            pnlOverdueReturns.BorderStyle = BorderStyle.FixedSingle;
            pnlOverdueReturns.Controls.Add(pictureBox4);
            pnlOverdueReturns.Controls.Add(lblOverdueSubtitle);
            pnlOverdueReturns.Controls.Add(lblOverdueValue);
            pnlOverdueReturns.Controls.Add(lblOverdueTitle);
            pnlOverdueReturns.Location = new Point(725, 120);
            pnlOverdueReturns.Name = "pnlOverdueReturns";
            pnlOverdueReturns.Size = new Size(220, 120);
            pnlOverdueReturns.TabIndex = 5;
            // 
            // lblOverdueSubtitle
            // 
            lblOverdueSubtitle.AutoSize = true;
            lblOverdueSubtitle.Font = new Font("Segoe UI", 7F);
            lblOverdueSubtitle.ForeColor = Color.FromArgb(88, 113, 139);
            lblOverdueSubtitle.Location = new Point(80, 80);
            lblOverdueSubtitle.Name = "lblOverdueSubtitle";
            lblOverdueSubtitle.Size = new Size(95, 12);
            lblOverdueSubtitle.TabIndex = 5;
            lblOverdueSubtitle.Text = "Books past due date";
            // 
            // lblOverdueValue
            // 
            lblOverdueValue.AutoSize = true;
            lblOverdueValue.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdueValue.ForeColor = Color.FromArgb(158, 41, 51);
            lblOverdueValue.Location = new Point(76, 38);
            lblOverdueValue.Name = "lblOverdueValue";
            lblOverdueValue.Size = new Size(49, 37);
            lblOverdueValue.TabIndex = 4;
            lblOverdueValue.Text = "18";
            // 
            // lblOverdueTitle
            // 
            lblOverdueTitle.AutoSize = true;
            lblOverdueTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdueTitle.ForeColor = Color.FromArgb(196, 61, 72);
            lblOverdueTitle.Location = new Point(80, 20);
            lblOverdueTitle.Name = "lblOverdueTitle";
            lblOverdueTitle.Size = new Size(103, 15);
            lblOverdueTitle.TabIndex = 3;
            lblOverdueTitle.Text = "Overdue Returns";
            // 
            // pnlPendingReq
            // 
            pnlPendingReq.BackColor = Color.FromArgb(255, 244, 222);
            pnlPendingReq.BorderStyle = BorderStyle.FixedSingle;
            pnlPendingReq.Controls.Add(pictureBox3);
            pnlPendingReq.Controls.Add(lblPendingSubtitle);
            pnlPendingReq.Controls.Add(lblPendingValue);
            pnlPendingReq.Controls.Add(lblPendingTitle);
            pnlPendingReq.Location = new Point(488, 120);
            pnlPendingReq.Name = "pnlPendingReq";
            pnlPendingReq.Size = new Size(220, 120);
            pnlPendingReq.TabIndex = 4;
            // 
            // lblPendingSubtitle
            // 
            lblPendingSubtitle.AutoSize = true;
            lblPendingSubtitle.Font = new Font("Segoe UI", 7F);
            lblPendingSubtitle.ForeColor = Color.FromArgb(88, 113, 139);
            lblPendingSubtitle.Location = new Point(80, 80);
            lblPendingSubtitle.Name = "lblPendingSubtitle";
            lblPendingSubtitle.Size = new Size(83, 12);
            lblPendingSubtitle.TabIndex = 4;
            lblPendingSubtitle.Text = "Awaiting approval";
            // 
            // lblPendingValue
            // 
            lblPendingValue.AutoSize = true;
            lblPendingValue.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingValue.ForeColor = Color.FromArgb(138, 90, 18);
            lblPendingValue.Location = new Point(76, 38);
            lblPendingValue.Name = "lblPendingValue";
            lblPendingValue.Size = new Size(33, 37);
            lblPendingValue.TabIndex = 3;
            lblPendingValue.Text = "4";
            // 
            // lblPendingTitle
            // 
            lblPendingTitle.AutoSize = true;
            lblPendingTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingTitle.ForeColor = Color.FromArgb(183, 121, 31);
            lblPendingTitle.Location = new Point(80, 20);
            lblPendingTitle.Name = "lblPendingTitle";
            lblPendingTitle.Size = new Size(101, 15);
            lblPendingTitle.TabIndex = 2;
            lblPendingTitle.Text = "Pending Request";
            // 
            // pnlAvailBooks
            // 
            pnlAvailBooks.BackColor = Color.FromArgb(242, 251, 246);
            pnlAvailBooks.BorderStyle = BorderStyle.FixedSingle;
            pnlAvailBooks.Controls.Add(pictureBox2);
            pnlAvailBooks.Controls.Add(lblAvailBooksSubtitle);
            pnlAvailBooks.Controls.Add(lblAvailBooksValue);
            pnlAvailBooks.Controls.Add(lblAvailBooksTitle);
            pnlAvailBooks.Location = new Point(248, 120);
            pnlAvailBooks.Name = "pnlAvailBooks";
            pnlAvailBooks.Size = new Size(220, 120);
            pnlAvailBooks.TabIndex = 3;
            // 
            // lblAvailBooksSubtitle
            // 
            lblAvailBooksSubtitle.AutoSize = true;
            lblAvailBooksSubtitle.Font = new Font("Segoe UI", 7F);
            lblAvailBooksSubtitle.ForeColor = Color.FromArgb(88, 113, 139);
            lblAvailBooksSubtitle.Location = new Point(80, 80);
            lblAvailBooksSubtitle.Name = "lblAvailBooksSubtitle";
            lblAvailBooksSubtitle.Size = new Size(122, 12);
            lblAvailBooksSubtitle.TabIndex = 3;
            lblAvailBooksSubtitle.Text = "Books ready for borrowing";
            // 
            // lblAvailBooksValue
            // 
            lblAvailBooksValue.AutoSize = true;
            lblAvailBooksValue.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailBooksValue.ForeColor = Color.FromArgb(23, 106, 67);
            lblAvailBooksValue.Location = new Point(76, 38);
            lblAvailBooksValue.Name = "lblAvailBooksValue";
            lblAvailBooksValue.Size = new Size(49, 37);
            lblAvailBooksValue.TabIndex = 2;
            lblAvailBooksValue.Text = "92";
            // 
            // lblAvailBooksTitle
            // 
            lblAvailBooksTitle.AutoSize = true;
            lblAvailBooksTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailBooksTitle.ForeColor = Color.FromArgb(33, 134, 83);
            lblAvailBooksTitle.Location = new Point(80, 20);
            lblAvailBooksTitle.Name = "lblAvailBooksTitle";
            lblAvailBooksTitle.Size = new Size(94, 15);
            lblAvailBooksTitle.TabIndex = 1;
            lblAvailBooksTitle.Text = "Available Books";
            // 
            // pnlTotalBooks
            // 
            pnlTotalBooks.BackColor = Color.FromArgb(240, 246, 253);
            pnlTotalBooks.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalBooks.Controls.Add(pictureBox1);
            pnlTotalBooks.Controls.Add(lblTotalBooksSubtitle);
            pnlTotalBooks.Controls.Add(lblTotalBooksValue);
            pnlTotalBooks.Controls.Add(lblTotalBooksTitle);
            pnlTotalBooks.Location = new Point(10, 120);
            pnlTotalBooks.Name = "pnlTotalBooks";
            pnlTotalBooks.Size = new Size(220, 120);
            pnlTotalBooks.TabIndex = 2;
            // 
            // lblTotalBooksSubtitle
            // 
            lblTotalBooksSubtitle.AutoSize = true;
            lblTotalBooksSubtitle.Font = new Font("Segoe UI", 7F);
            lblTotalBooksSubtitle.ForeColor = Color.FromArgb(88, 113, 139);
            lblTotalBooksSubtitle.Location = new Point(80, 80);
            lblTotalBooksSubtitle.Name = "lblTotalBooksSubtitle";
            lblTotalBooksSubtitle.Size = new Size(102, 12);
            lblTotalBooksSubtitle.TabIndex = 2;
            lblTotalBooksSubtitle.Text = "All books in the library";
            // 
            // lblTotalBooksValue
            // 
            lblTotalBooksValue.AutoSize = true;
            lblTotalBooksValue.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBooksValue.ForeColor = Color.FromArgb(23, 63, 104);
            lblTotalBooksValue.Location = new Point(75, 38);
            lblTotalBooksValue.Name = "lblTotalBooksValue";
            lblTotalBooksValue.Size = new Size(65, 37);
            lblTotalBooksValue.TabIndex = 1;
            lblTotalBooksValue.Text = "110";
            // 
            // lblTotalBooksTitle
            // 
            lblTotalBooksTitle.AutoSize = true;
            lblTotalBooksTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBooksTitle.ForeColor = Color.FromArgb(36, 77, 120);
            lblTotalBooksTitle.Location = new Point(80, 20);
            lblTotalBooksTitle.Name = "lblTotalBooksTitle";
            lblTotalBooksTitle.Size = new Size(71, 15);
            lblTotalBooksTitle.TabIndex = 0;
            lblTotalBooksTitle.Text = "Total Books";
            // 
            // pnlHeaderLine
            // 
            pnlHeaderLine.BackColor = Color.FromArgb(220, 230, 240);
            pnlHeaderLine.Location = new Point(0, 98);
            pnlHeaderLine.Name = "pnlHeaderLine";
            pnlHeaderLine.Size = new Size(958, 2);
            pnlHeaderLine.TabIndex = 1;
            // 
            // pnlHeaderDashB
            // 
            pnlHeaderDashB.Controls.Add(lblSubtitle);
            pnlHeaderDashB.Controls.Add(lblWelcomeSA);
            pnlHeaderDashB.Location = new Point(0, 0);
            pnlHeaderDashB.Margin = new Padding(0);
            pnlHeaderDashB.Name = "pnlHeaderDashB";
            pnlHeaderDashB.Size = new Size(956, 703);
            pnlHeaderDashB.TabIndex = 0;
            pnlHeaderDashB.Paint += pnlHeader_Paint;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(32, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(274, 17);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Library Book Borrowing Management System.";
            // 
            // lblWelcomeSA
            // 
            lblWelcomeSA.AutoSize = true;
            lblWelcomeSA.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWelcomeSA.ForeColor = Color.FromArgb(36, 77, 120);
            lblWelcomeSA.Location = new Point(25, 20);
            lblWelcomeSA.Name = "lblWelcomeSA";
            lblWelcomeSA.Size = new Size(290, 32);
            lblWelcomeSA.TabIndex = 1;
            lblWelcomeSA.Text = "Welcome, Super Admin!";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 35);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(15, 35);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(15, 35);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(50, 50);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(15, 35);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(50, 50);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 7;
            pictureBox4.TabStop = false;
            // 
            // DashboardPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlDashMain);
            Margin = new Padding(0);
            Name = "DashboardPage";
            Size = new Size(958, 705);
            pnlDashMain.ResumeLayout(false);
            pnlRecentAct.ResumeLayout(false);
            pnlRecentAct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).EndInit();
            pnlOverdueReturns.ResumeLayout(false);
            pnlOverdueReturns.PerformLayout();
            pnlPendingReq.ResumeLayout(false);
            pnlPendingReq.PerformLayout();
            pnlAvailBooks.ResumeLayout(false);
            pnlAvailBooks.PerformLayout();
            pnlTotalBooks.ResumeLayout(false);
            pnlTotalBooks.PerformLayout();
            pnlHeaderDashB.ResumeLayout(false);
            pnlHeaderDashB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDashMain;
        private Panel pnlRecentAct;
        private DataGridView dgvRecentActivity;
        private DataGridViewTextBoxColumn colDateTime;
        private DataGridViewTextBoxColumn colUser;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colDetails;
        private Label lblRecentAct;
        private Panel pnlOverdueReturns;
        private Label lblOverdueSubtitle;
        private Label lblOverdueValue;
        private Label lblOverdueTitle;
        private Panel pnlPendingReq;
        private Label lblPendingSubtitle;
        private Label lblPendingValue;
        private Label lblPendingTitle;
        private Panel pnlAvailBooks;
        private Label lblAvailBooksSubtitle;
        private Label lblAvailBooksValue;
        private Label lblAvailBooksTitle;
        private Panel pnlTotalBooks;
        private Label lblTotalBooksSubtitle;
        private Label lblTotalBooksValue;
        private Label lblTotalBooksTitle;
        private Panel pnlHeaderLine;
        private Panel pnlHeaderDashB;
        private Label lblSubtitle;
        private Label lblWelcomeSA;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
    }
}
