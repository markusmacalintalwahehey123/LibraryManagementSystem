namespace SuperAdmin_Form.SA_Pages.UserControls
{
    partial class ViewAllAccPage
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
            pnlHeaderVAacc = new Panel();
            lblVAacc = new Label();
            pnlAcc = new Panel();
            btnReactivate = new Button();
            btnDeactAcc = new Button();
            dgvAccList = new DataGridView();
            colAccID = new DataGridViewTextBoxColumn();
            colStudentID = new DataGridViewTextBoxColumn();
            colFN = new DataGridViewTextBoxColumn();
            colUN = new DataGridViewTextBoxColumn();
            colAccType = new DataGridViewTextBoxColumn();
            colStats = new DataGridViewTextBoxColumn();
            pnlHeaderAcc = new Panel();
            lblAccList = new Label();
            pnlHeaderVAacc.SuspendLayout();
            pnlAcc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAccList).BeginInit();
            pnlHeaderAcc.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeaderVAacc
            // 
            pnlHeaderVAacc.BackColor = Color.FromArgb(234, 243, 253);
            pnlHeaderVAacc.Controls.Add(lblVAacc);
            pnlHeaderVAacc.Location = new Point(0, 0);
            pnlHeaderVAacc.Name = "pnlHeaderVAacc";
            pnlHeaderVAacc.Size = new Size(958, 90);
            pnlHeaderVAacc.TabIndex = 0;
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
            pnlAcc.Controls.Add(btnReactivate);
            pnlAcc.Controls.Add(btnDeactAcc);
            pnlAcc.Controls.Add(dgvAccList);
            pnlAcc.Controls.Add(pnlHeaderAcc);
            pnlAcc.Location = new Point(31, 125);
            pnlAcc.Name = "pnlAcc";
            pnlAcc.Size = new Size(898, 545);
            pnlAcc.TabIndex = 1;
            // 
            // btnReactivate
            // 
            btnReactivate.BackColor = Color.FromArgb(232, 241, 251);
            btnReactivate.Cursor = Cursors.Hand;
            btnReactivate.Enabled = false;
            btnReactivate.FlatAppearance.BorderColor = Color.FromArgb(21, 62, 103);
            btnReactivate.FlatStyle = FlatStyle.Flat;
            btnReactivate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReactivate.ForeColor = Color.FromArgb(21, 62, 103);
            btnReactivate.Location = new Point(585, 486);
            btnReactivate.Name = "btnReactivate";
            btnReactivate.Size = new Size(120, 42);
            btnReactivate.TabIndex = 4;
            btnReactivate.Text = "Reactivate";
            btnReactivate.UseVisualStyleBackColor = false;
            btnReactivate.Click += btnReactivate_Click;
            // 
            // btnDeactAcc
            // 
            btnDeactAcc.BackColor = Color.FromArgb(255, 235, 235);
            btnDeactAcc.Cursor = Cursors.Hand;
            btnDeactAcc.Enabled = false;
            btnDeactAcc.FlatStyle = FlatStyle.Flat;
            btnDeactAcc.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeactAcc.ForeColor = Color.FromArgb(190, 40, 40);
            btnDeactAcc.Location = new Point(720, 485);
            btnDeactAcc.Name = "btnDeactAcc";
            btnDeactAcc.Size = new Size(160, 42);
            btnDeactAcc.TabIndex = 3;
            btnDeactAcc.Text = "Deactivate ";
            btnDeactAcc.UseVisualStyleBackColor = false;
            btnDeactAcc.Click += btnDeactAcc_Click;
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
            dataGridViewCellStyle1.BackColor = Color.FromArgb(232, 241, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 241, 251);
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
            dgvAccList.RowTemplate.Resizable = DataGridViewTriState.False;
            dgvAccList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAccList.Size = new Size(856, 378);
            dgvAccList.TabIndex = 2;
            dgvAccList.SelectionChanged += dgvAccList_SelectionChanged;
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
            // ViewAllAccPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlAcc);
            Controls.Add(pnlHeaderVAacc);
            Name = "ViewAllAccPage";
            Size = new Size(958, 705);
            VisibleChanged += ViewAllAccPage_VisibleChanged;
            pnlHeaderVAacc.ResumeLayout(false);
            pnlHeaderVAacc.PerformLayout();
            pnlAcc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAccList).EndInit();
            pnlHeaderAcc.ResumeLayout(false);
            pnlHeaderAcc.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeaderVAacc;
        private Label lblVAacc;
        private Panel pnlAcc;
        private Panel pnlHeaderAcc;
        private Label lblAccList;
        private DataGridView dgvAccList;
        private Button btnDeactAcc;
        private Button btnReactivate;
        private DataGridViewTextBoxColumn colAccID;
        private DataGridViewTextBoxColumn colStudentID;
        private DataGridViewTextBoxColumn colFN;
        private DataGridViewTextBoxColumn colUN;
        private DataGridViewTextBoxColumn colAccType;
        private DataGridViewTextBoxColumn colStats;
    }
}
