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
    public partial class MyAccountPage : UserControl
    {
        public MyAccountPage()
        {
            InitializeComponent();
        }
        // Retrieve the loggedin students acc info
        public void LoadMyAccount()
        {
            // Clear the default account information
            lblFullName.Text = "-";
            lblAccountRole.Text = "-";
            lblAccountStatus.Text = "-";
            lblStudentIDValue.Text = "-";
            lblUsernameValue.Text = "-";

            // Check if a student is logged in
            if (AccountSession.accountID <= 0 || AccountSession.role != "Student")
            {
                return;
            }

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    
                    string query = "SELECT full_name, role, status, student_id, username FROM accounts WHERE account_id = @accountID AND role = 'Student'";

                    // Prepare SQL comms
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@accountID", AccountSession.accountID);

                    // Read the account information
                    MySqlDataReader reader = command.ExecuteReader();

                    if (reader.Read()) // Checks if an account record was found
                    {
                        // get ung FN,role,status and so on sa DB then display it
                        lblFullName.Text = reader.GetString("full_name");
                        lblAccountRole.Text = reader.GetString("role");
                        lblAccountStatus.Text = reader.GetString("status");
                        lblStudentIDValue.Text = reader.GetString("student_id");
                        lblUsernameValue.Text = reader.GetString("username");
                    }
                    else
                    {
                        MessageBox.Show("Account not found.");
                    }

                    // Close the data reader
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                // Display an error if loading fails
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
