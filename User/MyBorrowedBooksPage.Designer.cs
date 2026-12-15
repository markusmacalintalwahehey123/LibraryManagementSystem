namespace LibraryManagementSystem.User
{
    partial class MyBorrowedBooksPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyBorrowedBooksPage));
            pnlHeaderBrowse = new Panel();
            lblSubtitle = new Label();
            lblMyBorrowedBooksTitle = new Label();
            pnlCurrentlyBorrowed = new Panel();
            pictureBox1 = new PictureBox();
            lblBorrowedValue = new Label();
            lblCurrentlyBorrowed = new Label();
            pnlDueSoon = new Panel();
            pictureBox2 = new PictureBox();
            lblDueSoonValue = new Label();
            lblDueSoonTitle = new Label();
            pnlOverdue = new Panel();
            pictureBox3 = new PictureBox();
            lblOverdueValue = new Label();
            lblOverdueTitle = new Label();
            pnlBorrowingRecords = new Panel();
            flpBorrowingRecords = new FlowLayoutPanel();
            ucborrowedBookCard = new BorrowedBookCard();
            lblBorrowingRecords = new Label();
            pnlHeaderBrowse.SuspendLayout();
            pnlCurrentlyBorrowed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlDueSoon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnlOverdue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            pnlBorrowingRecords.SuspendLayout();
            flpBorrowingRecords.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeaderBrowse
            // 
            pnlHeaderBrowse.Controls.Add(lblSubtitle);
            pnlHeaderBrowse.Controls.Add(lblMyBorrowedBooksTitle);
            pnlHeaderBrowse.Dock = DockStyle.Top;
            pnlHeaderBrowse.Location = new Point(0, 0);
            pnlHeaderBrowse.Margin = new Padding(0);
            pnlHeaderBrowse.Name = "pnlHeaderBrowse";
            pnlHeaderBrowse.Size = new Size(958, 84);
            pnlHeaderBrowse.TabIndex = 2;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(32, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(358, 17);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "\tView your currently borrowed books and borrowing history.";
            // 
            // lblMyBorrowedBooksTitle
            // 
            lblMyBorrowedBooksTitle.AutoSize = true;
            lblMyBorrowedBooksTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblMyBorrowedBooksTitle.ForeColor = Color.FromArgb(36, 77, 120);
            lblMyBorrowedBooksTitle.Location = new Point(25, 20);
            lblMyBorrowedBooksTitle.Name = "lblMyBorrowedBooksTitle";
            lblMyBorrowedBooksTitle.Size = new Size(245, 32);
            lblMyBorrowedBooksTitle.TabIndex = 1;
            lblMyBorrowedBooksTitle.Text = "My Borrowed Books";
            // 
            // pnlCurrentlyBorrowed
            // 
            pnlCurrentlyBorrowed.BackColor = Color.FromArgb(240, 246, 253);
            pnlCurrentlyBorrowed.BorderStyle = BorderStyle.FixedSingle;
            pnlCurrentlyBorrowed.Controls.Add(pictureBox1);
            pnlCurrentlyBorrowed.Controls.Add(lblBorrowedValue);
            pnlCurrentlyBorrowed.Controls.Add(lblCurrentlyBorrowed);
            pnlCurrentlyBorrowed.Location = new Point(30, 95);
            pnlCurrentlyBorrowed.Name = "pnlCurrentlyBorrowed";
            pnlCurrentlyBorrowed.Size = new Size(286, 80);
            pnlCurrentlyBorrowed.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lblBorrowedValue
            // 
            lblBorrowedValue.AutoSize = true;
            lblBorrowedValue.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBorrowedValue.ForeColor = Color.FromArgb(23, 63, 104);
            lblBorrowedValue.Location = new Point(72, 12);
            lblBorrowedValue.Name = "lblBorrowedValue";
            lblBorrowedValue.Size = new Size(33, 37);
            lblBorrowedValue.TabIndex = 1;
            lblBorrowedValue.Text = "0";
            // 
            // lblCurrentlyBorrowed
            // 
            lblCurrentlyBorrowed.AutoSize = true;
            lblCurrentlyBorrowed.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentlyBorrowed.ForeColor = Color.FromArgb(36, 77, 120);
            lblCurrentlyBorrowed.Location = new Point(81, 49);
            lblCurrentlyBorrowed.Name = "lblCurrentlyBorrowed";
            lblCurrentlyBorrowed.Size = new Size(118, 15);
            lblCurrentlyBorrowed.TabIndex = 0;
            lblCurrentlyBorrowed.Text = "Currently Borrowed";
            // 
            // pnlDueSoon
            // 
            pnlDueSoon.BackColor = Color.FromArgb(255, 244, 222);
            pnlDueSoon.BorderStyle = BorderStyle.FixedSingle;
            pnlDueSoon.Controls.Add(pictureBox2);
            pnlDueSoon.Controls.Add(lblDueSoonValue);
            pnlDueSoon.Controls.Add(lblDueSoonTitle);
            pnlDueSoon.Location = new Point(336, 95);
            pnlDueSoon.Name = "pnlDueSoon";
            pnlDueSoon.Size = new Size(286, 80);
            pnlDueSoon.TabIndex = 4;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(15, 15);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // lblDueSoonValue
            // 
            lblDueSoonValue.AutoSize = true;
            lblDueSoonValue.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDueSoonValue.ForeColor = Color.FromArgb(138, 90, 18);
            lblDueSoonValue.Location = new Point(72, 12);
            lblDueSoonValue.Name = "lblDueSoonValue";
            lblDueSoonValue.Size = new Size(33, 37);
            lblDueSoonValue.TabIndex = 2;
            lblDueSoonValue.Text = "0";
            lblDueSoonValue.Click += lblDueSoonValue_Click;
            // 
            // lblDueSoonTitle
            // 
            lblDueSoonTitle.AutoSize = true;
            lblDueSoonTitle.BackColor = Color.FromArgb(255, 244, 222);
            lblDueSoonTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDueSoonTitle.ForeColor = Color.FromArgb(183, 121, 31);
            lblDueSoonTitle.Location = new Point(80, 49);
            lblDueSoonTitle.Name = "lblDueSoonTitle";
            lblDueSoonTitle.Size = new Size(61, 15);
            lblDueSoonTitle.TabIndex = 1;
            lblDueSoonTitle.Text = "Due Soon";
            // 
            // pnlOverdue
            // 
            pnlOverdue.BackColor = Color.FromArgb(252, 235, 236);
            pnlOverdue.BorderStyle = BorderStyle.FixedSingle;
            pnlOverdue.Controls.Add(pictureBox3);
            pnlOverdue.Controls.Add(lblOverdueValue);
            pnlOverdue.Controls.Add(lblOverdueTitle);
            pnlOverdue.Location = new Point(643, 95);
            pnlOverdue.Name = "pnlOverdue";
            pnlOverdue.Size = new Size(286, 80);
            pnlOverdue.TabIndex = 6;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(15, 15);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(50, 50);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // lblOverdueValue
            // 
            lblOverdueValue.AutoSize = true;
            lblOverdueValue.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdueValue.ForeColor = Color.FromArgb(158, 41, 51);
            lblOverdueValue.Location = new Point(72, 12);
            lblOverdueValue.Name = "lblOverdueValue";
            lblOverdueValue.Size = new Size(33, 37);
            lblOverdueValue.TabIndex = 4;
            lblOverdueValue.Text = "0";
            // 
            // lblOverdueTitle
            // 
            lblOverdueTitle.AutoSize = true;
            lblOverdueTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverdueTitle.ForeColor = Color.FromArgb(196, 61, 72);
            lblOverdueTitle.Location = new Point(80, 49);
            lblOverdueTitle.Name = "lblOverdueTitle";
            lblOverdueTitle.Size = new Size(56, 15);
            lblOverdueTitle.TabIndex = 3;
            lblOverdueTitle.Text = "Overdue";
            // 
            // pnlBorrowingRecords
            // 
            pnlBorrowingRecords.BackColor = Color.White;
            pnlBorrowingRecords.BorderStyle = BorderStyle.FixedSingle;
            pnlBorrowingRecords.Controls.Add(flpBorrowingRecords);
            pnlBorrowingRecords.Controls.Add(lblBorrowingRecords);
            pnlBorrowingRecords.Location = new Point(30, 195);
            pnlBorrowingRecords.Name = "pnlBorrowingRecords";
            pnlBorrowingRecords.Size = new Size(898, 480);
            pnlBorrowingRecords.TabIndex = 7;
            // 
            // flpBorrowingRecords
            // 
            flpBorrowingRecords.AutoScroll = true;
            flpBorrowingRecords.BackColor = Color.White;
            flpBorrowingRecords.Controls.Add(ucborrowedBookCard);
            flpBorrowingRecords.FlowDirection = FlowDirection.TopDown;
            flpBorrowingRecords.Location = new Point(15, 45);
            flpBorrowingRecords.Name = "flpBorrowingRecords";
            flpBorrowingRecords.Size = new Size(866, 420);
            flpBorrowingRecords.TabIndex = 1;
            flpBorrowingRecords.WrapContents = false;
            // 
            // ucborrowedBookCard
            // 
            ucborrowedBookCard.BackColor = Color.FromArgb(245, 248, 252);
            ucborrowedBookCard.BorderStyle = BorderStyle.FixedSingle;
            ucborrowedBookCard.Location = new Point(0, 0);
            ucborrowedBookCard.Margin = new Padding(0, 0, 0, 10);
            ucborrowedBookCard.Name = "ucborrowedBookCard";
            ucborrowedBookCard.Size = new Size(866, 88);
            ucborrowedBookCard.TabIndex = 0;
            // 
            // lblBorrowingRecords
            // 
            lblBorrowingRecords.AutoSize = true;
            lblBorrowingRecords.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBorrowingRecords.ForeColor = Color.FromArgb(21, 62, 103);
            lblBorrowingRecords.Location = new Point(15, 12);
            lblBorrowingRecords.Name = "lblBorrowingRecords";
            lblBorrowingRecords.Size = new Size(154, 21);
            lblBorrowingRecords.TabIndex = 0;
            lblBorrowingRecords.Text = "Borrowing Records";
            // 
            // MyBorrowedBooksPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlBorrowingRecords);
            Controls.Add(pnlDueSoon);
            Controls.Add(pnlCurrentlyBorrowed);
            Controls.Add(pnlOverdue);
            Controls.Add(pnlHeaderBrowse);
            Name = "MyBorrowedBooksPage";
            Size = new Size(958, 705);
            pnlHeaderBrowse.ResumeLayout(false);
            pnlHeaderBrowse.PerformLayout();
            pnlCurrentlyBorrowed.ResumeLayout(false);
            pnlCurrentlyBorrowed.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlDueSoon.ResumeLayout(false);
            pnlDueSoon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnlOverdue.ResumeLayout(false);
            pnlOverdue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            pnlBorrowingRecords.ResumeLayout(false);
            pnlBorrowingRecords.PerformLayout();
            flpBorrowingRecords.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeaderBrowse;
        private Label lblSubtitle;
        private Label lblMyBorrowedBooksTitle;
        private Panel pnlCurrentlyBorrowed;
        private Label lblBorrowedValue;
        private Label lblCurrentlyBorrowed;
        private Panel pnlDueSoon;
        private Label lblDueSoonValue;
        private Label lblDueSoonTitle;
        private Panel pnlOverdue;
        private Label lblOverdueValue;
        private Label lblOverdueTitle;
        private Panel pnlBorrowingRecords;
        private FlowLayoutPanel flpBorrowingRecords;
        private Label lblBorrowingRecords;
        private BorrowedBookCard ucborrowedBookCard;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
    }
}
