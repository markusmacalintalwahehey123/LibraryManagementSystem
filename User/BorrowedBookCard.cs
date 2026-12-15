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
    public partial class BorrowedBookCard : UserControl
    {
        public BorrowedBookCard()
        {
            InitializeComponent();
        }
        public void SetBookInfo(string title, string author,
        DateTime borrowDate, DateTime dueDate,
        DateTime? returnDate, string status)
        {
            // Display book information
            lblBookTitle.Text = title;
            lblAuthor.Text = author;
            lblBorrowDateValue.Text = borrowDate.ToString("MMM dd, yyyy"); //convert nya ung BD sa readable format
            lblBookStatus.Text = status;

            // Display due date or actual return date
            if (status == "Returned" && returnDate.HasValue)
            {
                lblDueDateTitle.Text = "Returned Date";
                lblDueDateValue.Text =
                    returnDate.Value.ToString("MMM dd, yyyy");
            }
            else
            {
                lblDueDateTitle.Text = "Due Date";
                lblDueDateValue.Text =
                    dueDate.ToString("MMM dd, yyyy");
            }

            // Changes the cards status colors depende sa book's borrowing status
            if (status == "Borrowed")
            {
                pnlStatusIndicator.BackColor =
                    Color.FromArgb(21, 62, 103);

                lblBookStatus.BackColor =
                    Color.FromArgb(234, 242, 251);

                lblBookStatus.ForeColor =
                    Color.FromArgb(21, 62, 103);
            }
            else if (status == "Due Soon")
            {
                pnlStatusIndicator.BackColor =
                    Color.FromArgb(213, 161, 36);

                lblBookStatus.BackColor =
                    Color.FromArgb(255, 244, 214);

                lblBookStatus.ForeColor =
                    Color.FromArgb(148, 98, 0);
            }
            else if (status == "Overdue")
            {
                pnlStatusIndicator.BackColor =
                    Color.FromArgb(185, 28, 28);

                lblBookStatus.BackColor =
                    Color.FromArgb(253, 226, 226);

                lblBookStatus.ForeColor =
                    Color.FromArgb(185, 28, 28);
            }
            else if (status == "Returned")
            {
                pnlStatusIndicator.BackColor =
                    Color.FromArgb(36, 107, 64);

                lblBookStatus.BackColor =
                    Color.FromArgb(232, 246, 236);

                lblBookStatus.ForeColor =
                    Color.FromArgb(36, 107, 64);
            }
        }

    }
}
