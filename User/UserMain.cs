using SuperAdmin_Form.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LibraryManagementSystem.Session; 
using LibraryManagementSystem.Database;
using MySqlConnector;

namespace LibraryManagementSystem.User
{
    public partial class UserMain : Form
    {
        public UserMain()
        {
            InitializeComponent();

            // Hide the Borrowing Management /settings dropdown.. panel
            pnlSettingsSubmenu.Visible = false;

            // Show when the system starts para ito ung first page na makikita ni student
            ucbrowseBooksPage.Visible = true;
            ucbrowseBooksPage.BringToFront();

           
            this.Shown += UserMain_Shown; // kapag nag display na ung first page ito naman mag run, += (attach or add)

        }


        private void UserMain_Shown(object? sender, EventArgs e)
        {
            
            ucbrowseBooksPage.LoadCategories();// para madisplay book categ
            ucbrowseBooksPage.LoadBooks();// Load books after the form is displayed, nasa ucbrowsebooks ung method here cinacall lang natin
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
           //kapag nka hide submenu then show kung visible pede hide
            pnlSettingsSubmenu.Visible = !pnlSettingsSubmenu.Visible;

        }

        private void btnBrowseBooks_Click(object sender, EventArgs e)
        {

            // Hides the other pages before displaying Browse Books
            ucmyBorrowedBooksPage.Visible = false;
            ucrequestReturnPage.Visible = false;
            ucmyAccountPage.Visible = false;
            ucchangePassPage.Visible = false;

            ucbrowseBooksPage.Visible = true;
            ucbrowseBooksPage.BringToFront();
            // Reloads the book categ and book list whenever this page is opened
            ucbrowseBooksPage.LoadCategories();
            ucbrowseBooksPage.LoadBooks();

        }

        private void btnMyBorrowedBooks_Click(object sender, EventArgs e)
        {

            ucrequestReturnPage.Visible = false;
            ucmyAccountPage.Visible = false;
            ucchangePassPage.Visible = false;
            ucbrowseBooksPage.Visible = false;

            ucmyBorrowedBooksPage.Visible = true;
            ucmyBorrowedBooksPage.BringToFront();
            ucmyBorrowedBooksPage.LoadBorrowedBooks();
        }

        private void btnMyAcc_Click(object sender, EventArgs e)
        {
            ucmyBorrowedBooksPage.Visible = false;
            ucrequestReturnPage.Visible = false;
            ucchangePassPage.Visible = false;
            ucbrowseBooksPage.Visible = false;

            ucmyAccountPage.Visible = true;
            ucmyAccountPage.BringToFront();
            ucmyAccountPage.LoadMyAccount(); // para iLoad ung logged-in student's information nasa ucmyacc ntin code nicacall langrin natin toh to display
        }

        private void btnRequestReturn_Click(object sender, EventArgs e)
        {
            ucmyBorrowedBooksPage.Visible = false;
            ucmyAccountPage.Visible = false;
            ucchangePassPage.Visible = false;
            ucbrowseBooksPage.Visible = false;

            ucrequestReturnPage.Visible = true;
            ucrequestReturnPage.BringToFront();

            //same here loads lang din natin then ung method nasa usercontrol nila
            ucrequestReturnPage.LoadBorrowedBooks();
            ucrequestReturnPage.LoadReturnRequests();

        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            ucmyBorrowedBooksPage.Visible = false;
            ucmyAccountPage.Visible = false;
            ucrequestReturnPage.Visible = false;
            ucbrowseBooksPage.Visible = false;

            ucchangePassPage.Visible = true;
            ucchangePassPage.BringToFront();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to logout?",
            "Logout",
            MessageBoxButtons.YesNo);

            //kapag yes pinili ni user then eexecute nya to
            if (result == DialogResult.Yes)
            {
                AccountSession.ClearSession();
                this.Close(); //close nya dashboard return sa log in form
            }
        }
    }
}
