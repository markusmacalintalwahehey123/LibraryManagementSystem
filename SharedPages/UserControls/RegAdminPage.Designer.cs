namespace SuperAdmin_Form.SA_Pages.UserControls
{
    partial class RegAdminPage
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
            pnlHeaderRegAdmin = new Panel();
            lblSubtitleRegAdmin = new Label();
            lblTitleRegAdmin = new Label();
            pnlAdminInfo = new Panel();
            btnRegA = new Button();
            txtCPRegAdmin = new TextBox();
            lblCPRegAdmin = new Label();
            txtPassRegAdmin = new TextBox();
            lblPassRegAdmin = new Label();
            txtUNRegAdmin = new TextBox();
            lblUNRegAdmin = new Label();
            panel1 = new Panel();
            lblAdminInfo = new Label();
            txtFNadmin = new TextBox();
            lblFNadmin = new Label();
            pnlHeaderRegAdmin.SuspendLayout();
            pnlAdminInfo.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeaderRegAdmin
            // 
            pnlHeaderRegAdmin.BackColor = Color.AliceBlue;
            pnlHeaderRegAdmin.Controls.Add(lblSubtitleRegAdmin);
            pnlHeaderRegAdmin.Controls.Add(lblTitleRegAdmin);
            pnlHeaderRegAdmin.Location = new Point(0, 0);
            pnlHeaderRegAdmin.Name = "pnlHeaderRegAdmin";
            pnlHeaderRegAdmin.Size = new Size(958, 100);
            pnlHeaderRegAdmin.TabIndex = 0;
            // 
            // lblSubtitleRegAdmin
            // 
            lblSubtitleRegAdmin.AutoSize = true;
            lblSubtitleRegAdmin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitleRegAdmin.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitleRegAdmin.Location = new Point(40, 60);
            lblSubtitleRegAdmin.Name = "lblSubtitleRegAdmin";
            lblSubtitleRegAdmin.Size = new Size(176, 17);
            lblSubtitleRegAdmin.TabIndex = 3;
            lblSubtitleRegAdmin.Text = "Create a new admin account.";
            // 
            // lblTitleRegAdmin
            // 
            lblTitleRegAdmin.AutoSize = true;
            lblTitleRegAdmin.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitleRegAdmin.ForeColor = Color.FromArgb(36, 77, 120);
            lblTitleRegAdmin.Location = new Point(35, 25);
            lblTitleRegAdmin.Name = "lblTitleRegAdmin";
            lblTitleRegAdmin.Size = new Size(190, 32);
            lblTitleRegAdmin.TabIndex = 2;
            lblTitleRegAdmin.Text = "Register Admin";
            // 
            // pnlAdminInfo
            // 
            pnlAdminInfo.BackColor = Color.White;
            pnlAdminInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlAdminInfo.Controls.Add(btnRegA);
            pnlAdminInfo.Controls.Add(txtCPRegAdmin);
            pnlAdminInfo.Controls.Add(lblCPRegAdmin);
            pnlAdminInfo.Controls.Add(txtPassRegAdmin);
            pnlAdminInfo.Controls.Add(lblPassRegAdmin);
            pnlAdminInfo.Controls.Add(txtUNRegAdmin);
            pnlAdminInfo.Controls.Add(lblUNRegAdmin);
            pnlAdminInfo.Controls.Add(panel1);
            pnlAdminInfo.Controls.Add(txtFNadmin);
            pnlAdminInfo.Controls.Add(lblFNadmin);
            pnlAdminInfo.Location = new Point(151, 145);
            pnlAdminInfo.Name = "pnlAdminInfo";
            pnlAdminInfo.Size = new Size(650, 510);
            pnlAdminInfo.TabIndex = 1;
            // 
            // btnRegA
            // 
            btnRegA.BackColor = Color.FromArgb(18, 63, 106);
            btnRegA.FlatStyle = FlatStyle.Flat;
            btnRegA.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegA.ForeColor = Color.White;
            btnRegA.Location = new Point(481, 456);
            btnRegA.Name = "btnRegA";
            btnRegA.Size = new Size(150, 40);
            btnRegA.TabIndex = 10;
            btnRegA.Text = "Register Admin";
            btnRegA.UseVisualStyleBackColor = false;
            btnRegA.Click += btnRegA_Click;
            // 
            // txtCPRegAdmin
            // 
            txtCPRegAdmin.BorderStyle = BorderStyle.FixedSingle;
            txtCPRegAdmin.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCPRegAdmin.Location = new Point(35, 369);
            txtCPRegAdmin.Name = "txtCPRegAdmin";
            txtCPRegAdmin.Size = new Size(450, 27);
            txtCPRegAdmin.TabIndex = 9;
            txtCPRegAdmin.UseSystemPasswordChar = true;
            // 
            // lblCPRegAdmin
            // 
            lblCPRegAdmin.AutoSize = true;
            lblCPRegAdmin.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCPRegAdmin.ForeColor = Color.FromArgb(12, 54, 95);
            lblCPRegAdmin.Location = new Point(35, 339);
            lblCPRegAdmin.Name = "lblCPRegAdmin";
            lblCPRegAdmin.Size = new Size(118, 17);
            lblCPRegAdmin.TabIndex = 8;
            lblCPRegAdmin.Text = "Confirm Password";
            // 
            // txtPassRegAdmin
            // 
            txtPassRegAdmin.BorderStyle = BorderStyle.FixedSingle;
            txtPassRegAdmin.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassRegAdmin.Location = new Point(35, 286);
            txtPassRegAdmin.Name = "txtPassRegAdmin";
            txtPassRegAdmin.Size = new Size(450, 27);
            txtPassRegAdmin.TabIndex = 7;
            txtPassRegAdmin.UseSystemPasswordChar = true;
            // 
            // lblPassRegAdmin
            // 
            lblPassRegAdmin.AutoSize = true;
            lblPassRegAdmin.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassRegAdmin.ForeColor = Color.FromArgb(12, 54, 95);
            lblPassRegAdmin.Location = new Point(35, 254);
            lblPassRegAdmin.Name = "lblPassRegAdmin";
            lblPassRegAdmin.Size = new Size(66, 17);
            lblPassRegAdmin.TabIndex = 6;
            lblPassRegAdmin.Text = "Password";
            // 
            // txtUNRegAdmin
            // 
            txtUNRegAdmin.BorderStyle = BorderStyle.FixedSingle;
            txtUNRegAdmin.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUNRegAdmin.Location = new Point(35, 206);
            txtUNRegAdmin.Name = "txtUNRegAdmin";
            txtUNRegAdmin.Size = new Size(450, 27);
            txtUNRegAdmin.TabIndex = 5;
            // 
            // lblUNRegAdmin
            // 
            lblUNRegAdmin.AutoSize = true;
            lblUNRegAdmin.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUNRegAdmin.ForeColor = Color.FromArgb(12, 54, 95);
            lblUNRegAdmin.Location = new Point(35, 177);
            lblUNRegAdmin.Name = "lblUNRegAdmin";
            lblUNRegAdmin.Size = new Size(69, 17);
            lblUNRegAdmin.TabIndex = 4;
            lblUNRegAdmin.Text = "Username";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 243, 253);
            panel1.Controls.Add(lblAdminInfo);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(650, 65);
            panel1.TabIndex = 3;
            // 
            // lblAdminInfo
            // 
            lblAdminInfo.AutoSize = true;
            lblAdminInfo.BackColor = Color.Transparent;
            lblAdminInfo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdminInfo.ForeColor = Color.FromArgb(12, 54, 95);
            lblAdminInfo.Location = new Point(16, 18);
            lblAdminInfo.Name = "lblAdminInfo";
            lblAdminInfo.Size = new Size(184, 25);
            lblAdminInfo.TabIndex = 0;
            lblAdminInfo.Text = "Admin Information";
            // 
            // txtFNadmin
            // 
            txtFNadmin.BorderStyle = BorderStyle.FixedSingle;
            txtFNadmin.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFNadmin.Location = new Point(35, 130);
            txtFNadmin.Name = "txtFNadmin";
            txtFNadmin.Size = new Size(450, 27);
            txtFNadmin.TabIndex = 2;
            // 
            // lblFNadmin
            // 
            lblFNadmin.AutoSize = true;
            lblFNadmin.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFNadmin.ForeColor = Color.FromArgb(12, 54, 95);
            lblFNadmin.Location = new Point(35, 100);
            lblFNadmin.Name = "lblFNadmin";
            lblFNadmin.Size = new Size(69, 17);
            lblFNadmin.TabIndex = 1;
            lblFNadmin.Text = "Full Name";
            lblFNadmin.Click += lblFN_Click;
            // 
            // RegAdminPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlAdminInfo);
            Controls.Add(pnlHeaderRegAdmin);
            Name = "RegAdminPage";
            Size = new Size(958, 705);
            pnlHeaderRegAdmin.ResumeLayout(false);
            pnlHeaderRegAdmin.PerformLayout();
            pnlAdminInfo.ResumeLayout(false);
            pnlAdminInfo.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeaderRegAdmin;
        private Label lblTitleRegAdmin;
        private Label lblSubtitleRegAdmin;
        private Panel pnlAdminInfo;
        private Label lblAdminInfo;
        private Label lblFNadmin;
        private TextBox txtFNadmin;
        private Panel panel1;
        private Label lblUNRegAdmin;
        private Button btnRegA;
        private TextBox txtCPRegAdmin;
        private Label lblCPRegAdmin;
        private TextBox txtPassRegAdmin;
        private Label lblPassRegAdmin;
        private TextBox txtUNRegAdmin;
    }
}
