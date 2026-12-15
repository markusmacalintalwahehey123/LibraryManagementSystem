using LibraryManagementSystem.Database;
using LibraryManagementSystem.Security;
using LibraryManagementSystem.Session;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SuperAdmin_Form.SA_Pages.UserControls
{
    public partial class ChangePassPage : UserControl
    {
        public ChangePassPage()
        {
            InitializeComponent();
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            // Get the entered pass
            string currentPass = txtCurrentPass.Text;
            string newPass = txtNewPass.Text;
            string confirmPass = txtConfirmPas.Text;

            // Check if all fields ay kumpleto
            if (currentPass == "" || newPass == "" || confirmPass == "")
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            // Check if the new pass match
            if (newPass != confirmPass)
            {
                MessageBox.Show("New passwords do not match.");
                return;
            }

            // Check the minimum pass length
            if (newPass.Length < 8)
            {
                MessageBox.Show("Password must contain at least 8 characters.");
                return;
            }

            // Prevent using the same password
            if (currentPass == newPass)
            {
                MessageBox.Show("New password must be different from your current password.");
                return;
            }

            // Check the BCrypt password size limit
            if (System.Text.Encoding.UTF8.GetByteCount(newPass) > 72)
            {
                MessageBox.Show("New password is too long.");
                return;
            }

            // Check if an account is logged in
            if (AccountSession.accountID <= 0)
            {
                MessageBox.Show("Please log in first.");
                return;
            }

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve the current password hash
                    string query = "SELECT password_hash FROM accounts WHERE account_id = @accountID AND status = 'Active'";

                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@accountID", AccountSession.accountID);

                    string hashedPass = Convert.ToString(command.ExecuteScalar()) ?? "";

                    // Check if the active account exists
                    if (hashedPass == "")
                    {
                        MessageBox.Show("Active account not found.");
                        return;
                    }

                    // Verify the current password
                    if (!PasswordSecurityHash.VerifyPassword(currentPass, hashedPass))
                    {
                        MessageBox.Show("Incorrect current password.");
                        return;
                    }

                    // Hash the new password
                    string newHashedPass = PasswordSecurityHash.HashPassword(newPass);

                    // Update the password in the database
                    string updateQuery = "UPDATE accounts SET password_hash = @newPass WHERE account_id = @accountID AND status = 'Active' AND password_hash = @oldPass";

                    MySqlCommand updateCommand = new MySqlCommand(updateQuery, connection);

                    // Assign the SQL parameter values
                    updateCommand.Parameters.AddWithValue("@newPass", newHashedPass);
                    updateCommand.Parameters.AddWithValue("@accountID", AccountSession.accountID);
                    updateCommand.Parameters.AddWithValue("@oldPass", hashedPass);

                    // Execute the update and count the updated rows
                    int updatedRows = updateCommand.ExecuteNonQuery();

                    // Check if the password was updated
                    if (updatedRows > 0)
                    {
                        MessageBox.Show("Password changed successfully.");

                        // Clear the password fields
                        txtCurrentPass.Clear();
                        txtNewPass.Clear();
                        txtConfirmPas.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Failed to change password.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Display an error if the operation fails
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
