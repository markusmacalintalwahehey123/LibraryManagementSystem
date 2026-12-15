using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LibraryManagementSystem.Database;
using LibraryManagementSystem.Session;
using MySqlConnector;

namespace SuperAdmin_Form.SuperAdmin.UserControls
{
    public partial class ManageBooksPage : UserControl
    {

        bool isEditing = false;// Determine if editing mode is active
        int selectedBookID = 0; // Store the selected book ID

        public ManageBooksPage()
        {
            InitializeComponent();
        }
        // Retrieve book categ from the DB
        public void LoadCategories()
        {
            try
            {
                //  database connection
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve categories in alphabetical order
                    string query = "SELECT category_id, category_name FROM book_categories ORDER BY category_name ASC";

                    // Prepare the SQL comms
                    MySqlCommand command = new MySqlCommand(query, connection);

                    // Retrieve the categ recs
                    MySqlDataReader reader = command.ExecuteReader();

                    // Store the retrieved records
                    DataTable categories = new DataTable();
                    categories.Load(reader);

                    // Connect the category records to the ComboBox
                    cmbCateg.DisplayMember = "category_name";
                    cmbCateg.ValueMember = "category_id";
                    cmbCateg.DataSource = categories;

                    // Set the ComboBox to have no selected category
                    cmbCateg.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                // Display an error if loading fails
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Retrieve and display book records
        public void LoadBooks(string search = "")
        {
            // Check account role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                return;
            }

            // Clear previous book records
            dgvBookRecords.Rows.Clear();

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve and search active books
                    string query = @"SELECT books.*, book_categories.category_name
                FROM books
                INNER JOIN book_categories
                ON books.category_id = book_categories.category_id
                WHERE books.status = 'Active'
                AND (title LIKE @search
                OR author LIKE @search
                OR category_name LIKE @search
                OR publisher LIKE @search
                OR book_id LIKE @search
                OR publication_year LIKE @search)
                ORDER BY book_id ASC";

                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@search", "%" + search + "%");

                    MySqlDataReader reader = command.ExecuteReader();

                    // Retrieve book information
                    while (reader.Read())
                    {
                        int bookID = reader.GetInt32("book_id");
                        string title = reader.GetString("title");
                        string author = reader.GetString("author");
                        string category = reader.GetString("category_name");
                        string publisher = reader["publisher"].ToString() ?? "";
                        int pubYear = reader.GetInt32("publication_year");
                        int totalQty = reader.GetInt32("total_quantity");
                        int availQty = reader.GetInt32("available_quantity");

                        // Display a dash if publisher is empty
                        if (publisher == "")
                        {
                            publisher = "-";
                        }

                        // Display book records in the DGV
                        dgvBookRecords.Rows.Add(bookID, title, author,
                            category, publisher, pubYear, totalQty, availQty);
                    }

                    reader.Close();

                    dgvBookRecords.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            // Check account role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                MessageBox.Show("Access denied.");
                return;
            }

            // Check if a book is selected during editing mode
            if (isEditing == true && selectedBookID == 0)
            {
                MessageBox.Show("Please select the book you want to edit.");
                return;
            }

            // Get book information
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string publisher = txtPublisher.Text.Trim();

            int pubYear;
            int quantity;
            int errorCount = 0;
            string errorMessage = "";

            // Validate title
            if (title == "")
            {
                errorCount++;
                errorMessage = "Please enter the book title.";
            }

            // Validate category
            if (cmbCateg.SelectedIndex == -1)
            {
                errorCount++;
                errorMessage = "Please select a category.";
            }

            // Validate author
            if (author == "")
            {
                errorCount++;
                errorMessage = "Please enter the author.";
            }

            // Validate publication year
            if (!int.TryParse(txtPublicationYear.Text, out pubYear) ||
                pubYear <= 0 || pubYear > DateTime.Now.Year)
            {
                errorCount++;
                errorMessage = "Please enter a valid publication year.";
            }

            // Validate quantity
            if (!int.TryParse(txtQuantity.Text, out quantity) ||
                quantity <= 0)
            {
                errorCount++;
                errorMessage = "Please enter a valid quantity.";
            }

            // Display validation messages
            if (errorCount >= 2)
            {
                MessageBox.Show("Please complete or correct the required fields.");
                return;
            }
            else if (errorCount == 1)
            {
                MessageBox.Show(errorMessage);
                return;
            }

            int categoryID = Convert.ToInt32(cmbCateg.SelectedValue);

            try
            {
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Check for duplicate books except the book being edited
                    string checkQuery = "SELECT COUNT(*) FROM books " +
                        "WHERE title = @title AND author = @author " +
                        "AND publication_year = @pubYear " +
                        "AND status = 'Active' AND book_id <> @bookID";

                    MySqlCommand checkCommand = new MySqlCommand(checkQuery, connection);

                    checkCommand.Parameters.AddWithValue("@title", title);
                    checkCommand.Parameters.AddWithValue("@author", author);
                    checkCommand.Parameters.AddWithValue("@pubYear", pubYear);
                    checkCommand.Parameters.AddWithValue("@bookID", selectedBookID);

                    int existingBook = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (existingBook > 0)
                    {
                        MessageBox.Show("Book already exists.");
                        return;
                    }

                    string query;

                    // Determine whether to update or insert a book
                    if (isEditing == true)
                    {
                        query = "UPDATE books SET title = @title, " +
                            "category_id = @categoryID, author = @author, " +
                            "publisher = @publisher, publication_year = @pubYear, " +
                            "available_quantity = @quantity - (total_quantity - available_quantity), " +
                            "total_quantity = @quantity " +
                            "WHERE book_id = @bookID AND status = 'Active' " +
                            "AND @quantity >= (total_quantity - available_quantity)";
                    }
                    else
                    {
                        query = "INSERT INTO books " +
                            "(title, category_id, author, publisher, publication_year, " +
                            "total_quantity, available_quantity) " +
                            "VALUES (@title, @categoryID, @author, @publisher, " +
                            "@pubYear, @quantity, @quantity)";
                    }

                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@categoryID", categoryID);
                    command.Parameters.AddWithValue("@author", author);
                    command.Parameters.AddWithValue("@publisher", publisher);
                    command.Parameters.AddWithValue("@pubYear", pubYear);
                    command.Parameters.AddWithValue("@quantity", quantity);
                    command.Parameters.AddWithValue("@bookID", selectedBookID);

                    int updatedRows = command.ExecuteNonQuery();

                    // Check if the record was saved
                    if (updatedRows > 0)
                    {
                        if (isEditing == true)
                        {
                            MessageBox.Show("Book updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Book added successfully!");
                        }

                        // Refresh records and reset inputs
                        LoadBooks(txtSearch.Text.Trim());
                        ResetBookInputs();
                    }
                    else
                    {
                        MessageBox.Show("Unable to save book information.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvBookRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Only display information when Edit is activated
            if (isEditing == true && e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBookRecords.Rows[e.RowIndex];

                DisplayBookInfo(row);
            }
        }

        private void btnEditBook_Click(object sender, EventArgs e)
        {
            // Activate editing mode
            isEditing = true;

            // Check if a book is already selected
            if (dgvBookRecords.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvBookRecords.SelectedRows[0];

                DisplayBookInfo(row);
            }
            else
            {
                selectedBookID = 0;
                MessageBox.Show("Please select the book you want to edit.");
            }
        }
        private void DisplayBookInfo(DataGridViewRow row)
        {
            // Store the selected book ID
            selectedBookID = Convert.ToInt32(row.Cells["colBookID"].Value);

            // Display the selected book info
            txtTitle.Text = Convert.ToString(row.Cells["colTitle"].Value);
            txtAuthor.Text = Convert.ToString(row.Cells["colAuthor"].Value);
            cmbCateg.Text = Convert.ToString(row.Cells["colCategory"].Value);
            txtPublisher.Text = Convert.ToString(row.Cells["colPublisher"].Value);
            txtPublicationYear.Text = Convert.ToString(row.Cells["colYear"].Value);
            txtQuantity.Text = Convert.ToString(row.Cells["colQuantity"].Value);

            // Leave the publisher blank if none exists
            if (txtPublisher.Text == "-")
            {
                txtPublisher.Clear();
            }
        }

        public void ResetBookInputs()
        {
            // Clear all input fields
            txtTitle.Clear();
            txtAuthor.Clear();
            txtPublisher.Clear();
            txtPublicationYear.Clear();
            txtQuantity.Clear();
            cmbCateg.SelectedIndex = -1;

            // Remove the selected book row
            dgvBookRecords.ClearSelection();

            // Return to normal adding mode
            isEditing = false;
            selectedBookID = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            ResetBookInputs(); // Clear inputs and cancel editing mode
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            // Check account role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                MessageBox.Show("Access denied.");
                return;
            }

            // Prevent deletion during editing mode
            if (isEditing == true)
            {
                MessageBox.Show("Please clear or finish editing first.");
                return;
            }

            // Check if a book is selected
            if (dgvBookRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select the book you want to delete.");
                return;
            }

            // Get the selected book ID
            int bookID = Convert.ToInt32(
                dgvBookRecords.SelectedRows[0].Cells["colBookID"].Value);

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Check if the book has pending requests
                    string checkQuery = @"SELECT COUNT(*) 
                    FROM borrowing_requests
                    WHERE book_id = @bookID
                    AND status = 'Pending'";

                    MySqlCommand checkCommand =
                        new MySqlCommand(checkQuery, connection);

                    checkCommand.Parameters.AddWithValue("@bookID", bookID);

                    int pendingRequests =
                        Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (pendingRequests > 0)
                    {
                        MessageBox.Show(
                            "Cannot delete this book because it has pending borrowing requests.");
                        return;
                    }

                    // Check if there are borrowed copies
                    string borrowQuery = @"SELECT COUNT(*) FROM books
                    WHERE book_id = @bookID
                    AND total_quantity > available_quantity";

                    MySqlCommand borrowCommand =
                        new MySqlCommand(borrowQuery, connection);

                    borrowCommand.Parameters.AddWithValue("@bookID", bookID);

                    int borrowedBooks =
                        Convert.ToInt32(borrowCommand.ExecuteScalar());

                    if (borrowedBooks > 0)
                    {
                        MessageBox.Show(
                            "Cannot delete this book because some copies are still borrowed.");
                        return;
                    }

                    // Confirm deletion
                    DialogResult confirm = MessageBox.Show(
                        "Are you sure you want to delete this book?",
                        "Delete Book",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes)
                    {
                        return;
                    }

                    // Remove the book from active records
                    string query = @"UPDATE books SET status = 'Removed'
                WHERE book_id = @bookID
                AND status = 'Active'
                AND total_quantity = available_quantity
                AND NOT EXISTS (
                    SELECT 1 FROM borrowing_requests
                    WHERE book_id = @bookID
                    AND status = 'Pending'
                )";

                    MySqlCommand command =
                        new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@bookID", bookID);

                    int updatedRows = command.ExecuteNonQuery();

                    // Check if the book was removed
                    if (updatedRows > 0)
                    {
                        MessageBox.Show("Book deleted successfully!");

                        // Refresh records and clear inputs
                        LoadBooks(txtSearch.Text.Trim());
                        ResetBookInputs();
                    }
                    else
                    {
                        MessageBox.Show("Unable to delete book.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Clear inputs and cancel editing mode
            ResetBookInputs();

            // Display matching book records
            LoadBooks(txtSearch.Text.Trim());
        }
    }
}
