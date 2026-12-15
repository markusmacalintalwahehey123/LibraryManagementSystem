using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LibraryManagementSystem.Database;
using LibraryManagementSystem.Security;
using LibraryManagementSystem.Session;
using MySqlConnector;

namespace SuperAdmin_Form.SA_Pages.UserControls
{
    public partial class RegAdminPage : UserControl
    {
        public RegAdminPage()
        {
            InitializeComponent();
        }

        private void lblFN_Click(object sender, EventArgs e)
        {

        }

        private void btnRegA_Click(object sender, EventArgs e)
        {
            string fullName = txtFNadmin.Text.Trim();
            string username = txtUNRegAdmin.Text.Trim();
            string password = txtPassRegAdmin.Text;
            string confirmPassword = txtCPRegAdmin.Text;

            if (AccountSession.role != "Super Admin")
            {
                MessageBox.Show("Access denied.");
                return;
            }

            if (fullName == "" || username == "" ||
                password == "" || confirmPassword == "")
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            try
            {
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM accounts WHERE username = @username";

                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@username", username);

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Username already exists.");
                        return;
                    }

                    string hashedPassword = PasswordSecurityHash.HashPassword(password);

                    string insertQuery = "INSERT INTO accounts (full_name, username, password_hash, role, status) VALUES (@fullName, @username, @password, @role, @status)";

                    MySqlCommand insertCommand = new MySqlCommand(insertQuery, connection);

                    insertCommand.Parameters.AddWithValue("@fullName", fullName);
                    insertCommand.Parameters.AddWithValue("@username", username);
                    insertCommand.Parameters.AddWithValue("@password", hashedPassword);
                    insertCommand.Parameters.AddWithValue("@role", "Admin");
                    insertCommand.Parameters.AddWithValue("@status", "Active");

                    insertCommand.ExecuteNonQuery();

                    MessageBox.Show("Admin registered successfully.");

                    txtFNadmin.Clear();
                    txtUNRegAdmin.Clear();
                    txtPassRegAdmin.Clear();
                    txtCPRegAdmin.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
