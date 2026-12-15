namespace SuperAdmin_Form.Admin
{
    partial class AdminDashboardPage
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboardPage));
            lblWelcomeAdmin = new Label();
            lblTotalBooksTitle = new Label();
            pnlRecentAct = new Panel();
            dgvRecentActivity = new DataGridView();
            colDateTime = new DataGridViewTextBoxColumn();
            colUser = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colDetails = new DataGridViewTextBoxColumn();
            lblRecentAct = new Label();
            lblTotalBooksSubtitle = new Label();
            lblTotalBooksValue = new Label();
            lblAvailBooksSubtitle = new Label();
            lblAvailBooksValue = new Label();
            lblAvailBooksTitle = new Label();
            lblPendingTitle = new Label();
            panel1 = new Panel();
            lblOverdueSubtitle = new Label();
            lblOverdueValue = new Label();
            lblOverdueTitle = new Label();
            lblPendingSubtitle = new Label();
            lblPendingValue = new Label();
            lblSubtitle = new Label();
            pnlPendingReq = new Panel();
            pnlAvailBooks = new Panel();
            pnlTotalBooks = new Panel();
            pnlDashMain = new Panel();
            pnlHeaderLine = new Panel();
            pnlHeaderDashB = new Panel();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pnlRecentAct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).BeginInit();
            panel1.SuspendLayout();
            pnlPendingReq.SuspendLayout();
            pnlAvailBooks.SuspendLayout();
            pnlTotalBooks.SuspendLayout();
            pnlDashMain.SuspendLayout();
            pnlHeaderDashB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // lblWelcomeAdmin
            // 
            lblWelcomeAdmin.AutoSize = true;
            lblWelcomeAdmin.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWelcomeAdmin.ForeColor = Color.FromArgb(36, 77, 120);
            lblWelcomeAdmin.Location = new Point(25, 20);
            lblWelcomeAdmin.Name = "lblWelcomeAdmin";
            lblWelcomeAdmin.Size = new Size(217, 32);
            lblWelcomeAdmin.TabIndex = 1;
            lblWelcomeAdmin.Text = "Welcome, Admin!";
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
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(234, 242, 251);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(23, 63, 104);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(232, 239, 248);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvRecentActivity.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvRecentActivity.ColumnHeadersHeight = 38;
            dgvRecentActivity.Columns.AddRange(new DataGridViewColumn[] { colDateTime, colUser, colAction, colDetails });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(51, 75, 99);
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvRecentActivity.DefaultCellStyle = dataGridViewCellStyle4;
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
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(252, 235, 236);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(lblOverdueSubtitle);
            panel1.Controls.Add(lblOverdueValue);
            panel1.Controls.Add(lblOverdueTitle);
            panel1.Location = new Point(725, 120);
            panel1.Name = "panel1";
            panel1.Size = new Size(220, 120);
            panel1.TabIndex = 5;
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
            // pnlDashMain
            // 
            pnlDashMain.BackColor = Color.FromArgb(245, 248, 252);
            pnlDashMain.BorderStyle = BorderStyle.FixedSingle;
            pnlDashMain.Controls.Add(pnlRecentAct);
            pnlDashMain.Controls.Add(panel1);
            pnlDashMain.Controls.Add(pnlPendingReq);
            pnlDashMain.Controls.Add(pnlAvailBooks);
            pnlDashMain.Controls.Add(pnlTotalBooks);
            pnlDashMain.Controls.Add(pnlHeaderLine);
            pnlDashMain.Controls.Add(pnlHeaderDashB);
            pnlDashMain.Location = new Point(0, 0);
            pnlDashMain.Margin = new Padding(0);
            pnlDashMain.Name = "pnlDashMain";
            pnlDashMain.Size = new Size(958, 705);
            pnlDashMain.TabIndex = 3;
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
            pnlHeaderDashB.Controls.Add(lblWelcomeAdmin);
            pnlHeaderDashB.Location = new Point(0, 0);
            pnlHeaderDashB.Margin = new Padding(0);
            pnlHeaderDashB.Name = "pnlHeaderDashB";
            pnlHeaderDashB.Size = new Size(956, 703);
            pnlHeaderDashB.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 35);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(15, 35);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(15, 35);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(50, 50);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(15, 35);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(50, 50);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 6;
            pictureBox4.TabStop = false;
            // 
            // AdminDashboardPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlDashMain);
            Name = "AdminDashboardPage";
            Size = new Size(958, 705);
            pnlRecentAct.ResumeLayout(false);
            pnlRecentAct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlPendingReq.ResumeLayout(false);
            pnlPendingReq.PerformLayout();
            pnlAvailBooks.ResumeLayout(false);
            pnlAvailBooks.PerformLayout();
            pnlTotalBooks.ResumeLayout(false);
            pnlTotalBooks.PerformLayout();
            pnlDashMain.ResumeLayout(false);
            pnlHeaderDashB.ResumeLayout(false);
            pnlHeaderDashB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblWelcomeAdmin;
        private Label lblTotalBooksTitle;
        private Panel pnlRecentAct;
        private DataGridView dgvRecentActivity;
        private DataGridViewTextBoxColumn colDateTime;
        private DataGridViewTextBoxColumn colUser;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colDetails;
        private Label lblRecentAct;
        private Label lblTotalBooksSubtitle;
        private Label lblTotalBooksValue;
        private Label lblAvailBooksSubtitle;
        private Label lblAvailBooksValue;
        private Label lblAvailBooksTitle;
        private Label lblPendingTitle;
        private Panel panel1;
        private Label lblOverdueSubtitle;
        private Label lblOverdueValue;
        private Label lblOverdueTitle;
        private Label lblPendingSubtitle;
        private Label lblPendingValue;
        private Label lblSubtitle;
        private Panel pnlPendingReq;
        private Panel pnlAvailBooks;
        private Panel pnlTotalBooks;
        private Panel pnlDashMain;
        private Panel pnlHeaderLine;
        private Panel pnlHeaderDashB;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
    }
}
