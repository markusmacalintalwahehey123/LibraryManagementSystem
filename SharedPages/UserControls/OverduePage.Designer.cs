namespace SuperAdmin_Form.SA_Pages.UserControls
{
    partial class OverduePage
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
            pnlHeaderBorrowing = new Panel();
            lblOverdue = new Label();
            dgvOverdue = new DataGridView();
            colTransactionNo_od = new DataGridViewTextBoxColumn();
            colStudName_od = new DataGridViewTextBoxColumn();
            colBookTitle_od = new DataGridViewTextBoxColumn();
            colBorowedDate_od = new DataGridViewTextBoxColumn();
            colDuedate = new DataGridViewTextBoxColumn();
            colStats_od = new DataGridViewTextBoxColumn();
            pnlHeaderBorrowing.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOverdue).BeginInit();
            SuspendLayout();
            // 
            // pnlHeaderBorrowing
            // 
            pnlHeaderBorrowing.BackColor = Color.FromArgb(245, 248, 252);
            pnlHeaderBorrowing.Controls.Add(lblOverdue);
            pnlHeaderBorrowing.Location = new Point(0, 0);
            pnlHeaderBorrowing.Margin = new Padding(0);
            pnlHeaderBorrowing.Name = "pnlHeaderBorrowing";
            pnlHeaderBorrowing.Size = new Size(956, 70);
            pnlHeaderBorrowing.TabIndex = 5;
            // 
            // lblOverdue
            // 
            lblOverdue.AutoSize = true;
            lblOverdue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblOverdue.ForeColor = Color.FromArgb(36, 77, 120);
            lblOverdue.Location = new Point(25, 20);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Size = new Size(111, 32);
            lblOverdue.TabIndex = 1;
            lblOverdue.Text = "Overdue";
            // 
            // dgvOverdue
            // 
            dgvOverdue.AllowUserToAddRows = false;
            dgvOverdue.AllowUserToDeleteRows = false;
            dgvOverdue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOverdue.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(234, 242, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(23, 63, 104);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 239, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvOverdue.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvOverdue.ColumnHeadersHeight = 38;
            dgvOverdue.Columns.AddRange(new DataGridViewColumn[] { colTransactionNo_od, colStudName_od, colBookTitle_od, colBorowedDate_od, colDuedate, colStats_od });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 75, 99);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvOverdue.DefaultCellStyle = dataGridViewCellStyle2;
            dgvOverdue.EnableHeadersVisualStyles = false;
            dgvOverdue.Location = new Point(43, 75);
            dgvOverdue.MultiSelect = false;
            dgvOverdue.Name = "dgvOverdue";
            dgvOverdue.ReadOnly = true;
            dgvOverdue.RowHeadersVisible = false;
            dgvOverdue.RowTemplate.Height = 35;
            dgvOverdue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOverdue.Size = new Size(875, 591);
            dgvOverdue.TabIndex = 7;
            // 
            // colTransactionNo_od
            // 
            colTransactionNo_od.HeaderText = "Transaction No.";
            colTransactionNo_od.Name = "colTransactionNo_od";
            colTransactionNo_od.ReadOnly = true;
            // 
            // colStudName_od
            // 
            colStudName_od.HeaderText = "Student Name";
            colStudName_od.Name = "colStudName_od";
            colStudName_od.ReadOnly = true;
            // 
            // colBookTitle_od
            // 
            colBookTitle_od.HeaderText = "Book Title";
            colBookTitle_od.Name = "colBookTitle_od";
            colBookTitle_od.ReadOnly = true;
            // 
            // colBorowedDate_od
            // 
            colBorowedDate_od.HeaderText = "Borrowed Date";
            colBorowedDate_od.Name = "colBorowedDate_od";
            colBorowedDate_od.ReadOnly = true;
            // 
            // colDuedate
            // 
            colDuedate.HeaderText = "Due Date";
            colDuedate.Name = "colDuedate";
            colDuedate.ReadOnly = true;
            // 
            // colStats_od
            // 
            colStats_od.HeaderText = "Status";
            colStats_od.Name = "colStats_od";
            colStats_od.ReadOnly = true;
            // 
            // OverduePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(dgvOverdue);
            Controls.Add(pnlHeaderBorrowing);
            Name = "OverduePage";
            Size = new Size(958, 705);
            pnlHeaderBorrowing.ResumeLayout(false);
            pnlHeaderBorrowing.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOverdue).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeaderBorrowing;
        private Label lblOverdue;
        private DataGridView dgvOverdue;
        private DataGridViewTextBoxColumn colTransactionNo_od;
        private DataGridViewTextBoxColumn colStudName_od;
        private DataGridViewTextBoxColumn colBookTitle_od;
        private DataGridViewTextBoxColumn colBorowedDate_od;
        private DataGridViewTextBoxColumn colDuedate;
        private DataGridViewTextBoxColumn colStats_od;
    }
}
