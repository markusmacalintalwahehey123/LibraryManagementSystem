namespace LibraryManagementSystem.User
{
    partial class MyAccountPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyAccountPage));
            pnlProfile = new Panel();
            lblAccountStatus = new Label();
            lblAccountRole = new Label();
            lblFullName = new Label();
            picProfile = new PictureBox();
            pnlAccountInfo = new Panel();
            lblUsernameValue = new Label();
            lblUsernameTitle = new Label();
            pnlDivider = new Panel();
            lblStudentIDValue = new Label();
            lblStudentIDTitle = new Label();
            lblAccountInfo = new Label();
            pnlHeadermyAcc = new Panel();
            lblSubtitle = new Label();
            lblMyacc = new Label();
            pnlProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).BeginInit();
            pnlAccountInfo.SuspendLayout();
            pnlHeadermyAcc.SuspendLayout();
            SuspendLayout();
            // 
            // pnlProfile
            // 
            pnlProfile.BackColor = Color.White;
            pnlProfile.BorderStyle = BorderStyle.FixedSingle;
            pnlProfile.Controls.Add(lblAccountStatus);
            pnlProfile.Controls.Add(lblAccountRole);
            pnlProfile.Controls.Add(lblFullName);
            pnlProfile.Controls.Add(picProfile);
            pnlProfile.Location = new Point(30, 105);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(898, 150);
            pnlProfile.TabIndex = 0;
            // 
            // lblAccountStatus
            // 
            lblAccountStatus.AutoSize = true;
            lblAccountStatus.BackColor = Color.FromArgb(232, 246, 236);
            lblAccountStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccountStatus.ForeColor = Color.FromArgb(36, 107, 64);
            lblAccountStatus.Location = new Point(758, 58);
            lblAccountStatus.Name = "lblAccountStatus";
            lblAccountStatus.Size = new Size(46, 17);
            lblAccountStatus.TabIndex = 3;
            lblAccountStatus.Text = "Active";
            lblAccountStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAccountRole
            // 
            lblAccountRole.AutoSize = true;
            lblAccountRole.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAccountRole.ForeColor = Color.FromArgb(100, 116, 139);
            lblAccountRole.Location = new Point(145, 82);
            lblAccountRole.Name = "lblAccountRole";
            lblAccountRole.Size = new Size(103, 20);
            lblAccountRole.TabIndex = 2;
            lblAccountRole.Text = "User / Student";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.BackColor = Color.Transparent;
            lblFullName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.FromArgb(21, 62, 103);
            lblFullName.Location = new Point(145, 45);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(185, 32);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Juan Dela Cruz";
            // 
            // picProfile
            // 
            picProfile.ErrorImage = null;
            picProfile.Image = (Image)resources.GetObject("picProfile.Image");
            picProfile.Location = new Point(25, 25);
            picProfile.Name = "picProfile";
            picProfile.Size = new Size(100, 100);
            picProfile.SizeMode = PictureBoxSizeMode.Zoom;
            picProfile.TabIndex = 0;
            picProfile.TabStop = false;
            // 
            // pnlAccountInfo
            // 
            pnlAccountInfo.BackColor = Color.White;
            pnlAccountInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlAccountInfo.Controls.Add(lblUsernameValue);
            pnlAccountInfo.Controls.Add(lblUsernameTitle);
            pnlAccountInfo.Controls.Add(pnlDivider);
            pnlAccountInfo.Controls.Add(lblStudentIDValue);
            pnlAccountInfo.Controls.Add(lblStudentIDTitle);
            pnlAccountInfo.Controls.Add(lblAccountInfo);
            pnlAccountInfo.Location = new Point(30, 275);
            pnlAccountInfo.Name = "pnlAccountInfo";
            pnlAccountInfo.Size = new Size(898, 250);
            pnlAccountInfo.TabIndex = 1;
            // 
            // lblUsernameValue
            // 
            lblUsernameValue.AutoSize = true;
            lblUsernameValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsernameValue.ForeColor = Color.FromArgb(21, 62, 103);
            lblUsernameValue.Location = new Point(25, 182);
            lblUsernameValue.Name = "lblUsernameValue";
            lblUsernameValue.Size = new Size(113, 21);
            lblUsernameValue.TabIndex = 5;
            lblUsernameValue.Text = "juan.delacruz";
            // 
            // lblUsernameTitle
            // 
            lblUsernameTitle.AutoSize = true;
            lblUsernameTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsernameTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblUsernameTitle.Location = new Point(25, 155);
            lblUsernameTitle.Name = "lblUsernameTitle";
            lblUsernameTitle.Size = new Size(67, 17);
            lblUsernameTitle.TabIndex = 4;
            lblUsernameTitle.Text = "Username";
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(226, 232, 240);
            pnlDivider.Location = new Point(25, 132);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(848, 1);
            pnlDivider.TabIndex = 3;
            // 
            // lblStudentIDValue
            // 
            lblStudentIDValue.AutoSize = true;
            lblStudentIDValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentIDValue.Location = new Point(25, 92);
            lblStudentIDValue.Name = "lblStudentIDValue";
            lblStudentIDValue.Size = new Size(97, 21);
            lblStudentIDValue.TabIndex = 2;
            lblStudentIDValue.Text = "2026-00123";
            // 
            // lblStudentIDTitle
            // 
            lblStudentIDTitle.AutoSize = true;
            lblStudentIDTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStudentIDTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStudentIDTitle.Location = new Point(25, 65);
            lblStudentIDTitle.Name = "lblStudentIDTitle";
            lblStudentIDTitle.Size = new Size(68, 17);
            lblStudentIDTitle.TabIndex = 1;
            lblStudentIDTitle.Text = "Student ID";
            // 
            // lblAccountInfo
            // 
            lblAccountInfo.AutoSize = true;
            lblAccountInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccountInfo.ForeColor = Color.FromArgb(21, 62, 103);
            lblAccountInfo.Location = new Point(20, 15);
            lblAccountInfo.Name = "lblAccountInfo";
            lblAccountInfo.Size = new Size(169, 21);
            lblAccountInfo.TabIndex = 0;
            lblAccountInfo.Text = "Account Information";
            // 
            // pnlHeadermyAcc
            // 
            pnlHeadermyAcc.Controls.Add(lblSubtitle);
            pnlHeadermyAcc.Controls.Add(lblMyacc);
            pnlHeadermyAcc.Dock = DockStyle.Top;
            pnlHeadermyAcc.Location = new Point(0, 0);
            pnlHeadermyAcc.Margin = new Padding(0);
            pnlHeadermyAcc.Name = "pnlHeadermyAcc";
            pnlHeadermyAcc.Size = new Size(958, 90);
            pnlHeadermyAcc.TabIndex = 2;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(32, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(243, 17);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "\tView your personal account information.";
            // 
            // lblMyacc
            // 
            lblMyacc.AutoSize = true;
            lblMyacc.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblMyacc.ForeColor = Color.FromArgb(36, 77, 120);
            lblMyacc.Location = new Point(25, 20);
            lblMyacc.Name = "lblMyacc";
            lblMyacc.Size = new Size(152, 32);
            lblMyacc.TabIndex = 1;
            lblMyacc.Text = "My Account";
            // 
            // MyAccountPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlHeadermyAcc);
            Controls.Add(pnlAccountInfo);
            Controls.Add(pnlProfile);
            Name = "MyAccountPage";
            Size = new Size(958, 705);
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).EndInit();
            pnlAccountInfo.ResumeLayout(false);
            pnlAccountInfo.PerformLayout();
            pnlHeadermyAcc.ResumeLayout(false);
            pnlHeadermyAcc.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlProfile;
        private PictureBox picProfile;
        private Label lblAccountStatus;
        private Label lblAccountRole;
        private Label lblFullName;
        private Panel pnlAccountInfo;
        private Label lblUsernameValue;
        private Label lblUsernameTitle;
        private Panel pnlDivider;
        private Label lblStudentIDValue;
        private Label lblStudentIDTitle;
        private Label lblAccountInfo;
        private Panel pnlHeadermyAcc;
        private Label lblSubtitle;
        private Label lblMyacc;
    }
}
