namespace SuperAdmin_Form.SA_Pages.UserControls
{
    partial class ReturnsPage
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
            pnlHeaderReturns = new Panel();
            pnlSearchReturns = new Panel();
            txtSearchReturns = new TextBox();
            lblReturnsTitle = new Label();
            dgvReturns = new DataGridView();
            colTransactionNo = new DataGridViewTextBoxColumn();
            colStudNameR = new DataGridViewTextBoxColumn();
            colBookTitleR = new DataGridViewTextBoxColumn();
            colBorowedDate = new DataGridViewTextBoxColumn();
            colStatsR = new DataGridViewTextBoxColumn();
            colbtnReturn = new DataGridViewButtonColumn();
            pnlHeaderReturns.SuspendLayout();
            pnlSearchReturns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReturns).BeginInit();
            SuspendLayout();
            // 
            // pnlHeaderReturns
            // 
            pnlHeaderReturns.Controls.Add(pnlSearchReturns);
            pnlHeaderReturns.Controls.Add(lblReturnsTitle);
            pnlHeaderReturns.Location = new Point(0, 0);
            pnlHeaderReturns.Margin = new Padding(0);
            pnlHeaderReturns.Name = "pnlHeaderReturns";
            pnlHeaderReturns.Size = new Size(956, 70);
            pnlHeaderReturns.TabIndex = 5;
            // 
            // pnlSearchReturns
            // 
            pnlSearchReturns.BackColor = Color.White;
            pnlSearchReturns.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchReturns.Controls.Add(txtSearchReturns);
            pnlSearchReturns.Location = new Point(621, 14);
            pnlSearchReturns.Name = "pnlSearchReturns";
            pnlSearchReturns.Size = new Size(295, 42);
            pnlSearchReturns.TabIndex = 8;
            // 
            // txtSearchReturns
            // 
            txtSearchReturns.BackColor = Color.White;
            txtSearchReturns.BorderStyle = BorderStyle.None;
            txtSearchReturns.ForeColor = Color.FromArgb(88, 113, 139);
            txtSearchReturns.Location = new Point(0, 12);
            txtSearchReturns.Name = "txtSearchReturns";
            txtSearchReturns.PlaceholderText = "        Search...";
            txtSearchReturns.Size = new Size(295, 16);
            txtSearchReturns.TabIndex = 0;
            txtSearchReturns.TextChanged += txtSearchReturns_TextChanged;
            // 
            // lblReturnsTitle
            // 
            lblReturnsTitle.AutoSize = true;
            lblReturnsTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblReturnsTitle.ForeColor = Color.FromArgb(36, 77, 120);
            lblReturnsTitle.Location = new Point(25, 20);
            lblReturnsTitle.Name = "lblReturnsTitle";
            lblReturnsTitle.Size = new Size(102, 32);
            lblReturnsTitle.TabIndex = 1;
            lblReturnsTitle.Text = "Returns";
            // 
            // dgvReturns
            // 
            dgvReturns.AllowUserToAddRows = false;
            dgvReturns.AllowUserToDeleteRows = false;
            dgvReturns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReturns.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(234, 242, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(23, 63, 104);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 239, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReturns.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReturns.ColumnHeadersHeight = 38;
            dgvReturns.Columns.AddRange(new DataGridViewColumn[] { colTransactionNo, colStudNameR, colBookTitleR, colBorowedDate, colStatsR, colbtnReturn });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 75, 99);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReturns.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReturns.EnableHeadersVisualStyles = false;
            dgvReturns.Location = new Point(43, 75);
            dgvReturns.MultiSelect = false;
            dgvReturns.Name = "dgvReturns";
            dgvReturns.ReadOnly = true;
            dgvReturns.RowHeadersVisible = false;
            dgvReturns.RowTemplate.Height = 35;
            dgvReturns.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReturns.Size = new Size(875, 591);
            dgvReturns.TabIndex = 6;
            dgvReturns.CellContentClick += dgvReturns_CellContentClick;
            // 
            // colTransactionNo
            // 
            colTransactionNo.HeaderText = "Transaction No.";
            colTransactionNo.Name = "colTransactionNo";
            colTransactionNo.ReadOnly = true;
            // 
            // colStudNameR
            // 
            colStudNameR.HeaderText = "Student Name";
            colStudNameR.Name = "colStudNameR";
            colStudNameR.ReadOnly = true;
            // 
            // colBookTitleR
            // 
            colBookTitleR.HeaderText = "Book Title";
            colBookTitleR.Name = "colBookTitleR";
            colBookTitleR.ReadOnly = true;
            // 
            // colBorowedDate
            // 
            colBorowedDate.HeaderText = "Borrowed Date";
            colBorowedDate.Name = "colBorowedDate";
            colBorowedDate.ReadOnly = true;
            // 
            // colStatsR
            // 
            colStatsR.HeaderText = "Status";
            colStatsR.Name = "colStatsR";
            colStatsR.ReadOnly = true;
            // 
            // colbtnReturn
            // 
            colbtnReturn.FlatStyle = FlatStyle.Popup;
            colbtnReturn.HeaderText = "Action";
            colbtnReturn.Name = "colbtnReturn";
            colbtnReturn.ReadOnly = true;
            colbtnReturn.Text = "Record Return";
            // 
            // ReturnsPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(dgvReturns);
            Controls.Add(pnlHeaderReturns);
            Name = "ReturnsPage";
            Size = new Size(958, 705);
            pnlHeaderReturns.ResumeLayout(false);
            pnlHeaderReturns.PerformLayout();
            pnlSearchReturns.ResumeLayout(false);
            pnlSearchReturns.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReturns).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeaderReturns;
        private Panel pnlSearchReturns;
        private TextBox txtSearchReturns;
        private Label lblReturnsTitle;
        private DataGridView dgvReturns;
        private DataGridViewTextBoxColumn colTransactionNo;
        private DataGridViewTextBoxColumn colStudNameR;
        private DataGridViewTextBoxColumn colBookTitleR;
        private DataGridViewTextBoxColumn colBorowedDate;
        private DataGridViewTextBoxColumn colStatsR;
        private DataGridViewButtonColumn colbtnReturn;
    }
}
