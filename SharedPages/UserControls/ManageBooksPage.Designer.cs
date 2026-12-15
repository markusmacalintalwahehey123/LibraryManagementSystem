namespace SuperAdmin_Form.SuperAdmin.UserControls
{
    partial class ManageBooksPage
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
            btnAddBook = new Button();
            btnEditBook = new Button();
            btnDeleteBook = new Button();
            btnClear = new Button();
            pnlSearch = new Panel();
            txtSearch = new TextBox();
            pnlBookInfo = new Panel();
            pnlCategBorder = new Panel();
            cmbCateg = new ComboBox();
            label1 = new Label();
            txtQuantity = new TextBox();
            txtPublicationYear = new TextBox();
            lblPublicationYear = new Label();
            txtPublisher = new TextBox();
            lblPublisher = new Label();
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            lblCateg = new Label();
            txtTitle = new TextBox();
            lblBookTitle = new Label();
            lblBookInfo = new Label();
            pnlBookRecords = new Panel();
            dgvBookRecords = new DataGridView();
            colBookID = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colPublisher = new DataGridViewTextBoxColumn();
            colYear = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colAvailableqty = new DataGridViewTextBoxColumn();
            lblRecentAct = new Label();
            pnlSearch.SuspendLayout();
            pnlBookInfo.SuspendLayout();
            pnlCategBorder.SuspendLayout();
            pnlBookRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookRecords).BeginInit();
            SuspendLayout();
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.FromArgb(18, 59, 100);
            btnAddBook.Cursor = Cursors.Hand;
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddBook.ForeColor = Color.White;
            btnAddBook.Location = new Point(21, 25);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(140, 42);
            btnAddBook.TabIndex = 3;
            btnAddBook.Text = "Add ";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnEditBook
            // 
            btnEditBook.BackColor = Color.FromArgb(234, 242, 251);
            btnEditBook.Cursor = Cursors.Hand;
            btnEditBook.FlatStyle = FlatStyle.Flat;
            btnEditBook.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditBook.ForeColor = Color.FromArgb(23, 63, 104);
            btnEditBook.Location = new Point(175, 25);
            btnEditBook.Name = "btnEditBook";
            btnEditBook.Size = new Size(140, 42);
            btnEditBook.TabIndex = 4;
            btnEditBook.Text = "Edit ";
            btnEditBook.UseVisualStyleBackColor = false;
            btnEditBook.Click += btnEditBook_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = Color.FromArgb(234, 242, 251);
            btnDeleteBook.Cursor = Cursors.Hand;
            btnDeleteBook.FlatStyle = FlatStyle.Flat;
            btnDeleteBook.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteBook.ForeColor = Color.FromArgb(23, 63, 104);
            btnDeleteBook.Location = new Point(330, 25);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(140, 42);
            btnDeleteBook.TabIndex = 5;
            btnDeleteBook.Text = "Delete";
            btnDeleteBook.UseVisualStyleBackColor = false;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(234, 242, 251);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.FromArgb(23, 63, 104);
            btnClear.Location = new Point(485, 25);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 42);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.White;
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Location = new Point(640, 25);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(295, 42);
            pnlSearch.TabIndex = 7;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.ForeColor = Color.FromArgb(88, 113, 139);
            txtSearch.Location = new Point(0, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "        Search Books...";
            txtSearch.Size = new Size(295, 16);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // pnlBookInfo
            // 
            pnlBookInfo.BackColor = Color.White;
            pnlBookInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlBookInfo.Controls.Add(pnlCategBorder);
            pnlBookInfo.Controls.Add(label1);
            pnlBookInfo.Controls.Add(txtQuantity);
            pnlBookInfo.Controls.Add(txtPublicationYear);
            pnlBookInfo.Controls.Add(lblPublicationYear);
            pnlBookInfo.Controls.Add(txtPublisher);
            pnlBookInfo.Controls.Add(lblPublisher);
            pnlBookInfo.Controls.Add(lblAuthor);
            pnlBookInfo.Controls.Add(txtAuthor);
            pnlBookInfo.Controls.Add(lblCateg);
            pnlBookInfo.Controls.Add(txtTitle);
            pnlBookInfo.Controls.Add(lblBookTitle);
            pnlBookInfo.Controls.Add(lblBookInfo);
            pnlBookInfo.Location = new Point(21, 92);
            pnlBookInfo.Name = "pnlBookInfo";
            pnlBookInfo.Size = new Size(915, 213);
            pnlBookInfo.TabIndex = 8;
            // 
            // pnlCategBorder
            // 
            pnlCategBorder.BackColor = Color.White;
            pnlCategBorder.BorderStyle = BorderStyle.FixedSingle;
            pnlCategBorder.Controls.Add(cmbCateg);
            pnlCategBorder.Location = new Point(320, 80);
            pnlCategBorder.Name = "pnlCategBorder";
            pnlCategBorder.Size = new Size(270, 28);
            pnlCategBorder.TabIndex = 14;
            // 
            // cmbCateg
            // 
            cmbCateg.BackColor = Color.White;
            cmbCateg.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCateg.FlatStyle = FlatStyle.Flat;
            cmbCateg.Font = new Font("Segoe UI", 10F);
            cmbCateg.ForeColor = Color.FromArgb(51, 75, 99);
            cmbCateg.FormattingEnabled = true;
            cmbCateg.Location = new Point(0, 1);
            cmbCateg.Name = "cmbCateg";
            cmbCateg.Size = new Size(270, 25);
            cmbCateg.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(51, 75, 99);
            label1.Location = new Point(617, 125);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 12;
            label1.Text = "Quantity";
            // 
            // txtQuantity
            // 
            txtQuantity.BorderStyle = BorderStyle.FixedSingle;
            txtQuantity.Font = new Font("Segoe UI", 10F);
            txtQuantity.Location = new Point(620, 150);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(270, 25);
            txtQuantity.TabIndex = 11;
            // 
            // txtPublicationYear
            // 
            txtPublicationYear.BorderStyle = BorderStyle.FixedSingle;
            txtPublicationYear.Font = new Font("Segoe UI", 10F);
            txtPublicationYear.Location = new Point(320, 150);
            txtPublicationYear.Name = "txtPublicationYear";
            txtPublicationYear.Size = new Size(270, 25);
            txtPublicationYear.TabIndex = 10;
            // 
            // lblPublicationYear
            // 
            lblPublicationYear.AutoSize = true;
            lblPublicationYear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPublicationYear.ForeColor = Color.FromArgb(51, 75, 99);
            lblPublicationYear.Location = new Point(317, 125);
            lblPublicationYear.Name = "lblPublicationYear";
            lblPublicationYear.Size = new Size(95, 15);
            lblPublicationYear.TabIndex = 9;
            lblPublicationYear.Text = "Publication Year";
            // 
            // txtPublisher
            // 
            txtPublisher.BorderStyle = BorderStyle.FixedSingle;
            txtPublisher.Font = new Font("Segoe UI", 10F);
            txtPublisher.Location = new Point(20, 150);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(270, 25);
            txtPublisher.TabIndex = 8;
            // 
            // lblPublisher
            // 
            lblPublisher.AutoSize = true;
            lblPublisher.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPublisher.ForeColor = Color.FromArgb(51, 75, 99);
            lblPublisher.Location = new Point(17, 125);
            lblPublisher.Name = "lblPublisher";
            lblPublisher.Size = new Size(58, 15);
            lblPublisher.TabIndex = 7;
            lblPublisher.Text = "Publisher";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAuthor.ForeColor = Color.FromArgb(51, 75, 99);
            lblAuthor.Location = new Point(617, 55);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(46, 15);
            lblAuthor.TabIndex = 6;
            lblAuthor.Text = "Author";
            // 
            // txtAuthor
            // 
            txtAuthor.BorderStyle = BorderStyle.FixedSingle;
            txtAuthor.Font = new Font("Segoe UI", 10F);
            txtAuthor.Location = new Point(620, 80);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(270, 25);
            txtAuthor.TabIndex = 5;
            // 
            // lblCateg
            // 
            lblCateg.AutoSize = true;
            lblCateg.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCateg.ForeColor = Color.FromArgb(51, 75, 99);
            lblCateg.Location = new Point(317, 55);
            lblCateg.Name = "lblCateg";
            lblCateg.Size = new Size(57, 15);
            lblCateg.TabIndex = 3;
            lblCateg.Text = "Category";
            // 
            // txtTitle
            // 
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 10F);
            txtTitle.Location = new Point(20, 80);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(270, 25);
            txtTitle.TabIndex = 2;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookTitle.ForeColor = Color.FromArgb(51, 75, 99);
            lblBookTitle.Location = new Point(17, 55);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(32, 15);
            lblBookTitle.TabIndex = 1;
            lblBookTitle.Text = "Title";
            // 
            // lblBookInfo
            // 
            lblBookInfo.BackColor = Color.Transparent;
            lblBookInfo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBookInfo.ForeColor = Color.FromArgb(23, 63, 104);
            lblBookInfo.ImageAlign = ContentAlignment.MiddleLeft;
            lblBookInfo.Location = new Point(15, 12);
            lblBookInfo.Name = "lblBookInfo";
            lblBookInfo.Size = new Size(250, 30);
            lblBookInfo.TabIndex = 0;
            lblBookInfo.Text = "Book Information";
            lblBookInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBookRecords
            // 
            pnlBookRecords.BackColor = Color.White;
            pnlBookRecords.BorderStyle = BorderStyle.FixedSingle;
            pnlBookRecords.Controls.Add(dgvBookRecords);
            pnlBookRecords.Controls.Add(lblRecentAct);
            pnlBookRecords.Location = new Point(22, 329);
            pnlBookRecords.Name = "pnlBookRecords";
            pnlBookRecords.Size = new Size(915, 343);
            pnlBookRecords.TabIndex = 9;
            // 
            // dgvBookRecords
            // 
            dgvBookRecords.AllowUserToAddRows = false;
            dgvBookRecords.AllowUserToDeleteRows = false;
            dgvBookRecords.AllowUserToResizeColumns = false;
            dgvBookRecords.AllowUserToResizeRows = false;
            dgvBookRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookRecords.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvBookRecords.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(232, 239, 248);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(232, 239, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBookRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBookRecords.ColumnHeadersHeight = 38;
            dgvBookRecords.Columns.AddRange(new DataGridViewColumn[] { colBookID, colTitle, colAuthor, colCategory, colPublisher, colYear, colQuantity, colAvailableqty });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 75, 99);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBookRecords.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBookRecords.EnableHeadersVisualStyles = false;
            dgvBookRecords.Location = new Point(14, 39);
            dgvBookRecords.MultiSelect = false;
            dgvBookRecords.Name = "dgvBookRecords";
            dgvBookRecords.ReadOnly = true;
            dgvBookRecords.RowHeadersVisible = false;
            dgvBookRecords.RowTemplate.Height = 35;
            dgvBookRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookRecords.Size = new Size(875, 288);
            dgvBookRecords.TabIndex = 2;
            dgvBookRecords.CellClick += dgvBookRecords_CellClick;
            // 
            // colBookID
            // 
            colBookID.FillWeight = 50F;
            colBookID.HeaderText = "Book ID";
            colBookID.Name = "colBookID";
            colBookID.ReadOnly = true;
            // 
            // colTitle
            // 
            colTitle.FillWeight = 150F;
            colTitle.HeaderText = "Title";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colAuthor
            // 
            colAuthor.HeaderText = "Author";
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colPublisher
            // 
            colPublisher.HeaderText = "Publisher";
            colPublisher.Name = "colPublisher";
            colPublisher.ReadOnly = true;
            // 
            // colYear
            // 
            colYear.FillWeight = 55F;
            colYear.HeaderText = "Year";
            colYear.Name = "colYear";
            colYear.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.FillWeight = 80F;
            colQuantity.HeaderText = "Total Qty";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colAvailableqty
            // 
            colAvailableqty.HeaderText = "Available Qty";
            colAvailableqty.Name = "colAvailableqty";
            colAvailableqty.ReadOnly = true;
            // 
            // lblRecentAct
            // 
            lblRecentAct.AutoSize = true;
            lblRecentAct.BackColor = Color.Transparent;
            lblRecentAct.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentAct.ForeColor = Color.FromArgb(23, 63, 104);
            lblRecentAct.ImageAlign = ContentAlignment.MiddleLeft;
            lblRecentAct.Location = new Point(15, 11);
            lblRecentAct.Name = "lblRecentAct";
            lblRecentAct.Size = new Size(135, 25);
            lblRecentAct.TabIndex = 1;
            lblRecentAct.Text = "Book Records";
            // 
            // ManageBooksPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlBookRecords);
            Controls.Add(pnlBookInfo);
            Controls.Add(pnlSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDeleteBook);
            Controls.Add(btnEditBook);
            Controls.Add(btnAddBook);
            Margin = new Padding(0);
            Name = "ManageBooksPage";
            Size = new Size(958, 705);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlBookInfo.ResumeLayout(false);
            pnlBookInfo.PerformLayout();
            pnlCategBorder.ResumeLayout(false);
            pnlBookRecords.ResumeLayout(false);
            pnlBookRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookRecords).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddBook;
        private Button btnEditBook;
        private Button btnDeleteBook;
        private Button btnClear;
        private Panel pnlSearch;
        private TextBox txtSearch;
        private Panel pnlBookInfo;
        private Panel pnlCategBorder;
        private ComboBox cmbCateg;
        private Label label1;
        private TextBox txtQuantity;
        private TextBox txtPublicationYear;
        private Label lblPublicationYear;
        private TextBox txtPublisher;
        private Label lblPublisher;
        private Label lblAuthor;
        private TextBox txtAuthor;
        private Label lblCateg;
        private TextBox txtTitle;
        private Label lblBookTitle;
        private Label lblBookInfo;
        private Panel pnlBookRecords;
        private Label lblRecentAct;
        private DataGridView dgvBookRecords;
        private DataGridViewTextBoxColumn colBookID;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colPublisher;
        private DataGridViewTextBoxColumn colYear;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colAvailableqty;
    }
}
