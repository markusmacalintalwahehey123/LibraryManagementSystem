
namespace LogIn_Form
{
    partial class LogIn_Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn_Form));
            pnl_left = new Panel();
            label1 = new Label();
            lblTagline = new Label();
            pictureBox1 = new PictureBox();
            logo_left = new PictureBox();
            lblMgt = new Label();
            lblBookBorrowing = new Label();
            lbl_libriary = new Label();
            pnl_right = new Panel();
            pnl_password = new Panel();
            pictureBox2 = new PictureBox();
            txtPassword = new TextBox();
            pnl_user = new Panel();
            logo_user = new PictureBox();
            txtUsername = new TextBox();
            btn_Login = new Button();
            lblPassword = new Label();
            lblUsername = new Label();
            lbl_Intruction = new Label();
            lblWelcome = new Label();
            pnl_left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logo_left).BeginInit();
            pnl_right.SuspendLayout();
            pnl_password.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnl_user.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logo_user).BeginInit();
            SuspendLayout();
            // 
            // pnl_left
            // 
            pnl_left.BackColor = Color.FromArgb(18, 59, 100);
            pnl_left.Controls.Add(label1);
            pnl_left.Controls.Add(lblTagline);
            pnl_left.Controls.Add(pictureBox1);
            pnl_left.Controls.Add(logo_left);
            pnl_left.Controls.Add(lblMgt);
            pnl_left.Controls.Add(lblBookBorrowing);
            pnl_left.Controls.Add(lbl_libriary);
            pnl_left.Location = new Point(0, 0);
            pnl_left.Name = "pnl_left";
            pnl_left.Size = new Size(400, 703);
            pnl_left.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(157, 425);
            label1.Name = "label1";
            label1.Size = new Size(84, 17);
            label1.TabIndex = 6;
            label1.Text = "and learning.";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.BackColor = Color.Transparent;
            lblTagline.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTagline.ForeColor = Color.White;
            lblTagline.Location = new Point(114, 408);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(173, 17);
            lblTagline.TabIndex = 5;
            lblTagline.Text = "Your gateway to knowledge ";
            lblTagline.TextAlign = ContentAlignment.TopCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(80, 377);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(249, 28);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // logo_left
            // 
            logo_left.BackColor = Color.Transparent;
            logo_left.Image = (Image)resources.GetObject("logo_left.Image");
            logo_left.Location = new Point(99, 104);
            logo_left.Name = "logo_left";
            logo_left.Size = new Size(197, 162);
            logo_left.SizeMode = PictureBoxSizeMode.Zoom;
            logo_left.TabIndex = 3;
            logo_left.TabStop = false;
            // 
            // lblMgt
            // 
            lblMgt.AutoSize = true;
            lblMgt.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMgt.ForeColor = Color.White;
            lblMgt.Location = new Point(89, 349);
            lblMgt.Name = "lblMgt";
            lblMgt.Size = new Size(227, 25);
            lblMgt.TabIndex = 2;
            lblMgt.Text = "MANAGEMENT SYSTEM";
            // 
            // lblBookBorrowing
            // 
            lblBookBorrowing.AutoSize = true;
            lblBookBorrowing.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookBorrowing.ForeColor = Color.White;
            lblBookBorrowing.Location = new Point(99, 319);
            lblBookBorrowing.Name = "lblBookBorrowing";
            lblBookBorrowing.Size = new Size(217, 30);
            lblBookBorrowing.TabIndex = 1;
            lblBookBorrowing.Text = "BOOK BORROWING ";
            // 
            // lbl_libriary
            // 
            lbl_libriary.AutoSize = true;
            lbl_libriary.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_libriary.ForeColor = Color.White;
            lbl_libriary.Location = new Point(140, 269);
            lbl_libriary.Name = "lbl_libriary";
            lbl_libriary.Size = new Size(129, 50);
            lbl_libriary.TabIndex = 0;
            lbl_libriary.Text = "LIBRO";
            lbl_libriary.Click += lbl_libriary_Click;
            // 
            // pnl_right
            // 
            pnl_right.Controls.Add(pnl_password);
            pnl_right.Controls.Add(pnl_user);
            pnl_right.Controls.Add(btn_Login);
            pnl_right.Controls.Add(lblPassword);
            pnl_right.Controls.Add(lblUsername);
            pnl_right.Controls.Add(lbl_Intruction);
            pnl_right.Controls.Add(lblWelcome);
            pnl_right.Cursor = Cursors.Hand;
            pnl_right.ForeColor = Color.FromArgb(36, 77, 120);
            pnl_right.Location = new Point(400, 0);
            pnl_right.Name = "pnl_right";
            pnl_right.Size = new Size(785, 703);
            pnl_right.TabIndex = 1;
            // 
            // pnl_password
            // 
            pnl_password.BorderStyle = BorderStyle.FixedSingle;
            pnl_password.Controls.Add(pictureBox2);
            pnl_password.Controls.Add(txtPassword);
            pnl_password.Location = new Point(101, 365);
            pnl_password.Name = "pnl_password";
            pnl_password.Size = new Size(572, 40);
            pnl_password.TabIndex = 11;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(-1, -1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(38, 40);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(43, 8);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(529, 22);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // pnl_user
            // 
            pnl_user.BorderStyle = BorderStyle.FixedSingle;
            pnl_user.Controls.Add(logo_user);
            pnl_user.Controls.Add(txtUsername);
            pnl_user.Location = new Point(100, 269);
            pnl_user.Name = "pnl_user";
            pnl_user.Size = new Size(572, 40);
            pnl_user.TabIndex = 10;
            // 
            // logo_user
            // 
            logo_user.BackColor = Color.Transparent;
            logo_user.Image = (Image)resources.GetObject("logo_user.Image");
            logo_user.Location = new Point(-1, -1);
            logo_user.Name = "logo_user";
            logo_user.Size = new Size(38, 40);
            logo_user.SizeMode = PictureBoxSizeMode.Zoom;
            logo_user.TabIndex = 11;
            logo_user.TabStop = false;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(43, 8);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter your username";
            txtUsername.Size = new Size(529, 22);
            txtUsername.TabIndex = 9;
            // 
            // btn_Login
            // 
            btn_Login.BackColor = Color.FromArgb(18, 59, 100);
            btn_Login.FlatStyle = FlatStyle.Flat;
            btn_Login.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_Login.ForeColor = Color.White;
            btn_Login.Location = new Point(100, 443);
            btn_Login.Name = "btn_Login";
            btn_Login.Size = new Size(572, 50);
            btn_Login.TabIndex = 8;
            btn_Login.Text = "LOG IN";
            btn_Login.UseVisualStyleBackColor = false;
            btn_Login.Click += btn_Login_Click;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(96, 329);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(76, 20);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(36, 77, 120);
            lblUsername.Location = new Point(96, 228);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(80, 20);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "Username";
            // 
            // lbl_Intruction
            // 
            lbl_Intruction.AutoSize = true;
            lbl_Intruction.Font = new Font("Segoe UI", 10.5F);
            lbl_Intruction.ForeColor = Color.FromArgb(100, 116, 139);
            lbl_Intruction.Location = new Point(100, 165);
            lbl_Intruction.Name = "lbl_Intruction";
            lbl_Intruction.Size = new Size(329, 19);
            lbl_Intruction.TabIndex = 2;
            lbl_Intruction.Text = "Log in to access the Library Book Borrowing System.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(36, 77, 120);
            lblWelcome.Location = new Point(90, 104);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(215, 50);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "WELCOME!";
            // 
            // LogIn_Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1184, 701);
            Controls.Add(pnl_right);
            Controls.Add(pnl_left);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LogIn_Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Log In ";
            pnl_left.ResumeLayout(false);
            pnl_left.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)logo_left).EndInit();
            pnl_right.ResumeLayout(false);
            pnl_right.PerformLayout();
            pnl_password.ResumeLayout(false);
            pnl_password.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnl_user.ResumeLayout(false);
            pnl_user.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logo_user).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_left;
        private Label lbl_libriary;
        private Label lblBookBorrowing;
        private Label lblMgt;
        private PictureBox logo_left;
        private PictureBox pictureBox1;
        private Label lblTagline;
        private Label label1;
        private Panel pnl_right;
        private Label lbl_Intruction;
        private Label lblWelcome;
        private Label lblUsername;
        private Label lblPassword;
        private Button btn_Login;
        private TextBox txtUsername;
        private Panel pnl_user;
        private PictureBox logo_user;
        private Panel pnl_password;
        private PictureBox pictureBox2;
        private TextBox txtPassword;
    }
}
