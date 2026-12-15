using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LibraryManagementSystem.Database; // Access the database connection class
using LibraryManagementSystem.Session; // Access the currently logged-in account
using MySqlConnector; // Access MySQL database commands

namespace SuperAdmin_Form.SA_Pages.UserControls
{
    public partial class ViewAllAccPage : UserControl
    {
        public ViewAllAccPage()
        {
            InitializeComponent();
        }
        // Retrieve and display registered accounts
        private void LoadAccounts()
        {
            // Only allow Super Admin to view all accounts
            if (AccountSession.role != "Super Admin")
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

                    // Retrieve account information without passwords
                    string query = "SELECT account_id, student_id, full_name, username, role, status FROM accounts ORDER BY account_id ASC";

                    // Prepare the SQL command
                    MySqlCommand command = new MySqlCommand(query, connection);

                    // Retrieve the account records
                    MySqlDataReader reader = command.ExecuteReader();

                    // Read each account record
                    while (reader.Read())
                    {
                        int accountID = reader.GetInt32("account_id");
                        // Convert Stud ID to text and handle null values
                        string studentID = reader["student_id"].ToString() ?? "";
                        string fullName = reader.GetString("full_name");
                        string username = reader.GetString("username");
                        string role = reader.GetString("role");
                        string status = reader.GetString("status");

                        // Display a dash if the account has no Student ID
                        if (studentID == "")
                        {
                            studentID = "-";
                        }

                        // Add the account information to the DataGridView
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

        private void btnViewAllAcc_Click(object sender, EventArgs e)
        {

        }

        private void ViewAllAccPage_VisibleChanged(object sender, EventArgs e)
        {
            // Check if the View All Accounts page is visible
            if (this.Visible)
            {
                // Retrieve and display the latest account records
                LoadAccounts();
            }
        }

        private void dgvAccList_SelectionChanged(object sender, EventArgs e)
        {
            // Disable both buttons by default
            btnReactivate.Enabled = false;
            btnDeactAcc.Enabled = false;

            // Only allow Super Admin to manage accounts
            if (AccountSession.role != "Super Admin")
            {
                return;
            }

            // Check if an account row is selected
            if (dgvAccList.SelectedRows.Count == 0)
            {
                return;
            }

            // Get the selected account row
            DataGridViewRow selectedRow = dgvAccList.SelectedRows[0];

            // Get the account type and status
            string role = Convert.ToString(selectedRow.Cells["colAccType"].Value) ?? "";
            string status = Convert.ToString(selectedRow.Cells["colStats"].Value) ?? "";

            // Prevent modification of the Super Admin account
            if (role == "Super Admin")
            {
                return;
            }

            // Enable Deactivate if the account is active
            if (status == "Active")
            {
                btnDeactAcc.Enabled = true;
            }
            // Enable Reactivate if the account is disabled
            else if (status == "Disabled")
            {
                btnReactivate.Enabled = true;
            }
        }

        private void btnDeactAcc_Click(object sender, EventArgs e)
        {
            // Check if the logged-in account is Super Admin
            if (AccountSession.role != "Super Admin")
            {
                MessageBox.Show("Access denied.");
                return;
            }

            // Check if an account is selected
            if (dgvAccList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            // Get the selected account ID
            int accountID = Convert.ToInt32(
                dgvAccList.SelectedRows[0].Cells["colAccID"].Value);

            // Confirm account deactivation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate this account?",
                "Deactivate Account",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Establish a database connection
                    using (MySqlConnection connection = DatabaseConnection.GetConnection())
                    {
                        connection.Open();

                        // Disable the selected account except Super Admin
                        string query = "UPDATE accounts SET status = 'Disabled' WHERE account_id = @accountID AND role != 'Super Admin' AND status = 'Active'";

                        // Prepare the SQL command
                        MySqlCommand command = new MySqlCommand(query, connection);

                        // Assign the selected account ID
                        command.Parameters.AddWithValue("@accountID", accountID);

                        // Execute the UPDATE statement
                        int affectedRows = command.ExecuteNonQuery();

                        // Check if the account was updated
                        if (affectedRows > 0)
                        {
                            MessageBox.Show("Account deactivated successfully.");

                            // Refresh the account list
                            LoadAccounts();
                        }
                        else
                        {
                            MessageBox.Show("This account cannot be deactivated.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Display an error if deactivation fails
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnReactivate_Click(object sender, EventArgs e)
        {
            // Only allow Super Admin to reactivate accounts
            if (AccountSession.role != "Super Admin")
            {
                MessageBox.Show("Access denied.");
                return;
            }

            // Check if an account is selected
            if (dgvAccList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            // Get the selected account ID
            int accountID = Convert.ToInt32(
                dgvAccList.SelectedRows[0].Cells["colAccID"].Value);

            // Confirm account reactivation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to reactivate this account?",
                "Reactivate Account",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Establish a database connection
                    using (MySqlConnection connection = DatabaseConnection.GetConnection())
                    {
                        connection.Open();

                        // Change the disabled account status to Active
                        string query = "UPDATE accounts SET status = 'Active' WHERE account_id = @accountID AND role != 'Super Admin' AND status = 'Disabled'";

                        // Prepare the SQL command
                        MySqlCommand command = new MySqlCommand(query, connection);

                        // Assign the selected account ID
                        command.Parameters.AddWithValue("@accountID", accountID);

                        // Execute the UPDATE statement
                        int affectedRows = command.ExecuteNonQuery();

                        // Check if the account was updated
                        if (affectedRows > 0)
                        {
                            MessageBox.Show("Account reactivated successfully.");

                            // Refresh the account list
                            LoadAccounts();
                        }
                        else
                        {
                            MessageBox.Show("This account cannot be reactivated.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Display an error if reactivation fails
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
