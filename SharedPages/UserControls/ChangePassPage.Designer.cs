namespace SuperAdmin_Form.SA_Pages.UserControls
{
    partial class ChangePassPage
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
            pnlHeaderChangePass = new Panel();
            lblSubtitleChangePass = new Label();
            lblTitleChangePass = new Label();
            pnlChangePassInfo = new Panel();
            btnSaveChanges = new Button();
            txtConfirmPas = new TextBox();
            lblConfirmPass = new Label();
            txtNewPass = new TextBox();
            lblNewPass = new Label();
            txtCurrentPass = new TextBox();
            lblCurrentPass = new Label();
            panel1 = new Panel();
            lblChangePass = new Label();
            pnlHeaderChangePass.SuspendLayout();
            pnlChangePassInfo.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeaderChangePass
            // 
            pnlHeaderChangePass.BackColor = Color.AliceBlue;
            pnlHeaderChangePass.Controls.Add(lblSubtitleChangePass);
            pnlHeaderChangePass.Controls.Add(lblTitleChangePass);
            pnlHeaderChangePass.Location = new Point(0, 0);
            pnlHeaderChangePass.Name = "pnlHeaderChangePass";
            pnlHeaderChangePass.Size = new Size(958, 100);
            pnlHeaderChangePass.TabIndex = 4;
            // 
            // lblSubtitleChangePass
            // 
            lblSubtitleChangePass.AutoSize = true;
            lblSubtitleChangePass.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitleChangePass.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitleChangePass.Location = new Point(40, 60);
            lblSubtitleChangePass.Name = "lblSubtitleChangePass";
            lblSubtitleChangePass.Size = new Size(314, 17);
            lblSubtitleChangePass.TabIndex = 3;
            lblSubtitleChangePass.Text = "Update your password to keep your account secure.";
            // 
            // lblTitleChangePass
            // 
            lblTitleChangePass.AutoSize = true;
            lblTitleChangePass.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitleChangePass.ForeColor = Color.FromArgb(36, 77, 120);
            lblTitleChangePass.Location = new Point(35, 25);
            lblTitleChangePass.Name = "lblTitleChangePass";
            lblTitleChangePass.Size = new Size(214, 32);
            lblTitleChangePass.TabIndex = 2;
            lblTitleChangePass.Text = "Change Password";
            // 
            // pnlChangePassInfo
            // 
            pnlChangePassInfo.BackColor = Color.White;
            pnlChangePassInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlChangePassInfo.Controls.Add(btnSaveChanges);
            pnlChangePassInfo.Controls.Add(txtConfirmPas);
            pnlChangePassInfo.Controls.Add(lblConfirmPass);
            pnlChangePassInfo.Controls.Add(txtNewPass);
            pnlChangePassInfo.Controls.Add(lblNewPass);
            pnlChangePassInfo.Controls.Add(txtCurrentPass);
            pnlChangePassInfo.Controls.Add(lblCurrentPass);
            pnlChangePassInfo.Controls.Add(panel1);
            pnlChangePassInfo.Location = new Point(151, 145);
            pnlChangePassInfo.Name = "pnlChangePassInfo";
            pnlChangePassInfo.Size = new Size(650, 510);
            pnlChangePassInfo.TabIndex = 5;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.BackColor = Color.FromArgb(18, 63, 106);
            btnSaveChanges.FlatStyle = FlatStyle.Flat;
            btnSaveChanges.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(481, 456);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(150, 40);
            btnSaveChanges.TabIndex = 11;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.UseVisualStyleBackColor = false;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // txtConfirmPas
            // 
            txtConfirmPas.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPas.Location = new Point(35, 286);
            txtConfirmPas.Name = "txtConfirmPas";
            txtConfirmPas.Size = new Size(450, 23);
            txtConfirmPas.TabIndex = 10;
            txtConfirmPas.UseSystemPasswordChar = true;
            // 
            // lblConfirmPass
            // 
            lblConfirmPass.AutoSize = true;
            lblConfirmPass.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPass.ForeColor = Color.FromArgb(12, 54, 95);
            lblConfirmPass.Location = new Point(35, 254);
            lblConfirmPass.Name = "lblConfirmPass";
            lblConfirmPass.Size = new Size(118, 17);
            lblConfirmPass.TabIndex = 9;
            lblConfirmPass.Text = "Confirm Password";
            // 
            // txtNewPass
            // 
            txtNewPass.BorderStyle = BorderStyle.FixedSingle;
            txtNewPass.Location = new Point(35, 206);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(450, 23);
            txtNewPass.TabIndex = 8;
            txtNewPass.UseSystemPasswordChar = true;
            // 
            // lblNewPass
            // 
            lblNewPass.AutoSize = true;
            lblNewPass.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNewPass.ForeColor = Color.FromArgb(12, 54, 95);
            lblNewPass.Location = new Point(35, 177);
            lblNewPass.Name = "lblNewPass";
            lblNewPass.Size = new Size(97, 17);
            lblNewPass.TabIndex = 7;
            lblNewPass.Text = "New Password";
            // 
            // txtCurrentPass
            // 
            txtCurrentPass.BorderStyle = BorderStyle.FixedSingle;
            txtCurrentPass.Location = new Point(35, 130);
            txtCurrentPass.Name = "txtCurrentPass";
            txtCurrentPass.Size = new Size(450, 23);
            txtCurrentPass.TabIndex = 6;
            txtCurrentPass.UseSystemPasswordChar = true;
            // 
            // lblCurrentPass
            // 
            lblCurrentPass.AutoSize = true;
            lblCurrentPass.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentPass.ForeColor = Color.FromArgb(12, 54, 95);
            lblCurrentPass.Location = new Point(35, 100);
            lblCurrentPass.Name = "lblCurrentPass";
            lblCurrentPass.Size = new Size(116, 17);
            lblCurrentPass.TabIndex = 5;
            lblCurrentPass.Text = "Current Password";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(234, 243, 253);
            panel1.Controls.Add(lblChangePass);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(650, 65);
            panel1.TabIndex = 4;
            // 
            // lblChangePass
            // 
            lblChangePass.AutoSize = true;
            lblChangePass.BackColor = Color.Transparent;
            lblChangePass.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChangePass.ForeColor = Color.FromArgb(12, 54, 95);
            lblChangePass.Location = new Point(16, 18);
            lblChangePass.Name = "lblChangePass";
            lblChangePass.Size = new Size(169, 25);
            lblChangePass.TabIndex = 0;
            lblChangePass.Text = "Change Password";
            // 
            // ChangePassPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlChangePassInfo);
            Controls.Add(pnlHeaderChangePass);
            Name = "ChangePassPage";
            Size = new Size(958, 705);
            pnlHeaderChangePass.ResumeLayout(false);
            pnlHeaderChangePass.PerformLayout();
            pnlChangePassInfo.ResumeLayout(false);
            pnlChangePassInfo.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeaderChangePass;
        private Label lblSubtitleChangePass;
        private Label lblTitleChangePass;
        private Panel pnlChangePassInfo;
        private Panel panel1;
        private Label lblChangePass;
        private Label lblCurrentPass;
        private TextBox txtCurrentPass;
        private Label lblNewPass;
        private TextBox txtNewPass;
        private Label lblConfirmPass;
        private TextBox txtConfirmPas;
        private Button btnSaveChanges;
        private Button btnRegStud;
        private TextBox txtCPRegStud;
        private Label lblCPRegStud;
        private TextBox txtPassRegStud;
    }
}
