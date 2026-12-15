namespace SuperAdmin_Form.SA_Pages.UserControls
{
    partial class BorrowingReqPage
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
            pnlBorrowingReq = new Panel();
            pnlHeaderBorrowing = new Panel();
            pnlSearchBR = new Panel();
            txtSearchBR = new TextBox();
            lblBorrowingReq = new Label();
            dgvBorrowingReq = new DataGridView();
            colReqID = new DataGridViewTextBoxColumn();
            colStudName = new DataGridViewTextBoxColumn();
            colBookTitle = new DataGridViewTextBoxColumn();
            colReqDate = new DataGridViewTextBoxColumn();
            colStats = new DataGridViewTextBoxColumn();
            colbtnApprove = new DataGridViewButtonColumn();
            colbtnReject = new DataGridViewButtonColumn();
            pnlBorrowingReq.SuspendLayout();
            pnlHeaderBorrowing.SuspendLayout();
            pnlSearchBR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowingReq).BeginInit();
            SuspendLayout();
            // 
            // pnlBorrowingReq
            // 
            pnlBorrowingReq.Controls.Add(pnlHeaderBorrowing);
            pnlBorrowingReq.Controls.Add(dgvBorrowingReq);
            pnlBorrowingReq.Location = new Point(0, 0);
            pnlBorrowingReq.Name = "pnlBorrowingReq";
            pnlBorrowingReq.Size = new Size(958, 705);
            pnlBorrowingReq.TabIndex = 0;
            // 
            // pnlHeaderBorrowing
            // 
            pnlHeaderBorrowing.Controls.Add(pnlSearchBR);
            pnlHeaderBorrowing.Controls.Add(lblBorrowingReq);
            pnlHeaderBorrowing.Location = new Point(2, 2);
            pnlHeaderBorrowing.Margin = new Padding(0);
            pnlHeaderBorrowing.Name = "pnlHeaderBorrowing";
            pnlHeaderBorrowing.Size = new Size(956, 70);
            pnlHeaderBorrowing.TabIndex = 4;
            // 
            // pnlSearchBR
            // 
            pnlSearchBR.BackColor = Color.White;
            pnlSearchBR.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchBR.Controls.Add(txtSearchBR);
            pnlSearchBR.Location = new Point(621, 14);
            pnlSearchBR.Name = "pnlSearchBR";
            pnlSearchBR.Size = new Size(295, 42);
            pnlSearchBR.TabIndex = 8;
            // 
            // txtSearchBR
            // 
            txtSearchBR.BackColor = Color.White;
            txtSearchBR.BorderStyle = BorderStyle.None;
            txtSearchBR.ForeColor = Color.FromArgb(88, 113, 139);
            txtSearchBR.Location = new Point(0, 12);
            txtSearchBR.Name = "txtSearchBR";
            txtSearchBR.PlaceholderText = "        Search...";
            txtSearchBR.Size = new Size(295, 16);
            txtSearchBR.TabIndex = 0;
            txtSearchBR.TextChanged += txtSearchBR_TextChanged;
            // 
            // lblBorrowingReq
            // 
            lblBorrowingReq.AutoSize = true;
            lblBorrowingReq.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBorrowingReq.ForeColor = Color.FromArgb(36, 77, 120);
            lblBorrowingReq.Location = new Point(25, 20);
            lblBorrowingReq.Name = "lblBorrowingReq";
            lblBorrowingReq.Size = new Size(233, 32);
            lblBorrowingReq.TabIndex = 1;
            lblBorrowingReq.Text = "Borrowing Request";
            // 
            // dgvBorrowingReq
            // 
            dgvBorrowingReq.AllowUserToAddRows = false;
            dgvBorrowingReq.AllowUserToDeleteRows = false;
            dgvBorrowingReq.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowingReq.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(234, 242, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(23, 63, 104);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 239, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBorrowingReq.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBorrowingReq.ColumnHeadersHeight = 38;
            dgvBorrowingReq.Columns.AddRange(new DataGridViewColumn[] { colReqID, colStudName, colBookTitle, colReqDate, colStats, colbtnApprove, colbtnReject });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 75, 99);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvBorrowingReq.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBorrowingReq.EnableHeadersVisualStyles = false;
            dgvBorrowingReq.Location = new Point(43, 75);
            dgvBorrowingReq.MultiSelect = false;
            dgvBorrowingReq.Name = "dgvBorrowingReq";
            dgvBorrowingReq.ReadOnly = true;
            dgvBorrowingReq.RowHeadersVisible = false;
            dgvBorrowingReq.RowTemplate.Height = 35;
            dgvBorrowingReq.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowingReq.Size = new Size(875, 591);
            dgvBorrowingReq.TabIndex = 3;
            dgvBorrowingReq.CellContentClick += dgvBorrowingReq_CellContentClick;
            // 
            // colReqID
            // 
            colReqID.FillWeight = 80F;
            colReqID.HeaderText = "Request ID";
            colReqID.Name = "colReqID";
            colReqID.ReadOnly = true;
            // 
            // colStudName
            // 
            colStudName.HeaderText = "Student Name";
            colStudName.Name = "colStudName";
            colStudName.ReadOnly = true;
            // 
            // colBookTitle
            // 
            colBookTitle.FillWeight = 120F;
            colBookTitle.HeaderText = "Book Title";
            colBookTitle.Name = "colBookTitle";
            colBookTitle.ReadOnly = true;
            // 
            // colReqDate
            // 
            colReqDate.FillWeight = 95F;
            colReqDate.HeaderText = "Request Date";
            colReqDate.Name = "colReqDate";
            colReqDate.ReadOnly = true;
            // 
            // colStats
            // 
            colStats.FillWeight = 90F;
            colStats.HeaderText = "Status";
            colStats.Name = "colStats";
            colStats.ReadOnly = true;
            // 
            // colbtnApprove
            // 
            colbtnApprove.FillWeight = 90F;
            colbtnApprove.FlatStyle = FlatStyle.Popup;
            colbtnApprove.HeaderText = "Approve";
            colbtnApprove.Name = "colbtnApprove";
            colbtnApprove.ReadOnly = true;
            colbtnApprove.Text = "Approve";
            // 
            // colbtnReject
            // 
            colbtnReject.FillWeight = 90F;
            colbtnReject.FlatStyle = FlatStyle.Popup;
            colbtnReject.HeaderText = "Reject";
            colbtnReject.Name = "colbtnReject";
            colbtnReject.ReadOnly = true;
            colbtnReject.Text = "Reject";
            // 
            // BorrowingReqPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlBorrowingReq);
            Name = "BorrowingReqPage";
            Size = new Size(958, 705);
            pnlBorrowingReq.ResumeLayout(false);
            pnlHeaderBorrowing.ResumeLayout(false);
            pnlHeaderBorrowing.PerformLayout();
            pnlSearchBR.ResumeLayout(false);
            pnlSearchBR.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowingReq).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBorrowingReq;
        private DataGridView dgvBorrowingReq;
        private Panel pnlHeaderBorrowing;
        private Label lblBorrowingReq;
        private Panel pnlSearchBR;
        private TextBox txtSearchBR;
        private DataGridViewTextBoxColumn colReqID;
        private DataGridViewTextBoxColumn colStudName;
        private DataGridViewTextBoxColumn colBookTitle;
        private DataGridViewTextBoxColumn colReqDate;
        private DataGridViewTextBoxColumn colStats;
        private DataGridViewButtonColumn colbtnApprove;
        private DataGridViewButtonColumn colbtnReject;
    }
}
