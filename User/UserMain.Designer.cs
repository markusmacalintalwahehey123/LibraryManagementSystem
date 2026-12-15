namespace LibraryManagementSystem.User
{
    partial class UserMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserMain));
            pictureBox1 = new PictureBox();
            pnlSettingsSubmenu = new Panel();
            btnChangePass = new Button();
            btnMyAcc = new Button();
            lblSystemName = new Label();
            pnlContent = new Panel();
            ucchangePassPage = new SuperAdmin_Form.SA_Pages.UserControls.ChangePassPage();
            ucmyAccountPage = new MyAccountPage();
            ucrequestReturnPage = new RequestReturnPage();
            ucmyBorrowedBooksPage = new MyBorrowedBooksPage();
            ucbrowseBooksPage = new BrowseBooksPage();
            lblUserRole = new Label();
            btnRequestReturn = new Button();
            btnSettings = new Button();
            btnLogOut = new Button();
            btnMyBorrowedBooks = new Button();
            btnBrowseBooks = new Button();
            pnlHeaderContiner = new Panel();
            pnl_LeftSideBar = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlSettingsSubmenu.SuspendLayout();
            pnlContent.SuspendLayout();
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
            pnlSettingsSubmenu.Controls.Add(btnMyAcc);
            pnlSettingsSubmenu.Location = new Point(30, 285);
            pnlSettingsSubmenu.Name = "pnlSettingsSubmenu";
            pnlSettingsSubmenu.Size = new Size(196, 90);
            pnlSettingsSubmenu.TabIndex = 11;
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
            // btnMyAcc
            // 
            btnMyAcc.Cursor = Cursors.Hand;
            btnMyAcc.FlatAppearance.BorderSize = 0;
            btnMyAcc.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnMyAcc.FlatStyle = FlatStyle.Flat;
            btnMyAcc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMyAcc.ForeColor = Color.White;
            btnMyAcc.Location = new Point(0, 0);
            btnMyAcc.Name = "btnMyAcc";
            btnMyAcc.Size = new Size(197, 44);
            btnMyAcc.TabIndex = 12;
            btnMyAcc.Text = "My Account";
            btnMyAcc.TextAlign = ContentAlignment.MiddleLeft;
            btnMyAcc.UseVisualStyleBackColor = false;
            btnMyAcc.Click += btnMyAcc_Click;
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
            pnlContent.Controls.Add(ucchangePassPage);
            pnlContent.Controls.Add(ucmyAccountPage);
            pnlContent.Controls.Add(ucrequestReturnPage);
            pnlContent.Controls.Add(ucmyBorrowedBooksPage);
            pnlContent.Controls.Add(ucbrowseBooksPage);
            pnlContent.Location = new Point(226, -2);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(958, 705);
            pnlContent.TabIndex = 3;
            // 
            // ucchangePassPage
            // 
            ucchangePassPage.BackColor = Color.FromArgb(245, 248, 252);
            ucchangePassPage.Location = new Point(0, 0);
            ucchangePassPage.Name = "ucchangePassPage";
            ucchangePassPage.Size = new Size(958, 705);
            ucchangePassPage.TabIndex = 4;
            // 
            // ucmyAccountPage
            // 
            ucmyAccountPage.BackColor = Color.FromArgb(245, 248, 252);
            ucmyAccountPage.Location = new Point(0, 0);
            ucmyAccountPage.Name = "ucmyAccountPage";
            ucmyAccountPage.Size = new Size(958, 705);
            ucmyAccountPage.TabIndex = 3;
            // 
            // ucrequestReturnPage
            // 
            ucrequestReturnPage.Location = new Point(0, 0);
            ucrequestReturnPage.Name = "ucrequestReturnPage";
            ucrequestReturnPage.Size = new Size(958, 705);
            ucrequestReturnPage.TabIndex = 2;
            // 
            // ucmyBorrowedBooksPage
            // 
            ucmyBorrowedBooksPage.BackColor = Color.FromArgb(245, 248, 252);
            ucmyBorrowedBooksPage.Location = new Point(0, 0);
            ucmyBorrowedBooksPage.Name = "ucmyBorrowedBooksPage";
            ucmyBorrowedBooksPage.Size = new Size(958, 705);
            ucmyBorrowedBooksPage.TabIndex = 1;
            // 
            // ucbrowseBooksPage
            // 
            ucbrowseBooksPage.BackColor = Color.FromArgb(245, 248, 252);
            ucbrowseBooksPage.Dock = DockStyle.Fill;
            ucbrowseBooksPage.Location = new Point(0, 0);
            ucbrowseBooksPage.Name = "ucbrowseBooksPage";
            ucbrowseBooksPage.Size = new Size(956, 703);
            ucbrowseBooksPage.TabIndex = 0;
            // 
            // lblUserRole
            // 
            lblUserRole.AutoSize = true;
            lblUserRole.BackColor = Color.Transparent;
            lblUserRole.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserRole.ForeColor = Color.FromArgb(214, 229, 245);
            lblUserRole.Location = new Point(67, 50);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(84, 17);
            lblUserRole.TabIndex = 1;
            lblUserRole.Text = "User/Student";
            // 
            // btnRequestReturn
            // 
            btnRequestReturn.Cursor = Cursors.Hand;
            btnRequestReturn.FlatAppearance.BorderSize = 0;
            btnRequestReturn.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnRequestReturn.FlatStyle = FlatStyle.Flat;
            btnRequestReturn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRequestReturn.ForeColor = Color.White;
            btnRequestReturn.Image = (Image)resources.GetObject("btnRequestReturn.Image");
            btnRequestReturn.ImageAlign = ContentAlignment.MiddleLeft;
            btnRequestReturn.Location = new Point(0, 190);
            btnRequestReturn.Name = "btnRequestReturn";
            btnRequestReturn.Padding = new Padding(10, 0, 0, 0);
            btnRequestReturn.Size = new Size(227, 44);
            btnRequestReturn.TabIndex = 9;
            btnRequestReturn.Text = "  Request Return";
            btnRequestReturn.TextAlign = ContentAlignment.MiddleLeft;
            btnRequestReturn.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRequestReturn.UseVisualStyleBackColor = false;
            btnRequestReturn.Click += btnRequestReturn_Click;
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
            btnSettings.Location = new Point(0, 240);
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
            // btnMyBorrowedBooks
            // 
            btnMyBorrowedBooks.Cursor = Cursors.Hand;
            btnMyBorrowedBooks.FlatAppearance.BorderSize = 0;
            btnMyBorrowedBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnMyBorrowedBooks.FlatStyle = FlatStyle.Flat;
            btnMyBorrowedBooks.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMyBorrowedBooks.ForeColor = Color.White;
            btnMyBorrowedBooks.Image = (Image)resources.GetObject("btnMyBorrowedBooks.Image");
            btnMyBorrowedBooks.ImageAlign = ContentAlignment.MiddleLeft;
            btnMyBorrowedBooks.Location = new Point(0, 145);
            btnMyBorrowedBooks.Name = "btnMyBorrowedBooks";
            btnMyBorrowedBooks.Padding = new Padding(10, 0, 0, 0);
            btnMyBorrowedBooks.Size = new Size(227, 44);
            btnMyBorrowedBooks.TabIndex = 3;
            btnMyBorrowedBooks.Text = "  My Borrowed Books";
            btnMyBorrowedBooks.TextAlign = ContentAlignment.MiddleLeft;
            btnMyBorrowedBooks.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMyBorrowedBooks.UseVisualStyleBackColor = false;
            btnMyBorrowedBooks.Click += btnMyBorrowedBooks_Click;
            // 
            // btnBrowseBooks
            // 
            btnBrowseBooks.Cursor = Cursors.Hand;
            btnBrowseBooks.FlatAppearance.BorderSize = 0;
            btnBrowseBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 87, 131);
            btnBrowseBooks.FlatStyle = FlatStyle.Flat;
            btnBrowseBooks.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowseBooks.ForeColor = Color.White;
            btnBrowseBooks.Image = (Image)resources.GetObject("btnBrowseBooks.Image");
            btnBrowseBooks.ImageAlign = ContentAlignment.MiddleLeft;
            btnBrowseBooks.Location = new Point(0, 100);
            btnBrowseBooks.Name = "btnBrowseBooks";
            btnBrowseBooks.Padding = new Padding(10, 0, 0, 0);
            btnBrowseBooks.Size = new Size(227, 44);
            btnBrowseBooks.TabIndex = 1;
            btnBrowseBooks.Text = "  Browse Books";
            btnBrowseBooks.TextAlign = ContentAlignment.MiddleLeft;
            btnBrowseBooks.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBrowseBooks.UseVisualStyleBackColor = false;
            btnBrowseBooks.Click += btnBrowseBooks_Click;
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
            pnl_LeftSideBar.Controls.Add(btnRequestReturn);
            pnl_LeftSideBar.Controls.Add(btnSettings);
            pnl_LeftSideBar.Controls.Add(btnLogOut);
            pnl_LeftSideBar.Controls.Add(btnMyBorrowedBooks);
            pnl_LeftSideBar.Controls.Add(btnBrowseBooks);
            pnl_LeftSideBar.Controls.Add(pnlHeaderContiner);
            pnl_LeftSideBar.Location = new Point(0, -2);
            pnl_LeftSideBar.Name = "pnl_LeftSideBar";
            pnl_LeftSideBar.Size = new Size(227, 705);
            pnl_LeftSideBar.TabIndex = 2;
            // 
            // UserMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1184, 701);
            Controls.Add(pnlContent);
            Controls.Add(pnl_LeftSideBar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "UserMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlSettingsSubmenu.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlHeaderContiner.ResumeLayout(false);
            pnlHeaderContiner.PerformLayout();
            pnl_LeftSideBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel pnlSettingsSubmenu;
        private Button btnChangePass;
        private Button btnMyAcc;
        private Label lblSystemName;
        private Panel pnlContent;
        private Label lblUserRole;
        private Button btnRequestReturn;
        private Button btnSettings;
        private Button btnLogOut;
        private Button btnMyBorrowedBooks;
        private Button btnBrowseBooks;
        private Panel pnlHeaderContiner;
        private Panel pnl_LeftSideBar;
        private BrowseBooksPage ucbrowseBooksPage;
        private RequestReturnPage ucrequestReturnPage;
        private MyBorrowedBooksPage ucmyBorrowedBooksPage;
        private SuperAdmin_Form.SA_Pages.UserControls.ChangePassPage ucchangePassPage;
        private MyAccountPage ucmyAccountPage;
    }
}