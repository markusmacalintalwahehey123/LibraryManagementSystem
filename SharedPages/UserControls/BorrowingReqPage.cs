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
    public partial class BorrowingReqPage : UserControl
    {
        public BorrowingReqPage()
        {
            InitializeComponent();
        }
        public void LoadRequests(string search = "")
        {
            // Check acc role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                return;
            }

            // Clear previous request records
            dgvBorrowingReq.Rows.Clear();

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve and search borrowing requests
                    string query = @"SELECT borrowing_requests.request_id,
                accounts.full_name,
                books.title,
                borrowing_requests.request_date,
                borrowing_requests.status
                FROM borrowing_requests
                INNER JOIN accounts
                ON borrowing_requests.account_id = accounts.account_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id
                WHERE (borrowing_requests.request_id LIKE @search
                OR accounts.full_name LIKE @search
                OR books.title LIKE @search
                OR borrowing_requests.status LIKE @search)
                ORDER BY (borrowing_requests.status = 'Pending') DESC,
                request_id DESC";

                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@search", "%" + search + "%");

                    MySqlDataReader reader = command.ExecuteReader();

                    // Retrieve request information
                    while (reader.Read())
                    {
                        int requestID = reader.GetInt32("request_id");
                        string studentName = reader.GetString("full_name");
                        string title = reader.GetString("title");
                        DateTime requestDate = reader.GetDateTime("request_date");
                        string status = reader.GetString("status");

                        // Display action buttons for pending requests
                        if (status == "Pending")
                        {
                            dgvBorrowingReq.Rows.Add(requestID, studentName,
                                title, requestDate.ToString("MMM dd, yyyy"),
                                status, "Approve", "Reject");
                        }
                        else
                        {
                            dgvBorrowingReq.Rows.Add(requestID, studentName,
                                title, requestDate.ToString("MMM dd, yyyy"),
                                status, "-", "-");
                        }
                    }

                    reader.Close();

                    dgvBorrowingReq.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Handle clicks on the Approve and Reject buttons inside the DGV
        private void dgvBorrowingReq_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check account role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                return;
            }

            // Ignore column headers
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            // Get the request status
            string status = Convert.ToString(
                dgvBorrowingReq.Rows[e.RowIndex].Cells["colStats"].Value)?? "";

            // Only pending requests can be processed
            if (status != "Pending")
            {
                return;
            }

            // Get the selected request ID
            int requestID = Convert.ToInt32(
                dgvBorrowingReq.Rows[e.RowIndex].Cells["colReqID"].Value);

            // Check if Approve button was clicked
            if (dgvBorrowingReq.Columns[e.ColumnIndex].Name == "colbtnApprove")
            {
                ApproveRequest(requestID);
            }
            else if (dgvBorrowingReq.Columns[e.ColumnIndex].Name == "colbtnReject")
            {
                RejectRequest(requestID);
            }
        }
        private void ApproveRequest(int requestID)
        {
            // Confirm approval and book issuance
            DialogResult result = MessageBox.Show(
                "Approve this request and issue the book?",
                "Approve Request",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Start database transaction
                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        // Update request status
                        string approveQuery = @"UPDATE borrowing_requests
                        SET status = 'Approved'
                        WHERE request_id = @requestID
                        AND status = 'Pending'";

                        MySqlCommand approveCommand =
                            new MySqlCommand(approveQuery, connection, transaction);

                        approveCommand.Parameters.AddWithValue(
                            "@requestID", requestID);

                        int updatedRows = approveCommand.ExecuteNonQuery();

                        if (updatedRows == 0)
                        {
                            transaction.Rollback();

                            MessageBox.Show("This request is no longer pending.");
                            return;
                        }

                        // Deduct available book quantity
                        string quantityQuery = @"UPDATE books
                        INNER JOIN borrowing_requests
                        ON books.book_id = borrowing_requests.book_id
                        SET books.available_quantity =
                            books.available_quantity - 1
                        WHERE borrowing_requests.request_id = @requestID
                        AND books.status = 'Active'
                        AND books.available_quantity > 0";

                        MySqlCommand quantityCommand =
                            new MySqlCommand(quantityQuery, connection, transaction);

                        quantityCommand.Parameters.AddWithValue(
                            "@requestID", requestID);

                        int updatedQty = quantityCommand.ExecuteNonQuery();

                        if (updatedQty == 0)
                        {
                            transaction.Rollback();

                            MessageBox.Show("This book is currently unavailable.");
                            return;
                        }

                        // Create borrowing record with a 7-day due date
                        string borrowQuery = @"INSERT INTO borrowing_records
                        (request_id, borrow_date, due_date, status)
                        VALUES (@requestID, NOW(),
                        DATE_ADD(CURDATE(), INTERVAL 7 DAY), 'Borrowed')";

                        MySqlCommand borrowCommand =
                            new MySqlCommand(borrowQuery, connection, transaction);

                        borrowCommand.Parameters.AddWithValue(
                            "@requestID", requestID);

                        borrowCommand.ExecuteNonQuery();

                        // Save all database changes
                        transaction.Commit();
                    }
                }

                MessageBox.Show("Borrowing request approved successfully.");

                // Refresh pending requests
                LoadRequests(txtSearchBR.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void RejectRequest(int requestID)
        {
            // Confirm rejection
            DialogResult result = MessageBox.Show(
                "Are you sure you want to reject this request?",
                "Reject Request",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Update request status
                    string query = @"UPDATE borrowing_requests
                    SET status = 'Rejected'
                    WHERE request_id = @requestID
                    AND status = 'Pending'";

                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@requestID", requestID);

                    int updatedRows = command.ExecuteNonQuery();

                    if (updatedRows > 0)
                    {
                        MessageBox.Show("Borrowing request rejected successfully.");

                        // Refresh pending requests
                        LoadRequests(txtSearchBR.Text.Trim());
                    }
                    else
                    {
                        MessageBox.Show("This request is no longer pending.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtSearchBR_TextChanged(object sender, EventArgs e)
        {
            // Search borrowing requests while typing
            LoadRequests(txtSearchBR.Text.Trim());
        }
    }
}
