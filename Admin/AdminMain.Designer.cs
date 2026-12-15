namespace SuperAdmin_Form.Admin
{
    partial class AdminMain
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminMain));
            pictureBox1 = new PictureBox();
            pnlSettingsSubmenu = new Panel();
            btnChangePass = new Button();
            btnManageAccounts = new Button();
            pnlManageAccountsSubmenu = new Panel();
            btnViewAllAcc = new Button();
            btnRegStud = new Button();
            lblSystemName = new Label();
            pnlContent = new Panel();
            ucadminDashboardPage = new AdminDashboardPage();
            ucadminViewAllAccPage = new AdminViewAllAccPage();
            ucChangePassPage = new SuperAdmin_Form.SA_Pages.UserControls.ChangePassPage();
            ucRegUserPage = new SuperAdmin_Form.SA_Pages.UserControls.RegUserPage();
            ucOverduePage = new SuperAdmin_Form.SA_Pages.UserControls.OverduePage();
            ucReturnsPage = new SuperAdmin_Form.SA_Pages.UserControls.ReturnsPage();
            ucBorrowingReqPage = new SuperAdmin_Form.SA_Pages.UserControls.BorrowingReqPage();
            ucManageBooksPage = new SuperAdmin_Form.SuperAdmin.UserControls.ManageBooksPage();
            lblUserRole = new Label();
            pnlBorrowingSubmenu = new Panel();
            btnDue = new Button();
            btnReturns = new Button();
            btnBorrowingReq = new Button();
            btnBorrowingMgt = new Button();
            btnSettings = new Button();
            btnLogOut = new Button();
            btnManageBooks = new Button();
            btn_dashboard = new Button();
            pnlHeaderContiner = new Panel();
            pnl_LeftSideBar = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlSettingsSubmenu.SuspendLayout();
            pnlManageAccountsSubmenu.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlBorrowingSubmenu.SuspendLayout();
            pnlHeaderContiner.SuspendLayout();
            pnl_LeftSideBar.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(21, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(49, 47);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // pnlSettingsSubmenu
            // 
            pnlSettingsSubmenu.Controls.Add(btnChangePass);
            pnlSettingsSubmenu.Controls.Add(btnManageAccounts);
            pnlSettingsSubmenu.Controls.Add(pnlManageAccountsSubmenu);
            pnlSettingsSubmenu.Location = new Point(30, 478);
            pnlSettingsSubmenu.Name = "pnlSettingsSubmenu";
            pnlSettingsSubmenu.Size = new Size(196, 90);
            pnlSettingsSubmenu.TabIndex = 11;
            pnlSettingsSubmenu.Visible = false;
            // 
            // btnChangePass
            // 
            btnChangePass.Cursor = Cursors.Hand;
            btnChangePass.FlatAppearance.BorderSize = 0;
            btnChangePass.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnChangePass.FlatStyle = FlatStyle.Flat;
            btnChangePass.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChangePass.ForeColor = Color.White;
            btnChangePass.Location = new Point(0, 45);
            btnChangePass.Name = "btnChangePass";
            btnChangePass.Size = new Size(197, 44);
            btnChangePass.TabIndex = 13;
            btnChangePass.Text = "Change Paasword";
            btnChangePass.TextAlign = ContentAlignment.MiddleLeft;
            btnChangePass.UseVisualStyleBackColor = false;
            btnChangePass.Click += btnChangePass_Click;
            // 
            // btnManageAccounts
            // 
            btnManageAccounts.Cursor = Cursors.Hand;
            btnManageAccounts.FlatAppearance.BorderSize = 0;
            btnManageAccounts.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnManageAccounts.FlatStyle = FlatStyle.Flat;
            btnManageAccounts.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnManageAccounts.ForeColor = Color.White;
            btnManageAccounts.Location = new Point(0, 0);
            btnManageAccounts.Name = "btnManageAccounts";
            btnManageAccounts.Size = new Size(197, 44);
            btnManageAccounts.TabIndex = 12;
            btnManageAccounts.Text = "Manage Accounts";
            btnManageAccounts.TextAlign = ContentAlignment.MiddleLeft;
            btnManageAccounts.UseVisualStyleBackColor = false;
            btnManageAccounts.Click += btnManageAccounts_Click;
            // 
            // pnlManageAccountsSubmenu
            // 
            pnlManageAccountsSubmenu.Controls.Add(btnViewAllAcc);
            pnlManageAccountsSubmenu.Controls.Add(btnRegStud);
            pnlManageAccountsSubmenu.Location = new Point(0, 0);
            pnlManageAccountsSubmenu.Name = "pnlManageAccountsSubmenu";
            pnlManageAccountsSubmenu.Size = new Size(195, 90);
            pnlManageAccountsSubmenu.TabIndex = 12;
            pnlManageAccountsSubmenu.Visible = false;
            // 
            // btnViewAllAcc
            // 
            btnViewAllAcc.Cursor = Cursors.Hand;
            btnViewAllAcc.FlatAppearance.BorderSize = 0;
            btnViewAllAcc.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnViewAllAcc.FlatStyle = FlatStyle.Flat;
            btnViewAllAcc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnViewAllAcc.ForeColor = Color.White;
            btnViewAllAcc.Location = new Point(15, 45);
            btnViewAllAcc.Name = "btnViewAllAcc";
            btnViewAllAcc.Size = new Size(182, 44);
            btnViewAllAcc.TabIndex = 13;
            btnViewAllAcc.Text = "View All Account";
            btnViewAllAcc.TextAlign = ContentAlignment.MiddleLeft;
            btnViewAllAcc.UseVisualStyleBackColor = true;
            btnViewAllAcc.Click += btnViewAllAcc_Click;
            // 
            // btnRegStud
            // 
            btnRegStud.Cursor = Cursors.Hand;
            btnRegStud.FlatAppearance.BorderSize = 0;
            btnRegStud.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnRegStud.FlatStyle = FlatStyle.Flat;
            btnRegStud.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegStud.ForeColor = Color.White;
            btnRegStud.Location = new Point(15, 0);
            btnRegStud.Name = "btnRegStud";
            btnRegStud.Size = new Size(182, 44);
            btnRegStud.TabIndex = 12;
            btnRegStud.Text = "Register Student";
            btnRegStud.TextAlign = ContentAlignment.MiddleLeft;
            btnRegStud.UseVisualStyleBackColor = true;
            btnRegStud.Click += btnRegStud_Click;
            // 
            // lblSystemName
            // 
            lblSystemName.AutoSize = true;
            lblSystemName.BackColor = Color.Transparent;
            lblSystemName.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSystemName.ForeColor = Color.White;
            lblSystemName.Location = new Point(65, 25);
            lblSystemName.Name = "lblSystemName";
            lblSystemName.Size = new Size(139, 25);
            lblSystemName.TabIndex = 0;
            lblSystemName.Text = "Library System";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(245, 248, 252);
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Controls.Add(ucadminDashboardPage);
            pnlContent.Controls.Add(ucadminViewAllAccPage);
            pnlContent.Controls.Add(ucChangePassPage);
            pnlContent.Controls.Add(ucRegUserPage);
            pnlContent.Controls.Add(ucOverduePage);
            pnlContent.Controls.Add(ucReturnsPage);
            pnlContent.Controls.Add(ucBorrowingReqPage);
            pnlContent.Controls.Add(ucManageBooksPage);
            pnlContent.Location = new Point(226, -2);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(958, 705);
            pnlContent.TabIndex = 3;
            // 
            // ucadminDashboardPage
            // 
            ucadminDashboardPage.Location = new Point(0, 0);
            ucadminDashboardPage.Name = "ucadminDashboardPage";
            ucadminDashboardPage.Size = new Size(958, 705);
            ucadminDashboardPage.TabIndex = 15;
            // 
            // ucadminViewAllAccPage
            // 
            ucadminViewAllAccPage.BackColor = Color.FromArgb(245, 248, 252);
            ucadminViewAllAccPage.Location = new Point(0, 0);
            ucadminViewAllAccPage.Name = "ucadminViewAllAccPage";
            ucadminViewAllAccPage.Size = new Size(958, 705);
            ucadminViewAllAccPage.TabIndex = 16;
            // 
            // ucChangePassPage
            // 
            ucChangePassPage.BackColor = Color.FromArgb(245, 248, 252);
            ucChangePassPage.Dock = DockStyle.Fill;
            ucChangePassPage.Location = new Point(0, 0);
            ucChangePassPage.Name = "ucChangePassPage";
            ucChangePassPage.Size = new Size(956, 703);
            ucChangePassPage.TabIndex = 14;
            // 
            // ucRegUserPage
            // 
            ucRegUserPage.BackColor = Color.FromArgb(245, 248, 252);
            ucRegUserPage.Dock = DockStyle.Fill;
            ucRegUserPage.Location = new Point(0, 0);
            ucRegUserPage.Name = "ucRegUserPage";
            ucRegUserPage.Size = new Size(956, 703);
            ucRegUserPage.TabIndex = 12;
            // 
            // ucOverduePage
            // 
            ucOverduePage.BackColor = Color.FromArgb(245, 248, 252);
            ucOverduePage.Dock = DockStyle.Fill;
            ucOverduePage.Location = new Point(0, 0);
            ucOverduePage.Name = "ucOverduePage";
            ucOverduePage.Size = new Size(956, 703);
            ucOverduePage.TabIndex = 10;
            // 
            // ucReturnsPage
            // 
            ucReturnsPage.BackColor = Color.FromArgb(245, 248, 252);
            ucReturnsPage.Dock = DockStyle.Fill;
            ucReturnsPage.Location = new Point(0, 0);
            ucReturnsPage.Name = "ucReturnsPage";
            ucReturnsPage.Size = new Size(956, 703);
            ucReturnsPage.TabIndex = 9;
            // 
            // ucBorrowingReqPage
            // 
            ucBorrowingReqPage.BackColor = Color.FromArgb(245, 248, 252);
            ucBorrowingReqPage.Dock = DockStyle.Fill;
            ucBorrowingReqPage.Location = new Point(0, 0);
            ucBorrowingReqPage.Name = "ucBorrowingReqPage";
            ucBorrowingReqPage.Size = new Size(956, 703);
            ucBorrowingReqPage.TabIndex = 9;
            // 
            // ucManageBooksPage
            // 
            ucManageBooksPage.BackColor = Color.FromArgb(245, 248, 252);
            ucManageBooksPage.Dock = DockStyle.Fill;
            ucManageBooksPage.Location = new Point(0, 0);
            ucManageBooksPage.Margin = new Padding(0);
            ucManageBooksPage.Name = "ucManageBooksPage";
            ucManageBooksPage.Size = new Size(956, 703);
            ucManageBooksPage.TabIndex = 8;
            // 
            // lblUserRole
            // 
            lblUserRole.AutoSize = true;
            lblUserRole.BackColor = Color.Transparent;
            lblUserRole.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserRole.ForeColor = Color.FromArgb(214, 229, 245);
            lblUserRole.Location = new Point(67, 50);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(101, 17);
            lblUserRole.TabIndex = 1;
            lblUserRole.Text = "Admin/Librarian";
            // 
            // pnlBorrowingSubmenu
            // 
            pnlBorrowingSubmenu.Controls.Add(btnDue);
            pnlBorrowingSubmenu.Controls.Add(btnReturns);
            pnlBorrowingSubmenu.Controls.Add(btnBorrowingReq);
            pnlBorrowingSubmenu.Location = new Point(30, 234);
            pnlBorrowingSubmenu.Name = "pnlBorrowingSubmenu";
            pnlBorrowingSubmenu.Size = new Size(196, 135);
            pnlBorrowingSubmenu.TabIndex = 10;
            pnlBorrowingSubmenu.Visible = false;
            // 
            // btnDue
            // 
            btnDue.Cursor = Cursors.Hand;
            btnDue.FlatAppearance.BorderSize = 0;
            btnDue.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnDue.FlatStyle = FlatStyle.Flat;
            btnDue.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDue.ForeColor = Color.White;
            btnDue.Location = new Point(0, 90);
            btnDue.Name = "btnDue";
            btnDue.Size = new Size(197, 44);
            btnDue.TabIndex = 7;
            btnDue.Text = "Overdue";
            btnDue.TextAlign = ContentAlignment.MiddleLeft;
            btnDue.UseVisualStyleBackColor = false;
            btnDue.Click += btnDue_Click;
            // 
            // btnReturns
            // 
            btnReturns.Cursor = Cursors.Hand;
            btnReturns.FlatAppearance.BorderSize = 0;
            btnReturns.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnReturns.FlatStyle = FlatStyle.Flat;
            btnReturns.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReturns.ForeColor = Color.White;
            btnReturns.Location = new Point(0, 45);
            btnReturns.Name = "btnReturns";
            btnReturns.Size = new Size(197, 44);
            btnReturns.TabIndex = 6;
            btnReturns.Text = "Returns";
            btnReturns.TextAlign = ContentAlignment.MiddleLeft;
            btnReturns.UseVisualStyleBackColor = false;
            btnReturns.Click += btnReturns_Click;
            // 
            // btnBorrowingReq
            // 
            btnBorrowingReq.Cursor = Cursors.Hand;
            btnBorrowingReq.FlatAppearance.BorderSize = 0;
            btnBorrowingReq.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnBorrowingReq.FlatStyle = FlatStyle.Flat;
            btnBorrowingReq.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBorrowingReq.ForeColor = Color.White;
            btnBorrowingReq.Location = new Point(0, 0);
            btnBorrowingReq.Name = "btnBorrowingReq";
            btnBorrowingReq.Size = new Size(197, 44);
            btnBorrowingReq.TabIndex = 5;
            btnBorrowingReq.Text = "Borrowing Request";
            btnBorrowingReq.TextAlign = ContentAlignment.MiddleLeft;
            btnBorrowingReq.UseVisualStyleBackColor = false;
            btnBorrowingReq.Click += btnBorrowingReq_Click;
            // 
            // btnBorrowingMgt
            // 
            btnBorrowingMgt.Cursor = Cursors.Hand;
            btnBorrowingMgt.FlatAppearance.BorderSize = 0;
            btnBorrowingMgt.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnBorrowingMgt.FlatStyle = FlatStyle.Flat;
            btnBorrowingMgt.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBorrowingMgt.ForeColor = Color.White;
            btnBorrowingMgt.Image = (Image)resources.GetObject("btnBorrowingMgt.Image");
            btnBorrowingMgt.ImageAlign = ContentAlignment.MiddleLeft;
            btnBorrowingMgt.Location = new Point(0, 190);
            btnBorrowingMgt.Name = "btnBorrowingMgt";
            btnBorrowingMgt.Padding = new Padding(10, 0, 0, 0);
            btnBorrowingMgt.Size = new Size(227, 44);
            btnBorrowingMgt.TabIndex = 9;
            btnBorrowingMgt.Text = "  Borrowing Management";
            btnBorrowingMgt.TextAlign = ContentAlignment.MiddleLeft;
            btnBorrowingMgt.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBorrowingMgt.UseVisualStyleBackColor = false;
            btnBorrowingMgt.Click += btnBorrowingMgt_Click;
            // 
            // btnSettings
            // 
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSettings.ForeColor = Color.White;
            btnSettings.Image = (Image)resources.GetObject("btnSettings.Image");
            btnSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnSettings.Location = new Point(0, 370);
            btnSettings.Name = "btnSettings";
            btnSettings.Padding = new Padding(10, 0, 0, 0);
            btnSettings.Size = new Size(227, 44);
            btnSettings.TabIndex = 8;
            btnSettings.Text = "  Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.FromArgb(18, 59, 100);
            btnLogOut.Cursor = Cursors.Hand;
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.Image = (Image)resources.GetObject("btnLogOut.Image");
            btnLogOut.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogOut.Location = new Point(0, 656);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Padding = new Padding(10, 0, 0, 0);
            btnLogOut.Size = new Size(227, 44);
            btnLogOut.TabIndex = 7;
            btnLogOut.Text = "   Log out";
            btnLogOut.TextAlign = ContentAlignment.MiddleLeft;
            btnLogOut.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // btnManageBooks
            // 
            btnManageBooks.Cursor = Cursors.Hand;
            btnManageBooks.FlatAppearance.BorderSize = 0;
            btnManageBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnManageBooks.FlatStyle = FlatStyle.Flat;
            btnManageBooks.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnManageBooks.ForeColor = Color.White;
            btnManageBooks.Image = (Image)resources.GetObject("btnManageBooks.Image");
            btnManageBooks.ImageAlign = ContentAlignment.MiddleLeft;
            btnManageBooks.Location = new Point(0, 145);
            btnManageBooks.Name = "btnManageBooks";
            btnManageBooks.Padding = new Padding(10, 0, 0, 0);
            btnManageBooks.Size = new Size(227, 44);
            btnManageBooks.TabIndex = 3;
            btnManageBooks.Text = "  Manage Books";
            btnManageBooks.TextAlign = ContentAlignment.MiddleLeft;
            btnManageBooks.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnManageBooks.UseVisualStyleBackColor = false;
            btnManageBooks.Click += btnManageBooks_Click;
            // 
            // btn_dashboard
            // 
            btn_dashboard.Cursor = Cursors.Hand;
            btn_dashboard.FlatAppearance.BorderSize = 0;
            btn_dashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btn_dashboard.FlatStyle = FlatStyle.Flat;
            btn_dashboard.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_dashboard.ForeColor = Color.White;
            btn_dashboard.Image = (Image)resources.GetObject("btn_dashboard.Image");
            btn_dashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btn_dashboard.Location = new Point(0, 100);
            btn_dashboard.Name = "btn_dashboard";
            btn_dashboard.Padding = new Padding(10, 0, 0, 0);
            btn_dashboard.Size = new Size(227, 44);
            btn_dashboard.TabIndex = 1;
            btn_dashboard.Text = "  DashBoard";
            btn_dashboard.TextAlign = ContentAlignment.MiddleLeft;
            btn_dashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn_dashboard.UseVisualStyleBackColor = false;
            btn_dashboard.Click += btn_dashboard_Click;
            // 
            // pnlHeaderContiner
            // 
            pnlHeaderContiner.BackColor = Color.FromArgb(36, 77, 115);
            pnlHeaderContiner.Controls.Add(pictureBox1);
            pnlHeaderContiner.Controls.Add(lblUserRole);
            pnlHeaderContiner.Controls.Add(lblSystemName);
            pnlHeaderContiner.Location = new Point(0, 0);
            pnlHeaderContiner.Name = "pnlHeaderContiner";
            pnlHeaderContiner.Size = new Size(227, 110);
            pnlHeaderContiner.TabIndex = 12;
            // 
            // pnl_LeftSideBar
            // 
            pnl_LeftSideBar.BackColor = Color.FromArgb(16, 47, 80);
            pnl_LeftSideBar.Controls.Add(pnlSettingsSubmenu);
            pnl_LeftSideBar.Controls.Add(pnlBorrowingSubmenu);
            pnl_LeftSideBar.Controls.Add(btnBorrowingMgt);
            pnl_LeftSideBar.Controls.Add(btnSettings);
            pnl_LeftSideBar.Controls.Add(btnLogOut);
            pnl_LeftSideBar.Controls.Add(btnManageBooks);
            pnl_LeftSideBar.Controls.Add(btn_dashboard);
            pnl_LeftSideBar.Controls.Add(pnlHeaderContiner);
            pnl_LeftSideBar.Location = new Point(0, -2);
            pnl_LeftSideBar.Name = "pnl_LeftSideBar";
            pnl_LeftSideBar.Size = new Size(227, 705);
            pnl_LeftSideBar.TabIndex = 2;
            // 
            // AdminMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 701);
            Controls.Add(pnlContent);
            Controls.Add(pnl_LeftSideBar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlSettingsSubmenu.ResumeLayout(false);
            pnlManageAccountsSubmenu.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlBorrowingSubmenu.ResumeLayout(false);
            pnlHeaderContiner.ResumeLayout(false);
            pnlHeaderContiner.PerformLayout();
            pnl_LeftSideBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel pnlSettingsSubmenu;
        private Button btnChangePass;
        private Button btnManageAccounts;
        private Panel pnlManageAccountsSubmenu;
        private Button btnViewAllAcc;
        private Button btnRegStud;
        private Label lblSystemName;
        private Panel pnlContent;
        private SA_Pages.UserControls.ChangePassPage ucChangePassPage;
        private SA_Pages.UserControls.RegUserPage ucRegUserPage;
        private SA_Pages.UserControls.OverduePage ucOverduePage;
        private SA_Pages.UserControls.ReturnsPage ucReturnsPage;
        private SA_Pages.UserControls.BorrowingReqPage ucBorrowingReqPage;
        private SuperAdmin.UserControls.ManageBooksPage ucManageBooksPage;
        private Label lblUserRole;
        private Panel pnlBorrowingSubmenu;
        private Button btnDue;
        private Button btnReturns;
        private Button btnBorrowingReq;
        private Button btnBorrowingMgt;
        private Button btnSettings;
        private Button btnLogOut;
        private Button btnManageBooks;
        private Button btn_dashboard;
        private Panel pnlHeaderContiner;
        private Panel pnl_LeftSideBar;
        private AdminDashboardPage ucadminDashboardPage;
        private AdminViewAllAccPage ucadminViewAllAccPage;
    }
}