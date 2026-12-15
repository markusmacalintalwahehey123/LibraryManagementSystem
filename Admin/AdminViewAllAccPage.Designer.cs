namespace SuperAdmin_Form.Admin
{
    partial class AdminViewAllAccPage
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
            dgvAccList = new DataGridView();
            colAccID = new DataGridViewTextBoxColumn();
            colStudentID = new DataGridViewTextBoxColumn();
            colFN = new DataGridViewTextBoxColumn();
            colUN = new DataGridViewTextBoxColumn();
            colAccType = new DataGridViewTextBoxColumn();
            colStats = new DataGridViewTextBoxColumn();
            pnlHeaderVAacc = new Panel();
            lblVAacc = new Label();
            pnlAcc = new Panel();
            pnlHeaderAcc = new Panel();
            lblAccList = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAccList).BeginInit();
            pnlHeaderVAacc.SuspendLayout();
            pnlAcc.SuspendLayout();
            pnlHeaderAcc.SuspendLayout();
            SuspendLayout();
            // 
            // dgvAccList
            // 
            dgvAccList.AllowUserToAddRows = false;
            dgvAccList.AllowUserToDeleteRows = false;
            dgvAccList.AllowUserToResizeColumns = false;
            dgvAccList.AllowUserToResizeRows = false;
            dgvAccList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAccList.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(234, 242, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(23, 63, 104);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 239, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvAccList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAccList.ColumnHeadersHeight = 38;
            dgvAccList.Columns.AddRange(new DataGridViewColumn[] { colAccID, colStudentID, colFN, colUN, colAccType, colStats });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 75, 99);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvAccList.DefaultCellStyle = dataGridViewCellStyle2;
            dgvAccList.EnableHeadersVisualStyles = false;
            dgvAccList.Location = new Point(20, 85);
            dgvAccList.MultiSelect = false;
            dgvAccList.Name = "dgvAccList";
            dgvAccList.ReadOnly = true;
            dgvAccList.RowHeadersVisible = false;
            dgvAccList.RowTemplate.Height = 35;
            dgvAccList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAccList.Size = new Size(856, 378);
            dgvAccList.TabIndex = 2;
            // 
            // colAccID
            // 
            colAccID.FillWeight = 80F;
            colAccID.HeaderText = "Account ID";
            colAccID.Name = "colAccID";
            colAccID.ReadOnly = true;
            // 
            // colStudentID
            // 
            colStudentID.HeaderText = "Student ID";
            colStudentID.Name = "colStudentID";
            colStudentID.ReadOnly = true;
            // 
            // colFN
            // 
            colFN.FillWeight = 160F;
            colFN.HeaderText = "Full Name";
            colFN.Name = "colFN";
            colFN.ReadOnly = true;
            // 
            // colUN
            // 
            colUN.FillWeight = 110F;
            colUN.HeaderText = "Username";
            colUN.Name = "colUN";
            colUN.ReadOnly = true;
            // 
            // colAccType
            // 
            colAccType.HeaderText = "Account Type";
            colAccType.Name = "colAccType";
            colAccType.ReadOnly = true;
            // 
            // colStats
            // 
            colStats.FillWeight = 75F;
            colStats.HeaderText = "Status";
            colStats.Name = "colStats";
            colStats.ReadOnly = true;
            // 
            // pnlHeaderVAacc
            // 
            pnlHeaderVAacc.BackColor = Color.FromArgb(234, 243, 253);
            pnlHeaderVAacc.Controls.Add(lblVAacc);
            pnlHeaderVAacc.Location = new Point(0, 0);
            pnlHeaderVAacc.Name = "pnlHeaderVAacc";
            pnlHeaderVAacc.Size = new Size(958, 90);
            pnlHeaderVAacc.TabIndex = 2;
            // 
            // lblVAacc
            // 
            lblVAacc.AutoSize = true;
            lblVAacc.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblVAacc.ForeColor = Color.FromArgb(36, 77, 120);
            lblVAacc.Location = new Point(25, 29);
            lblVAacc.Name = "lblVAacc";
            lblVAacc.Size = new Size(220, 32);
            lblVAacc.TabIndex = 2;
            lblVAacc.Text = "View All Accounts";
            // 
            // pnlAcc
            // 
            pnlAcc.BackColor = Color.White;
            pnlAcc.BorderStyle = BorderStyle.FixedSingle;
            pnlAcc.Controls.Add(dgvAccList);
            pnlAcc.Controls.Add(pnlHeaderAcc);
            pnlAcc.Location = new Point(31, 125);
            pnlAcc.Name = "pnlAcc";
            pnlAcc.Size = new Size(898, 545);
            pnlAcc.TabIndex = 3;
            // 
            // pnlHeaderAcc
            // 
            pnlHeaderAcc.BackColor = Color.FromArgb(234, 243, 253);
            pnlHeaderAcc.Controls.Add(lblAccList);
            pnlHeaderAcc.Location = new Point(0, 0);
            pnlHeaderAcc.Name = "pnlHeaderAcc";
            pnlHeaderAcc.Size = new Size(896, 65);
            pnlHeaderAcc.TabIndex = 0;
            // 
            // lblAccList
            // 
            lblAccList.AutoSize = true;
            lblAccList.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccList.ForeColor = Color.FromArgb(18, 63, 106);
            lblAccList.Location = new Point(25, 18);
            lblAccList.Name = "lblAccList";
            lblAccList.Size = new Size(129, 25);
            lblAccList.TabIndex = 0;
            lblAccList.Text = "Accounts List";
            // 
            // AdminViewAllAccPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlHeaderVAacc);
            Controls.Add(pnlAcc);
            Name = "AdminViewAllAccPage";
            Size = new Size(958, 705);
            ((System.ComponentModel.ISupportInitialize)dgvAccList).EndInit();
            pnlHeaderVAacc.ResumeLayout(false);
            pnlHeaderVAacc.PerformLayout();
            pnlAcc.ResumeLayout(false);
            pnlHeaderAcc.ResumeLayout(false);
            pnlHeaderAcc.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvAccList;
        private Panel pnlHeaderVAacc;
        private Label lblVAacc;
        private Panel pnlAcc;
        private Panel pnlHeaderAcc;
        private Label lblAccList;
        private DataGridViewTextBoxColumn colAccID;
        private DataGridViewTextBoxColumn colStudentID;
        private DataGridViewTextBoxColumn colFN;
        private DataGridViewTextBoxColumn colUN;
        private DataGridViewTextBoxColumn colAccType;
        private DataGridViewTextBoxColumn colStats;
    }
}
