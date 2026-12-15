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
    public partial class RequestReturnPage : UserControl
    {
        public RequestReturnPage()
        {
            InitializeComponent();
        }

        private void RequestReturnPage_Load(object sender, EventArgs e)
        {

        }
        public void LoadBorrowedBooks()
        {
            // Check account role
            if (AccountSession.role != "Student")
            {
                return;
            }

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve books eligible for return meaning di pa sya nakapag request ng return
                    string query = @"SELECT borrowing_records.borrow_id,
                books.title
                FROM borrowing_records
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                   borrowing_requests.request_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id
                WHERE borrowing_requests.account_id = @accountID
                AND borrowing_records.status = 'Borrowed'
                AND NOT EXISTS (
                    SELECT 1 FROM return_requests
                    WHERE return_requests.borrow_id =
                          borrowing_records.borrow_id
                )
                ORDER BY books.title ASC";

                    MySqlCommand command =
                        new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@accountID", AccountSession.accountID);

                    // Store retrieved records
                    DataTable table = new DataTable();

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        table.Load(reader);
                    }

                    // Display book titles in the ComboBox
                    cmbBorrowedBook.DisplayMember = "title";
                    cmbBorrowedBook.ValueMember = "borrow_id";
                    cmbBorrowedBook.DataSource = table;

                    // Prevent automatic book selection si student mamimili if ano gusto iselect na book
                    cmbBorrowedBook.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSubmitReturn_Click(object sender, EventArgs e)
        {
            // Check account role
            if (AccountSession.role != "Student")
            {
                MessageBox.Show("Access denied.");
                return;
            }

            // Check if a book is selected
            if (cmbBorrowedBook.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a borrowed book.");
                return;
            }

            // Get the selected borrowing ID
            int borrowID = Convert.ToInt32(
                cmbBorrowedBook.SelectedValue);

            // Confirm return request
            DialogResult confirm = MessageBox.Show(
                "Do you want to submit a return request for this book?",
                "Return Request",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Submit return request for an eligible borrowed book
                    string query = @"INSERT INTO return_requests
                (borrow_id, status)
                SELECT borrowing_records.borrow_id, 'Pending'
                FROM borrowing_records
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                   borrowing_requests.request_id
                WHERE borrowing_records.borrow_id = @borrowID
                AND borrowing_requests.account_id = @accountID
                AND borrowing_records.status = 'Borrowed'
                AND NOT EXISTS (
                    SELECT 1 FROM return_requests
                    WHERE return_requests.borrow_id = @borrowID
                )";

                    MySqlCommand command =
                        new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@borrowID", borrowID);

                    command.Parameters.AddWithValue(
                        "@accountID", AccountSession.accountID);

                    int insertedRows = command.ExecuteNonQuery();

                    // Check if the request was submitted
                    if (insertedRows > 0)
                    {
                        MessageBox.Show(
                            "Return request submitted successfully! " +
                            "Please bring the book to the library.");

                        // Refresh eligible borrowed books
                        LoadBorrowedBooks();
                        LoadReturnRequests(); // Refresh submitted return requests
                    }
                    else
                    {
                        MessageBox.Show(
                            "This book is no longer eligible for a return request.");

                        LoadBorrowedBooks();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062) //1062 mean duplicate entry para maiwasan natin mag doble
            {
                // Prevent duplicate return requests
                MessageBox.Show(
                    "A return request already exists for this book.");

                LoadBorrowedBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        public void LoadReturnRequests()
        {
            // Check account role
            if (AccountSession.role != "Student")
            {
                return;
            }

            // Clear previous records
            dgvReturnRequests.Rows.Clear();

            // Start numbering at 1 for each student
            int rowNumber = 1;

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve return requests of the logged-in student
                    string query = @"SELECT books.title,
                return_requests.request_date,
                return_requests.status
                FROM return_requests
                INNER JOIN borrowing_records
                ON return_requests.borrow_id =
                   borrowing_records.borrow_id
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                   borrowing_requests.request_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id
                WHERE borrowing_requests.account_id = @accountID
                ORDER BY return_requests.return_request_id ASC";

                    MySqlCommand command =
                        new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@accountID", AccountSession.accountID);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Get return request information
                            string title = reader.GetString("title");

                            DateTime requestDate =
                                reader.GetDateTime("request_date");

                            string status = reader.GetString("status");

                            // Display records with individual numbering
                            dgvReturnRequests.Rows.Add(
                                rowNumber,
                                title,
                                requestDate.ToString("MMM dd, yyyy"),
                                status);

                            // Increase row number for the next record
                            rowNumber++;
                        }
                    }

                    // Remove automatic row selection
                    dgvReturnRequests.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
