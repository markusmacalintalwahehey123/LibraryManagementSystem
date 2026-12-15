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

namespace SuperAdmin_Form.Admin
{
    public partial class AdminViewAllAccPage : UserControl
    {
        public AdminViewAllAccPage()
        {
            InitializeComponent();
        }
        // Retrieve and display registered student accounts
        public void LoadAccounts()
        {
            // acc role
            if (AccountSession.role != "Admin")
            {
                dgvAccList.Rows.Clear();
                return;
            }

            try
            {
                // Clear previous records to prevent duplicate rows
                dgvAccList.Rows.Clear();

                // database connection
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    // Open the database connection
                    connection.Open();

                    // Retrieve student accounts only
                    string query = "SELECT account_id, student_id, full_name, username, role, status FROM accounts WHERE role = 'Student' ORDER BY account_id ASC";

                    // Prepare the SQL comms
                    MySqlCommand command = new MySqlCommand(query, connection);

                    // Retrieve the acc records
                    MySqlDataReader reader = command.ExecuteReader();

                    // Read each student account
                    while (reader.Read())
                    {
                        int accountID = reader.GetInt32("account_id");
                        string studentID = reader["student_id"].ToString() ?? "";
                        string fullName = reader.GetString("full_name");
                        string username = reader.GetString("username");
                        string role = reader.GetString("role");
                        string status = reader.GetString("status");

                        // Display a dash if there is no Stud ID
                        if (studentID == "")
                        {
                            studentID = "-";
                        }

                        // Add the acc info to the DataGridView
                        dgvAccList.Rows.Add(accountID, studentID,
                            fullName, username, role, status);
                    }

                    // Close the data reader
                    reader.Close();
                }

                // Remove the default row selection
                dgvAccList.ClearSelection();
            }
            catch (Exception ex)
            {
                // Display an error if loading fails
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
