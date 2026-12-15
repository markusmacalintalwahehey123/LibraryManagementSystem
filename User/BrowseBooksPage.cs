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

namespace LibraryManagementSystem.User
{
    public partial class BrowseBooksPage : UserControl
    {
        public BrowseBooksPage()
        {
            InitializeComponent();

            // Keep column headers sa normal colors pede to sa properties kaso pinalitan ko na ayaw
            dgvBooks.EnableHeadersVisualStyles = false;

            dgvBooks.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                dgvBooks.ColumnHeadersDefaultCellStyle.BackColor;

            dgvBooks.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor;
        }
        public void LoadBooks(string search = "", int categoryID = 0)
        {
            // Check account role.. stop this method kapag di student
            if (AccountSession.role != "Student")
            {
                return;
            }

            // Clear previous book records na nakadisplay based sa seacrh
            dgvBooks.Rows.Clear();

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve and filter active books,INNER JOIN sya mag coconnect sa books table with the book_categories table
                    string query = @"SELECT books.*, book_categories.category_name
                     FROM books
                     INNER JOIN book_categories
                     ON books.category_id = book_categories.category_id
                     WHERE books.status = 'Active'
                     AND (title LIKE @search OR author LIKE @search)
                     AND (@categoryID = 0 OR books.category_id = @categoryID)
                     ORDER BY book_id ASC";

                    MySqlCommand command = new MySqlCommand(query, connection);

                    // % to pee mag search kahit hindi siya exact na match talaga
                    command.Parameters.AddWithValue("@search", "%" + search + "%");
                    command.Parameters.AddWithValue("@categoryID", categoryID);

                    MySqlDataReader reader = command.ExecuteReader(); //sya mag execute then receive nung match na bok records

                    // Retrieve book information
                    while (reader.Read())
                    {
                        int bookID = reader.GetInt32("book_id");
                        string title = reader.GetString("title");
                        string author = reader.GetString("author");
                        string category = reader.GetString("category_name");
                        int availQty = reader.GetInt32("available_quantity");

                        string availability;

                        // Check book availability
                        if (availQty > 0)
                        {
                            availability = "Available";
                        }
                        else
                        {
                            availability = "Unavailable";
                        }

                        // Display book records
                        dgvBooks.Rows.Add(bookID, title, author,
                            category, availQty, availability, "Borrow Book");
                    }

                    reader.Close(); // close after lahat ng book recs nabasa na

                    dgvBooks.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void LoadCategories()
        {
            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve book categories
                    string query = @"SELECT category_id, category_name
                FROM book_categories
                ORDER BY category_name ASC";

                    MySqlCommand command = new MySqlCommand(query, connection);

                    MySqlDataReader reader = command.ExecuteReader();

                    // Store category recs
                    DataTable categories = new DataTable();
                    categories.Load(reader);

                    // Add All Categs as the first option
                    DataRow allCategories = categories.NewRow();
                    allCategories["category_id"] = 0;
                    allCategories["category_name"] = "All Categories";

                    categories.Rows.InsertAt(allCategories, 0);

                    // Display categories in the ComboBox
                    cmbBookCateg.DisplayMember = "category_name";
                    cmbBookCateg.ValueMember = "category_id";
                    cmbBookCateg.DataSource = categories;

                    // Select All Categories by default
                    cmbBookCateg.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSearchBooks_Click(object sender, EventArgs e)
        {
            // Get the text na in-enter or input sa searchbox
            string search = txtSrchBooks.Text.Trim();

            // "all catagories"
            int categoryID = 0;

            if (cmbBookCateg.SelectedIndex != -1) //check kung si student nag select ng categ
            {
                categoryID = Convert.ToInt32(cmbBookCateg.SelectedValue);
            }

            // Display matching books
            LoadBooks(search, categoryID);
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check account role
            if (AccountSession.role != "Student")
            {
                return;
            }

            // Ignore column headers
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            // Check if Borrow Book button was clicked kapag hindi at iabng column stp ung method
            if (dgvBooks.Columns[e.ColumnIndex].Name != "colBorrowBook")
            {
                return;
            }

            // Get selected book information
            int bookID = Convert.ToInt32(
                dgvBooks.Rows[e.RowIndex].Cells["colBookID"].Value);

            string title = Convert.ToString(
                dgvBooks.Rows[e.RowIndex].Cells["colTitle"].Value) ?? "";

            int availQty = Convert.ToInt32(
                dgvBooks.Rows[e.RowIndex].Cells["colAvailCopies"].Value);

            // Check book availability
            if (availQty <= 0)
            {
                MessageBox.Show("This book is currently unavailable.");
                return;
            }

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open(); //open db connection

                    // Check current book availability
                    string bookQuery = @"SELECT COUNT(*) FROM books
                WHERE book_id = @bookID
                AND status = 'Active'
                AND available_quantity > 0";

                    MySqlCommand bookCommand =
                        new MySqlCommand(bookQuery, connection);

                    bookCommand.Parameters.AddWithValue("@bookID", bookID);

                    int available = Convert.ToInt32(bookCommand.ExecuteScalar());

                    if (available == 0)
                    {
                        MessageBox.Show("This book is currently unavailable.");
                        return;
                    }

                    // Checks if si student meron ng pending request for this book
                    string checkQuery = @"SELECT COUNT(*) FROM borrowing_requests
                WHERE account_id = @accountID
                AND book_id = @bookID
                AND status = 'Pending'";

                    MySqlCommand checkCommand =
                        new MySqlCommand(checkQuery, connection);

                    checkCommand.Parameters.AddWithValue(
                        "@accountID", AccountSession.accountID);

                    checkCommand.Parameters.AddWithValue("@bookID", bookID);

                    int existingRequest =
                        Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (existingRequest > 0)
                    {
                        MessageBox.Show(
                            "You already have a pending request for this book.");
                        return;
                    }

                    // Check if the student is currently borrowing the book
                    string borrowQuery = @"SELECT COUNT(*)
                FROM borrowing_records
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                borrowing_requests.request_id
                WHERE borrowing_requests.account_id = @accountID
                AND borrowing_requests.book_id = @bookID
                AND borrowing_records.status = 'Borrowed'";

                    MySqlCommand borrowCommand =
                        new MySqlCommand(borrowQuery, connection);

                    borrowCommand.Parameters.AddWithValue(
                        "@accountID", AccountSession.accountID);

                    borrowCommand.Parameters.AddWithValue("@bookID", bookID);

                    int borrowedBook =
                        Convert.ToInt32(borrowCommand.ExecuteScalar());

                    if (borrowedBook > 0)
                    {
                        MessageBox.Show(
                            "You are currently borrowing this book. Please return it first.");
                        return;
                    }

                    // Confirm borrowing request
                    DialogResult result = MessageBox.Show(
                        "Do you want to borrow " + title + "?",
                        "Borrow Book",
                        MessageBoxButtons.YesNo);

                    if (result != DialogResult.Yes)
                    {
                        return;
                    }

                    // Save borrowing request
                    string query = @"INSERT INTO borrowing_requests
                (account_id, book_id, status)
                VALUES (@accountID, @bookID, 'Pending')";

                    MySqlCommand command =
                        new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@accountID", AccountSession.accountID);

                    command.Parameters.AddWithValue("@bookID", bookID);

                    int insertedRows = command.ExecuteNonQuery();

                    if (insertedRows > 0)
                    {
                        MessageBox.Show(
                            "Borrowing request submitted successfully. Please wait for approval.");

                        dgvBooks.ClearSelection();
                    }
                    else
                    {
                        MessageBox.Show("Unable to submit borrowing request.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
