namespace LibraryManagementSystem.User
{
    partial class RequestReturnPage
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
            pnlHeaderReturn = new Panel();
            lblSubtitle = new Label();
            lblRequestReturnTitle = new Label();
            pnlReturnRequest = new Panel();
            lblReturnReminder = new Label();
            btnSubmitReturn = new Button();
            cmbBorrowedBook = new ComboBox();
            lblSelectBook = new Label();
            pnlSubmittedRequests = new Panel();
            dgvReturnRequests = new DataGridView();
            lblSubmittedRequests = new Label();
            colRequestID = new DataGridViewTextBoxColumn();
            colBookTitle = new DataGridViewTextBoxColumn();
            colRequestDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlHeaderReturn.SuspendLayout();
            pnlReturnRequest.SuspendLayout();
            pnlSubmittedRequests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReturnRequests).BeginInit();
            SuspendLayout();
            // 
            // pnlHeaderReturn
            // 
            pnlHeaderReturn.BackColor = Color.FromArgb(245, 248, 252);
            pnlHeaderReturn.Controls.Add(lblSubtitle);
            pnlHeaderReturn.Controls.Add(lblRequestReturnTitle);
            pnlHeaderReturn.Dock = DockStyle.Top;
            pnlHeaderReturn.Location = new Point(0, 0);
            pnlHeaderReturn.Margin = new Padding(0);
            pnlHeaderReturn.Name = "pnlHeaderReturn";
            pnlHeaderReturn.Size = new Size(958, 95);
            pnlHeaderReturn.TabIndex = 2;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(32, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(319, 17);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "\t\tSelect a borrowed book and submit a return request.";
            // 
            // lblRequestReturnTitle
            // 
            lblRequestReturnTitle.AutoSize = true;
            lblRequestReturnTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRequestReturnTitle.ForeColor = Color.FromArgb(36, 77, 120);
            lblRequestReturnTitle.Location = new Point(25, 20);
            lblRequestReturnTitle.Name = "lblRequestReturnTitle";
            lblRequestReturnTitle.Size = new Size(176, 32);
            lblRequestReturnTitle.TabIndex = 1;
            lblRequestReturnTitle.Text = "Rquest Return";
            // 
            // pnlReturnRequest
            // 
            pnlReturnRequest.BackColor = Color.White;
            pnlReturnRequest.BorderStyle = BorderStyle.FixedSingle;
            pnlReturnRequest.Controls.Add(lblReturnReminder);
            pnlReturnRequest.Controls.Add(btnSubmitReturn);
            pnlReturnRequest.Controls.Add(cmbBorrowedBook);
            pnlReturnRequest.Controls.Add(lblSelectBook);
            pnlReturnRequest.Location = new Point(30, 105);
            pnlReturnRequest.Name = "pnlReturnRequest";
            pnlReturnRequest.Size = new Size(898, 155);
            pnlReturnRequest.TabIndex = 3;
            // 
            // lblReturnReminder
            // 
            lblReturnReminder.AutoSize = true;
            lblReturnReminder.ForeColor = Color.FromArgb(100, 116, 139);
            lblReturnReminder.Location = new Point(20, 105);
            lblReturnReminder.Name = "lblReturnReminder";
            lblReturnReminder.Size = new Size(369, 15);
            lblReturnReminder.TabIndex = 4;
            lblReturnReminder.Text = "Please bring the physical book to the library to complete your return.";
            // 
            // btnSubmitReturn
            // 
            btnSubmitReturn.BackColor = Color.FromArgb(21, 62, 103);
            btnSubmitReturn.Cursor = Cursors.Hand;
            btnSubmitReturn.FlatAppearance.BorderSize = 0;
            btnSubmitReturn.FlatStyle = FlatStyle.Flat;
            btnSubmitReturn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmitReturn.ForeColor = Color.White;
            btnSubmitReturn.Location = new Point(645, 53);
            btnSubmitReturn.Name = "btnSubmitReturn";
            btnSubmitReturn.Size = new Size(230, 32);
            btnSubmitReturn.TabIndex = 3;
            btnSubmitReturn.Text = "Submit Request";
            btnSubmitReturn.UseVisualStyleBackColor = false;
            btnSubmitReturn.Click += btnSubmitReturn_Click;
            // 
            // cmbBorrowedBook
            // 
            cmbBorrowedBook.BackColor = Color.White;
            cmbBorrowedBook.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBorrowedBook.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbBorrowedBook.ForeColor = Color.FromArgb(21, 62, 103);
            cmbBorrowedBook.FormattingEnabled = true;
            cmbBorrowedBook.Location = new Point(20, 53);
            cmbBorrowedBook.Name = "cmbBorrowedBook";
            cmbBorrowedBook.Size = new Size(610, 28);
            cmbBorrowedBook.TabIndex = 2;
            // 
            // lblSelectBook
            // 
            lblSelectBook.AutoSize = true;
            lblSelectBook.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectBook.ForeColor = Color.FromArgb(21, 62, 103);
            lblSelectBook.Location = new Point(20, 20);
            lblSelectBook.Name = "lblSelectBook";
            lblSelectBook.Size = new Size(163, 20);
            lblSelectBook.TabIndex = 1;
            lblSelectBook.Text = "Select Borrowed Book";
            // 
            // pnlSubmittedRequests
            // 
            pnlSubmittedRequests.BackColor = Color.White;
            pnlSubmittedRequests.BorderStyle = BorderStyle.FixedSingle;
            pnlSubmittedRequests.Controls.Add(dgvReturnRequests);
            pnlSubmittedRequests.Controls.Add(lblSubmittedRequests);
            pnlSubmittedRequests.Location = new Point(30, 280);
            pnlSubmittedRequests.Name = "pnlSubmittedRequests";
            pnlSubmittedRequests.Size = new Size(898, 395);
            pnlSubmittedRequests.TabIndex = 4;
            // 
            // dgvReturnRequests
            // 
            dgvReturnRequests.AllowUserToAddRows = false;
            dgvReturnRequests.AllowUserToDeleteRows = false;
            dgvReturnRequests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReturnRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReturnRequests.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(234, 242, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(23, 63, 104);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReturnRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReturnRequests.ColumnHeadersHeight = 38;
            dgvReturnRequests.Columns.AddRange(new DataGridViewColumn[] { colRequestID, colBookTitle, colRequestDate, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 75, 99);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReturnRequests.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReturnRequests.EnableHeadersVisualStyles = false;
            dgvReturnRequests.Location = new Point(15, 45);
            dgvReturnRequests.MultiSelect = false;
            dgvReturnRequests.Name = "dgvReturnRequests";
            dgvReturnRequests.ReadOnly = true;
            dgvReturnRequests.RowHeadersVisible = false;
            dgvReturnRequests.RowTemplate.Height = 35;
            dgvReturnRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReturnRequests.Size = new Size(866, 335);
            dgvReturnRequests.TabIndex = 3;
            // 
            // lblSubmittedRequests
            // 
            lblSubmittedRequests.AutoSize = true;
            lblSubmittedRequests.BackColor = Color.Transparent;
            lblSubmittedRequests.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubmittedRequests.ForeColor = Color.FromArgb(21, 62, 103);
            lblSubmittedRequests.Location = new Point(15, 12);
            lblSubmittedRequests.Name = "lblSubmittedRequests";
            lblSubmittedRequests.Size = new Size(217, 21);
            lblSubmittedRequests.TabIndex = 0;
            lblSubmittedRequests.Text = "\tSubmitted Return Requests";
            // 
            // colRequestID
            // 
            colRequestID.FillWeight = 50F;
            colRequestID.HeaderText = "No.";
            colRequestID.Name = "colRequestID";
            colRequestID.ReadOnly = true;
            // 
            // colBookTitle
            // 
            colBookTitle.FillWeight = 150F;
            colBookTitle.HeaderText = "Book Title";
            colBookTitle.Name = "colBookTitle";
            colBookTitle.ReadOnly = true;
            // 
            // colRequestDate
            // 
            colRequestDate.HeaderText = "Request Date";
            colRequestDate.Name = "colRequestDate";
            colRequestDate.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 80F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // RequestReturnPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlSubmittedRequests);
            Controls.Add(pnlReturnRequest);
            Controls.Add(pnlHeaderReturn);
            Name = "RequestReturnPage";
            Size = new Size(958, 705);
            pnlHeaderReturn.ResumeLayout(false);
            pnlHeaderReturn.PerformLayout();
            pnlReturnRequest.ResumeLayout(false);
            pnlReturnRequest.PerformLayout();
            pnlSubmittedRequests.ResumeLayout(false);
            pnlSubmittedRequests.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReturnRequests).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeaderReturn;
        private Label lblSubtitle;
        private Label lblRequestReturnTitle;
        private Panel pnlReturnRequest;
        private Label lblSelectBook;
        private ComboBox cmbBorrowedBook;
        private Button btnSubmitReturn;
        private Label lblReturnReminder;
        private Panel pnlSubmittedRequests;
        private Label lblSubmittedRequests;
        private DataGridView dgvReturnRequests;
        private DataGridViewTextBoxColumn colRequestID;
        private DataGridViewTextBoxColumn colBookTitle;
        private DataGridViewTextBoxColumn colRequestDate;
        private DataGridViewTextBoxColumn colStatus;
    }
}
