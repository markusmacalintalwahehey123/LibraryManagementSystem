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
    public partial class MyBorrowedBooksPage : UserControl
    {
        public MyBorrowedBooksPage()
        {
            InitializeComponent();
        }
        public void LoadBorrowedBooks()
        {
            
            if (AccountSession.role != "Student")
            {
                return;
            }

            // Remove previous cards and sample card
            while (flpBorrowingRecords.Controls.Count > 0)
            {
                flpBorrowingRecords.Controls[0].Dispose();
            }

            // Initialize summary counts
            int borrowedCount = 0;
            int dueSoonCount = 0;
            int overdueCount = 0;

            lblBorrowedValue.Text = "0";
            lblDueSoonValue.Text = "0";
            lblOverdueValue.Text = "0";

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve borrowing records of the logged-in student
                    string query = @"SELECT books.title, books.author,
                borrowing_records.borrow_date,
                borrowing_records.due_date,
                borrowing_records.return_date,
                borrowing_records.status
                FROM borrowing_records
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                   borrowing_requests.request_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id
                WHERE borrowing_requests.account_id = @accountID
                ORDER BY
                (borrowing_records.status = 'Borrowed') DESC,
                borrowing_records.borrow_date DESC";

                    MySqlCommand command =
                        new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@accountID", AccountSession.accountID);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Get book information
                            string title = reader.GetString("title");
                            string author = reader.GetString("author");

                            DateTime borrowDate =
                                reader.GetDateTime("borrow_date");

                            DateTime dueDate =
                                reader.GetDateTime("due_date");

                            string status = reader.GetString("status");

                            // Get actual return date if avail
                            DateTime? returnDate = null;

                            if (reader["return_date"] != DBNull.Value)
                            {
                                returnDate =
                                    reader.GetDateTime("return_date");
                            }

                            // Determine current borrowing status
                            if (status == "Borrowed")
                            {
                                borrowedCount++;

                                int daysLeft =
                                    (dueDate.Date - DateTime.Today).Days;

                                if (daysLeft < 0)
                                {
                                    status = "Overdue";
                                    overdueCount++;
                                }
                                else if (daysLeft <= 3)
                                {
                                    status = "Due Soon";
                                    dueSoonCount++;
                                }
                            }

                            // Create a card for each borrowing record
                            BorrowedBookCard card = new BorrowedBookCard();

                            card.SetBookInfo(title, author,
                                borrowDate, dueDate, returnDate, status);

                            // Display the card inside the FlowLayoutPanel
                            flpBorrowingRecords.Controls.Add(card);
                        }
                    }
                }

                // Update summary cards
                lblBorrowedValue.Text = borrowedCount.ToString();
                lblDueSoonValue.Text = dueSoonCount.ToString();
                lblOverdueValue.Text = overdueCount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void lblDueSoonValue_Click(object sender, EventArgs e)
        {

        }
    }
}
