namespace SuperAdmin_Form.SA_Pages.UserControls
{
    partial class RegUserPage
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
            pnlAdminInfo = new Panel();
            txtStudentID = new TextBox();
            lblStudentID = new Label();
            btnRegStud = new Button();
            txtCPRegStud = new TextBox();
            lblCPRegStud = new Label();
            txtPassRegStud = new TextBox();
            lblPassRegStud = new Label();
            txtUNRegStud = new TextBox();
            lblUNRegStud = new Label();
            panel1 = new Panel();
            lblStudInfo = new Label();
            txtFNstud = new TextBox();
            lblFNstud = new Label();
            pnlHeaderRegAdmin = new Panel();
            lblSubtitleRegStud = new Label();
            lblTitleRegStud = new Label();
            pnlAdminInfo.SuspendLayout();
            panel1.SuspendLayout();
            pnlHeaderRegAdmin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlAdminInfo
            // 
            pnlAdminInfo.BackColor = Color.White;
            pnlAdminInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlAdminInfo.Controls.Add(txtStudentID);
            pnlAdminInfo.Controls.Add(lblStudentID);
            pnlAdminInfo.Controls.Add(btnRegStud);
            pnlAdminInfo.Controls.Add(txtCPRegStud);
            pnlAdminInfo.Controls.Add(lblCPRegStud);
            pnlAdminInfo.Controls.Add(txtPassRegStud);
            pnlAdminInfo.Controls.Add(lblPassRegStud);
            pnlAdminInfo.Controls.Add(txtUNRegStud);
            pnlAdminInfo.Controls.Add(lblUNRegStud);
            pnlAdminInfo.Controls.Add(panel1);
            pnlAdminInfo.Controls.Add(txtFNstud);
            pnlAdminInfo.Controls.Add(lblFNstud);
            pnlAdminInfo.Location = new Point(151, 145);
            pnlAdminInfo.Name = "pnlAdminInfo";
            pnlAdminInfo.Size = new Size(650, 510);
            pnlAdminInfo.TabIndex = 2;
            // 
            // txtStudentID
            // 
            txtStudentID.BorderStyle = BorderStyle.FixedSingle;
            txtStudentID.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentID.Location = new Point(35, 103);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(450, 27);
            txtStudentID.TabIndex = 12;
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentID.ForeColor = Color.FromArgb(12, 54, 95);
            lblStudentID.Location = new Point(38, 76);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(73, 17);
            lblStudentID.TabIndex = 11;
            lblStudentID.Text = "Student ID";
            // 
            // btnRegStud
            // 
            btnRegStud.BackColor = Color.FromArgb(18, 63, 106);
            btnRegStud.FlatStyle = FlatStyle.Flat;
            btnRegStud.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegStud.ForeColor = Color.White;
            btnRegStud.Location = new Point(481, 456);
            btnRegStud.Name = "btnRegStud";
            btnRegStud.Size = new Size(150, 40);
            btnRegStud.TabIndex = 10;
            btnRegStud.Text = "Register Student";
            btnRegStud.UseVisualStyleBackColor = false;
            btnRegStud.Click += btnRegStud_Click;
            // 
            // txtCPRegStud
            // 
            txtCPRegStud.BorderStyle = BorderStyle.FixedSingle;
            txtCPRegStud.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCPRegStud.Location = new Point(35, 379);
            txtCPRegStud.Name = "txtCPRegStud";
            txtCPRegStud.Size = new Size(450, 27);
            txtCPRegStud.TabIndex = 9;
            txtCPRegStud.UseSystemPasswordChar = true;
            // 
            // lblCPRegStud
            // 
            lblCPRegStud.AutoSize = true;
            lblCPRegStud.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCPRegStud.ForeColor = Color.FromArgb(12, 54, 95);
            lblCPRegStud.Location = new Point(38, 352);
            lblCPRegStud.Name = "lblCPRegStud";
            lblCPRegStud.Size = new Size(118, 17);
            lblCPRegStud.TabIndex = 8;
            lblCPRegStud.Text = "Confirm Password";
            // 
            // txtPassRegStud
            // 
            txtPassRegStud.BorderStyle = BorderStyle.FixedSingle;
            txtPassRegStud.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassRegStud.Location = new Point(35, 310);
            txtPassRegStud.Name = "txtPassRegStud";
            txtPassRegStud.Size = new Size(450, 27);
            txtPassRegStud.TabIndex = 7;
            txtPassRegStud.UseSystemPasswordChar = true;
            // 
            // lblPassRegStud
            // 
            lblPassRegStud.AutoSize = true;
            lblPassRegStud.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassRegStud.ForeColor = Color.FromArgb(12, 54, 95);
            lblPassRegStud.Location = new Point(38, 283);
            lblPassRegStud.Name = "lblPassRegStud";
            lblPassRegStud.Size = new Size(66, 17);
            lblPassRegStud.TabIndex = 6;
            lblPassRegStud.Text = "Password";
            // 
            // txtUNRegStud
            // 
            txtUNRegStud.BorderStyle = BorderStyle.FixedSingle;
            txtUNRegStud.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUNRegStud.Location = new Point(35, 241);
            txtUNRegStud.Name = "txtUNRegStud";
            txtUNRegStud.Size = new Size(450, 27);
            txtUNRegStud.TabIndex = 5;
            // 
            // lblUNRegStud
            // 
            lblUNRegStud.AutoSize = true;
            lblUNRegStud.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUNRegStud.ForeColor = Color.FromArgb(12, 54, 95);
            lblUNRegStud.Location = new Point(38, 214);
            lblUNRegStud.Name = "lblUNRegStud";
            lblUNRegStud.Size = new Size(69, 17);
            lblUNRegStud.TabIndex = 4;
            lblUNRegStud.Text = "Username";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 243, 253);
            panel1.Controls.Add(lblStudInfo);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(650, 65);
            panel1.TabIndex = 3;
            // 
            // lblStudInfo
            // 
            lblStudInfo.AutoSize = true;
            lblStudInfo.BackColor = Color.Transparent;
            lblStudInfo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudInfo.ForeColor = Color.FromArgb(12, 54, 95);
            lblStudInfo.Location = new Point(16, 18);
            lblStudInfo.Name = "lblStudInfo";
            lblStudInfo.Size = new Size(196, 25);
            lblStudInfo.TabIndex = 0;
            lblStudInfo.Text = "Student Information";
            // 
            // txtFNstud
            // 
            txtFNstud.BorderStyle = BorderStyle.FixedSingle;
            txtFNstud.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFNstud.Location = new Point(35, 172);
            txtFNstud.Name = "txtFNstud";
            txtFNstud.Size = new Size(450, 27);
            txtFNstud.TabIndex = 2;
            // 
            // lblFNstud
            // 
            lblFNstud.AutoSize = true;
            lblFNstud.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFNstud.ForeColor = Color.FromArgb(12, 54, 95);
            lblFNstud.Location = new Point(38, 145);
            lblFNstud.Name = "lblFNstud";
            lblFNstud.Size = new Size(69, 17);
            lblFNstud.TabIndex = 1;
            lblFNstud.Text = "Full Name";
            // 
            // pnlHeaderRegAdmin
            // 
            pnlHeaderRegAdmin.BackColor = Color.AliceBlue;
            pnlHeaderRegAdmin.Controls.Add(lblSubtitleRegStud);
            pnlHeaderRegAdmin.Controls.Add(lblTitleRegStud);
            pnlHeaderRegAdmin.Location = new Point(0, 0);
            pnlHeaderRegAdmin.Name = "pnlHeaderRegAdmin";
            pnlHeaderRegAdmin.Size = new Size(958, 100);
            pnlHeaderRegAdmin.TabIndex = 3;
            // 
            // lblSubtitleRegStud
            // 
            lblSubtitleRegStud.AutoSize = true;
            lblSubtitleRegStud.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitleRegStud.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitleRegStud.Location = new Point(40, 60);
            lblSubtitleRegStud.Name = "lblSubtitleRegStud";
            lblSubtitleRegStud.Size = new Size(183, 17);
            lblSubtitleRegStud.TabIndex = 3;
            lblSubtitleRegStud.Text = "Create a new student account.";
            // 
            // lblTitleRegStud
            // 
            lblTitleRegStud.AutoSize = true;
            lblTitleRegStud.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitleRegStud.ForeColor = Color.FromArgb(36, 77, 120);
            lblTitleRegStud.Location = new Point(35, 25);
            lblTitleRegStud.Name = "lblTitleRegStud";
            lblTitleRegStud.Size = new Size(202, 32);
            lblTitleRegStud.TabIndex = 2;
            lblTitleRegStud.Text = "Register Student";
            // 
            // RegUserPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlHeaderRegAdmin);
            Controls.Add(pnlAdminInfo);
            Name = "RegUserPage";
            Size = new Size(958, 705);
            pnlAdminInfo.ResumeLayout(false);
            pnlAdminInfo.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlHeaderRegAdmin.ResumeLayout(false);
            pnlHeaderRegAdmin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlAdminInfo;
        private Button btnRegStud;
        private TextBox txtCPRegStud;
        private Label lblCPRegStud;
        private TextBox txtPassRegStud;
        private Label lblPassRegStud;
        private TextBox txtUNRegStud;
        private Label lblUNRegStud;
        private Panel panel1;
        private Label lblStudInfo;
        private TextBox txtFNstud;
        private Label lblFNstud;
        private Panel pnlHeaderRegAdmin;
        private Label lblSubtitleRegStud;
        private Label lblTitleRegStud;
        private Label lblStudentID;
        private TextBox txtStudentID;
    }
}
