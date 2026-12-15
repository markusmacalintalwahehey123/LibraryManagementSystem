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
    public partial class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            InitializeComponent();
        }
        public void LoadDashboard()
        {
            // Check account role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                return;
            }

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Get total book copies
                    string totalQuery = @"SELECT IFNULL(SUM(total_quantity), 0)
                FROM books
                WHERE status = 'Active'";

                    MySqlCommand totalCommand =
                        new MySqlCommand(totalQuery, connection);

                    int totalBooks =
                        Convert.ToInt32(totalCommand.ExecuteScalar());

                    // Get avail book copies
                    string availQuery = @"SELECT IFNULL(SUM(available_quantity), 0)
                FROM books
                WHERE status = 'Active'";

                    MySqlCommand availCommand =
                        new MySqlCommand(availQuery, connection);

                    int availBooks =
                        Convert.ToInt32(availCommand.ExecuteScalar());

                    // Count pending borrowing requests
                    string pendingQuery = @"SELECT COUNT(*)
                FROM borrowing_requests
                WHERE status = 'Pending'";

                    MySqlCommand pendingCommand =
                        new MySqlCommand(pendingQuery, connection);

                    int pendingRequests =
                        Convert.ToInt32(pendingCommand.ExecuteScalar());

                    // Count overdue and unreturned books
                    string overdueQuery = @"SELECT COUNT(*)
                FROM borrowing_records
                WHERE status = 'Borrowed'
                AND due_date < CURDATE()";

                    MySqlCommand overdueCommand =
                        new MySqlCommand(overdueQuery, connection);

                    int overdueBooks =
                        Convert.ToInt32(overdueCommand.ExecuteScalar());

                    // Display the dashboard counters
                    lblTotalBooksValue.Text = totalBooks.ToString();
                    lblAvailBooksValue.Text = availBooks.ToString();
                    lblPendingValue.Text = pendingRequests.ToString();
                    lblOverdueValue.Text = overdueBooks.ToString();

                    // Load recent library activities
                    LoadRecentActivity();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
        public void LoadRecentActivity()
        {
            // Check account role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                return;
            }

            // Clear previous activity records
            dgvRecentActivity.Rows.Clear();

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Combine borrowing and return activities
                    string query = @"
                SELECT borrowing_requests.request_date AS activity_date,
                    accounts.full_name,
                    'Borrowing Requested' AS activity,
                    books.title
                FROM borrowing_requests
                INNER JOIN accounts
                ON borrowing_requests.account_id = accounts.account_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id

                UNION ALL

                SELECT borrowing_records.borrow_date,
                    accounts.full_name,
                    'Book Borrowed',
                    books.title
                FROM borrowing_records
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                   borrowing_requests.request_id
                INNER JOIN accounts
                ON borrowing_requests.account_id = accounts.account_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id

                UNION ALL

                SELECT return_requests.request_date,
                    accounts.full_name,
                    'Return Requested',
                    books.title
                FROM return_requests
                INNER JOIN borrowing_records
                ON return_requests.borrow_id =
                   borrowing_records.borrow_id
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                   borrowing_requests.request_id
                INNER JOIN accounts
                ON borrowing_requests.account_id = accounts.account_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id

                UNION ALL

                SELECT borrowing_records.return_date,
                    accounts.full_name,
                    'Book Returned',
                    books.title
                FROM borrowing_records
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                   borrowing_requests.request_id
                INNER JOIN accounts
                ON borrowing_requests.account_id = accounts.account_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id
                WHERE borrowing_records.status = 'Returned'
                AND borrowing_records.return_date IS NOT NULL

                ORDER BY activity_date DESC
                LIMIT 20";

                    MySqlCommand command =
                        new MySqlCommand(query, connection);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Get activity information
                            DateTime activityDate =
                                reader.GetDateTime("activity_date");

                            string studentName =
                                reader.GetString("full_name");

                            string activity =
                                reader.GetString("activity");

                            string title =
                                reader.GetString("title");

                            // Display activity in the DataGridView
                            dgvRecentActivity.Rows.Add(
                                activityDate.ToString("MMM dd, yyyy hh:mm tt"),
                                studentName,
                                activity,
                                title);
                        }
                    }

                    // Remove automatic row selection
                    dgvRecentActivity.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
