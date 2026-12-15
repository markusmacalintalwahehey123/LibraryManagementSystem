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
    public partial class RegUserPage : UserControl
    {
        public RegUserPage()
        {
            InitializeComponent();
        }

        private void btnRegStud_Click(object sender, EventArgs e)
        {
            string studentID = txtStudentID.Text.Trim();
            string fullName = txtFNstud.Text.Trim();
            string username = txtUNRegStud.Text.Trim();
            string password = txtPassRegStud.Text;
            string confirmPassword = txtCPRegStud.Text;

            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                MessageBox.Show("Access denied.");
                return;
            }

            if (studentID == "" || fullName == "" ||
                username == "" || password == "" ||
                confirmPassword == "")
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

                    // Check duplicate Student ID
                    string studentQuery = "SELECT COUNT(*) FROM accounts WHERE student_id = @studentID";

                    MySqlCommand studentCommand = new MySqlCommand(studentQuery, connection);

                    studentCommand.Parameters.AddWithValue("@studentID", studentID);

                    int studentCount = Convert.ToInt32(studentCommand.ExecuteScalar());

                    if (studentCount > 0)
                    {
                        MessageBox.Show("Student ID already exists.");
                        return;
                    }

                    // Check duplicate username
                    string usernameQuery = "SELECT COUNT(*) FROM accounts WHERE username = @username";

                    MySqlCommand usernameCommand = new MySqlCommand(usernameQuery, connection);

                    usernameCommand.Parameters.AddWithValue("@username", username);

                    int usernameCount = Convert.ToInt32(usernameCommand.ExecuteScalar());

                    if (usernameCount > 0)
                    {
                        MessageBox.Show("Username already exists.");
                        return;
                    }

                    string hashedPassword = PasswordSecurityHash.HashPassword(password);

                    string insertQuery = "INSERT INTO accounts (student_id, full_name, username, password_hash, role, status) VALUES (@studentID, @fullName, @username, @password, @role, @status)";

                    MySqlCommand insertCommand = new MySqlCommand(insertQuery, connection);

                    insertCommand.Parameters.AddWithValue("@studentID", studentID);
                    insertCommand.Parameters.AddWithValue("@fullName", fullName);
                    insertCommand.Parameters.AddWithValue("@username", username);
                    insertCommand.Parameters.AddWithValue("@password", hashedPassword);
                    insertCommand.Parameters.AddWithValue("@role", "Student");
                    insertCommand.Parameters.AddWithValue("@status", "Active");

                    insertCommand.ExecuteNonQuery();

                    MessageBox.Show("Student registered successfully.");

                    txtStudentID.Clear();
                    txtFNstud.Clear();
                    txtUNRegStud.Clear();
                    txtPassRegStud.Clear();
                    txtCPRegStud.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
