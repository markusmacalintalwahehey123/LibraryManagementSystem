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
    public partial class ReturnsPage : UserControl
    {
        public ReturnsPage()
        {
            InitializeComponent();
        }
        public void LoadReturns(string search = "")
        {
            // Check account role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                return;
            }

            // Clear previous records
            dgvReturns.Rows.Clear();

            try
            {
                // Connect to the database
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Retrieve submitted return requests
                    string query = @"SELECT borrowing_records.borrow_id,
                accounts.full_name,
                books.title,
                borrowing_records.borrow_date,
                return_requests.status
                FROM return_requests
                INNER JOIN borrowing_records
                ON return_requests.borrow_id =
                   borrowing_records.borrow_id
                INNER JOIN borrowing_requests
                ON borrowing_records.request_id =
                   borrowing_requests.request_id
                INNER JOIN accounts
                ON borrowing_requests.account_id =
                   accounts.account_id
                INNER JOIN books
                ON borrowing_requests.book_id = books.book_id
                WHERE (
                    borrowing_records.borrow_id LIKE @search
                    OR accounts.full_name LIKE @search
                    OR books.title LIKE @search
                    OR return_requests.status LIKE @search
                )
                ORDER BY
                (return_requests.status = 'Pending') DESC,
                return_requests.return_request_id DESC";

                    MySqlCommand command =
                        new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@search", "%" + search + "%");

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Get return information
                            int borrowID =
                                reader.GetInt32("borrow_id");

                            string studentName =
                                reader.GetString("full_name");

                            string title =
                                reader.GetString("title");

                            DateTime borrowDate =
                                reader.GetDateTime("borrow_date");

                            string status =
                                reader.GetString("status");

                            // Display pending return requests
                            if (status == "Pending")
                            {
                                dgvReturns.Rows.Add(
                                    borrowID,
                                    studentName,
                                    title,
                                    borrowDate.ToString("MMM dd, yyyy"),
                                    status,
                                    "Record Return");
                            }
                            else
                            {
                                // Display completed return records
                                dgvReturns.Rows.Add(
                                    borrowID,
                                    studentName,
                                    title,
                                    borrowDate.ToString("MMM dd, yyyy"),
                                    status,
                                    "-");
                            }
                        }
                    }

                    // Remove automatic row selection
                    dgvReturns.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtSearchReturns_TextChanged(object sender, EventArgs e)
        {

            LoadReturns(txtSearchReturns.Text.Trim());// Search return records while typing
        }

        private void dgvReturns_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check account role
            if (AccountSession.role != "Super Admin" &&
                AccountSession.role != "Admin")
            {
                MessageBox.Show("Access denied.");
                return;
            }

            // Prevent clicking column headers
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            // Check if Record Return button was clicked
            if (dgvReturns.Columns[e.ColumnIndex].Name == "colbtnReturn")
            {
                // Get return request status
                string status = Convert.ToString(
                    dgvReturns.Rows[e.RowIndex].Cells["colStatsR"].Value) ?? "";

                // Prevent processing completed requests
                if (status != "Pending")
                {
                    return;
                }

                // Get the borrowing transaction ID
                int borrowID = Convert.ToInt32(
                    dgvReturns.Rows[e.RowIndex].Cells["colTransactionNo"].Value);

                RecordReturn(borrowID);
            }
        }
        private void RecordReturn(int borrowID)
        {
            // Confirm that the physical book was received
            DialogResult confirm = MessageBox.Show(
                "Have you received the physical book?",
                "Confirm Book Return",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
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
                        // Complete the return request
                        string returnQuery = @"UPDATE return_requests
                    SET status = 'Completed'
                    WHERE borrow_id = @borrowID
                    AND status = 'Pending'";

                        MySqlCommand returnCommand =
                            new MySqlCommand(returnQuery, connection, transaction);

                        returnCommand.Parameters.AddWithValue(
                            "@borrowID", borrowID);

                        int updatedRequest = returnCommand.ExecuteNonQuery();

                        if (updatedRequest == 0)
                        {
                            transaction.Rollback();

                            MessageBox.Show("This return request is no longer pending.");
                            return;
                        }

                        // Update borrowing status and actual return date
                        string borrowQuery = @"UPDATE borrowing_records
                    SET status = 'Returned',
                    return_date = NOW()
                    WHERE borrow_id = @borrowID
                    AND status = 'Borrowed'";

                        MySqlCommand borrowCommand =
                            new MySqlCommand(borrowQuery, connection, transaction);

                        borrowCommand.Parameters.AddWithValue(
                            "@borrowID", borrowID);

                        int updatedBorrow = borrowCommand.ExecuteNonQuery();

                        if (updatedBorrow == 0)
                        {
                            transaction.Rollback();

                            MessageBox.Show("Unable to update borrowing record.");
                            return;
                        }

                        // Restore one available copy
                        string quantityQuery = @"UPDATE books
                    INNER JOIN borrowing_requests
                    ON books.book_id = borrowing_requests.book_id
                    INNER JOIN borrowing_records
                    ON borrowing_requests.request_id =
                       borrowing_records.request_id
                    SET books.available_quantity =
                        books.available_quantity + 1
                    WHERE borrowing_records.borrow_id = @borrowID
                    AND books.available_quantity < books.total_quantity";

                        MySqlCommand quantityCommand =
                            new MySqlCommand(quantityQuery, connection, transaction);

                        quantityCommand.Parameters.AddWithValue(
                            "@borrowID", borrowID);

                        int updatedQty = quantityCommand.ExecuteNonQuery();

                        if (updatedQty == 0)
                        {
                            transaction.Rollback();

                            MessageBox.Show("Unable to restore book quantity.");
                            return;
                        }

                        // Save all database changes
                        transaction.Commit();
                    }
                }

                MessageBox.Show("Book returned successfully!");

                // Refresh return records
                LoadReturns(txtSearchReturns.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
