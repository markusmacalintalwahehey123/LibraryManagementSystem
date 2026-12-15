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

namespace SuperAdmin_Form.SA_Pages.UserControls
{
    public partial class OverduePage : UserControl
    {
        public OverduePage()
        {
            InitializeComponent();
        }
        public void LoadOverdue()
        {
            // Check acc role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                return;
            }

            // Clear previous recs
            dgvOverdue.Rows.Clear();

            try
            {
                // Connect to the Db
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve overdue and unreturned books
                    string query = @"SELECT borrowing_records.borrow_id,
                accounts.full_name,
                books.title,
                borrowing_records.borrow_date,
                borrowing_records.due_date,
                DATEDIFF(CURDATE(),
                    borrowing_records.due_date) AS days_overdue
                FROM borrowing_records
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                   borrowing_requests.request_id
                INNER JOIN accounts
                ON borrowing_requests.account_id =
                   accounts.account_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id
                WHERE borrowing_records.status = 'Borrowed'
                AND borrowing_records.due_date < CURDATE()
                ORDER BY borrowing_records.due_date ASC";

                    MySqlCommand command =
                        new MySqlCommand(query, connection);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Get overdue borrowing information
                            int borrowID =
                                reader.GetInt32("borrow_id");

                            string studentName =
                                reader.GetString("full_name");

                            string title =
                                reader.GetString("title");

                            DateTime borrowDate =
                                reader.GetDateTime("borrow_date");

                            DateTime dueDate =
                                reader.GetDateTime("due_date");

                            int daysOverdue =
                                reader.GetInt32("days_overdue");

                            // Create overdue status with number of days
                            string status =
                                "Overdue (" + daysOverdue + " day(s))";

                            // Display overdue records
                            dgvOverdue.Rows.Add(
                                borrowID,
                                studentName,
                                title,
                                borrowDate.ToString("MMM dd, yyyy"),
                                dueDate.ToString("MMM dd, yyyy"),
                                status);
                        }
                    }

                    // Remove automatic row selection
                    dgvOverdue.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
