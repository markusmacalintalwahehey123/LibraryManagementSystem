namespace LibraryManagementSystem.User
{
    partial class BrowseBooksPage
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
            pnlHeaderBrowse = new Panel();
            lblSubtitle = new Label();
            lblBrowserBooksTitle = new Label();
            pnlSearchFilter = new Panel();
            pnlCategBorder = new Panel();
            cmbBookCateg = new ComboBox();
            btnSearchBooks = new Button();
            txtSrchBooks = new TextBox();
            pnlAvailableBooks = new Panel();
            dgvBooks = new DataGridView();
            lblBooks = new Label();
            colBookID = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colAvailCopies = new DataGridViewTextBoxColumn();
            colAvailability = new DataGridViewTextBoxColumn();
            colBorrowBook = new DataGridViewButtonColumn();
            pnlHeaderBrowse.SuspendLayout();
            pnlSearchFilter.SuspendLayout();
            pnlCategBorder.SuspendLayout();
            pnlAvailableBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // pnlHeaderBrowse
            // 
            pnlHeaderBrowse.Controls.Add(lblSubtitle);
            pnlHeaderBrowse.Controls.Add(lblBrowserBooksTitle);
            pnlHeaderBrowse.Dock = DockStyle.Top;
            pnlHeaderBrowse.Location = new Point(0, 0);
            pnlHeaderBrowse.Margin = new Padding(0);
            pnlHeaderBrowse.Name = "pnlHeaderBrowse";
            pnlHeaderBrowse.Size = new Size(958, 705);
            pnlHeaderBrowse.TabIndex = 1;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(32, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(338, 17);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "\tExplore available books and submit borrowing requests.";
            // 
            // lblBrowserBooksTitle
            // 
            lblBrowserBooksTitle.AutoSize = true;
            lblBrowserBooksTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBrowserBooksTitle.ForeColor = Color.FromArgb(36, 77, 120);
            lblBrowserBooksTitle.Location = new Point(25, 20);
            lblBrowserBooksTitle.Name = "lblBrowserBooksTitle";
            lblBrowserBooksTitle.Size = new Size(173, 32);
            lblBrowserBooksTitle.TabIndex = 1;
            lblBrowserBooksTitle.Text = "Browse Books";
            // 
            // pnlSearchFilter
            // 
            pnlSearchFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchFilter.BackColor = Color.White;
            pnlSearchFilter.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchFilter.Controls.Add(pnlCategBorder);
            pnlSearchFilter.Controls.Add(btnSearchBooks);
            pnlSearchFilter.Controls.Add(txtSrchBooks);
            pnlSearchFilter.Location = new Point(30, 120);
            pnlSearchFilter.Name = "pnlSearchFilter";
            pnlSearchFilter.Padding = new Padding(15);
            pnlSearchFilter.Size = new Size(898, 60);
            pnlSearchFilter.TabIndex = 2;
            // 
            // pnlCategBorder
            // 
            pnlCategBorder.BackColor = Color.White;
            pnlCategBorder.BorderStyle = BorderStyle.FixedSingle;
            pnlCategBorder.Controls.Add(cmbBookCateg);
            pnlCategBorder.Location = new Point(505, 15);
            pnlCategBorder.Name = "pnlCategBorder";
            pnlCategBorder.Size = new Size(210, 28);
            pnlCategBorder.TabIndex = 15;
            // 
            // cmbBookCateg
            // 
            cmbBookCateg.BackColor = Color.White;
            cmbBookCateg.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBookCateg.FlatStyle = FlatStyle.Flat;
            cmbBookCateg.Font = new Font("Segoe UI", 10F);
            cmbBookCateg.ForeColor = Color.FromArgb(51, 75, 99);
            cmbBookCateg.FormattingEnabled = true;
            cmbBookCateg.Location = new Point(0, 1);
            cmbBookCateg.Name = "cmbBookCateg";
            cmbBookCateg.Size = new Size(210, 25);
            cmbBookCateg.TabIndex = 13;
            // 
            // btnSearchBooks
            // 
            btnSearchBooks.BackColor = Color.FromArgb(21, 62, 103);
            btnSearchBooks.Cursor = Cursors.Hand;
            btnSearchBooks.FlatStyle = FlatStyle.Flat;
            btnSearchBooks.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchBooks.ForeColor = Color.White;
            btnSearchBooks.Location = new Point(735, 12);
            btnSearchBooks.Name = "btnSearchBooks";
            btnSearchBooks.Size = new Size(150, 36);
            btnSearchBooks.TabIndex = 2;
            btnSearchBooks.Text = "Search";
            btnSearchBooks.UseVisualStyleBackColor = false;
            btnSearchBooks.Click += btnSearchBooks_Click;
            // 
            // txtSrchBooks
            // 
            txtSrchBooks.BackColor = Color.White;
            txtSrchBooks.BorderStyle = BorderStyle.FixedSingle;
            txtSrchBooks.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSrchBooks.ForeColor = Color.FromArgb(51, 65, 85);
            txtSrchBooks.Location = new Point(12, 16);
            txtSrchBooks.Name = "txtSrchBooks";
            txtSrchBooks.PlaceholderText = "   Search by title or author...";
            txtSrchBooks.Size = new Size(475, 25);
            txtSrchBooks.TabIndex = 0;
            // 
            // pnlAvailableBooks
            // 
            pnlAvailableBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlAvailableBooks.BackColor = Color.White;
            pnlAvailableBooks.BorderStyle = BorderStyle.FixedSingle;
            pnlAvailableBooks.Controls.Add(dgvBooks);
            pnlAvailableBooks.Controls.Add(lblBooks);
            pnlAvailableBooks.Location = new Point(30, 195);
            pnlAvailableBooks.Name = "pnlAvailableBooks";
            pnlAvailableBooks.Size = new Size(898, 475);
            pnlAvailableBooks.TabIndex = 3;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AllowUserToResizeColumns = false;
            dgvBooks.AllowUserToResizeRows = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvBooks.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(234, 242, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(23, 63, 104);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(21, 62, 103);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBooks.ColumnHeadersHeight = 38;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { colBookID, colTitle, colAuthor, colCategory, colAvailCopies, colAvailability, colBorrowBook });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 75, 99);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBooks.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.Location = new Point(15, 45);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowTemplate.Height = 35;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(866, 400);
            dgvBooks.TabIndex = 3;
            dgvBooks.CellContentClick += dgvBooks_CellContentClick;
            // 
            // lblBooks
            // 
            lblBooks.AutoSize = true;
            lblBooks.BackColor = Color.Transparent;
            lblBooks.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBooks.ForeColor = Color.FromArgb(21, 62, 103);
            lblBooks.Location = new Point(12, 12);
            lblBooks.Name = "lblBooks";
            lblBooks.Size = new Size(56, 21);
            lblBooks.TabIndex = 0;
            lblBooks.Text = "Books";
            // 
            // colBookID
            // 
            colBookID.FillWeight = 65F;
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
            // colAvailCopies
            // 
            colAvailCopies.HeaderText = "Available Copies";
            colAvailCopies.Name = "colAvailCopies";
            colAvailCopies.ReadOnly = true;
            // 
            // colAvailability
            // 
            colAvailability.HeaderText = "Availability";
            colAvailability.Name = "colAvailability";
            colAvailability.ReadOnly = true;
            // 
            // colBorrowBook
            // 
            colBorrowBook.FlatStyle = FlatStyle.Popup;
            colBorrowBook.HeaderText = "Action";
            colBorrowBook.Name = "colBorrowBook";
            colBorrowBook.ReadOnly = true;
            // 
            // BrowseBooksPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 248, 252);
            Controls.Add(pnlAvailableBooks);
            Controls.Add(pnlSearchFilter);
            Controls.Add(pnlHeaderBrowse);
            Name = "BrowseBooksPage";
            Size = new Size(958, 705);
            pnlHeaderBrowse.ResumeLayout(false);
            pnlHeaderBrowse.PerformLayout();
            pnlSearchFilter.ResumeLayout(false);
            pnlSearchFilter.PerformLayout();
            pnlCategBorder.ResumeLayout(false);
            pnlAvailableBooks.ResumeLayout(false);
            pnlAvailableBooks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeaderBrowse;
        private Label lblSubtitle;
        private Label lblBrowserBooksTitle;
        private Panel pnlSearchFilter;
        private TextBox txtSrchBooks;
        private Button btnSearchBooks;
        private Panel pnlAvailableBooks;
        private Label lblBooks;
        private Panel pnlCategBorder;
        private ComboBox cmbBookCateg;
        private DataGridView dgvBooks;
        private DataGridViewTextBoxColumn colBookID;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colAvailCopies;
        private DataGridViewTextBoxColumn colAvailability;
        private DataGridViewButtonColumn colBorrowBook;
    }
}
