using LibraryManagementSystem.Session;
using SuperAdmin_Form.SA_Pages.UserControls;
using SuperAdmin_Form.SuperAdmin.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SuperAdmin_Form.Admin
{
    public partial class AdminMain : Form
    {
        public AdminMain()
        {
            InitializeComponent();

            // Hide the Borrowing Management /settings dropdown.. panel
            pnlBorrowingSubmenu.Visible = false;
            pnlSettingsSubmenu.Visible = false;

            // Set Settings to its collapsed position
            btnSettings.Location = new System.Drawing.Point(0, 234);

            // Hide the other pages
            ucManageBooksPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;

            // Show Dashboard when the system starts
            ucadminDashboardPage.Visible = true;
            ucadminDashboardPage.BringToFront();
            ucadminDashboardPage.LoadDashboard();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            pnlSettingsSubmenu.Visible = !pnlSettingsSubmenu.Visible;

            if (pnlSettingsSubmenu.Visible == true)
            {

                pnlSettingsSubmenu.Location = new Point(30, btnSettings.Bottom);

            }
            else
            {

                pnlSettingsSubmenu.Visible = false;
            }

        }

        private void btnBorrowingMgt_Click(object sender, EventArgs e)
        {
            pnlBorrowingSubmenu.Visible = !pnlBorrowingSubmenu.Visible;

            if (pnlBorrowingSubmenu.Visible == true)
            {

                btnSettings.Location = new Point(0, 370);

            }
            else
            {

                btnSettings.Location = new Point(0, 234);
            }
            pnlSettingsSubmenu.Location = new Point(30, btnSettings.Bottom);
        }

        private void btnManageBooks_Click(object sender, EventArgs e)
        {
            ucadminDashboardPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegUserPage.Visible = false;
            ucadminViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucManageBooksPage.Visible = true;
            ucManageBooksPage.BringToFront();
            ucManageBooksPage.LoadCategories();
            ucManageBooksPage.LoadBooks();// Load the registered books
            ucManageBooksPage.ResetBookInputs();
        }

        private void btnManageAccounts_Click(object sender, EventArgs e)
        {
            pnlManageAccountsSubmenu.Visible = !pnlManageAccountsSubmenu.Visible;

            if (pnlManageAccountsSubmenu.Visible == true)
            {
                pnlSettingsSubmenu.Height = 180;
                pnlManageAccountsSubmenu.Location = new Point(0, 45);
                btnChangePass.Location = new Point(0, 135);
            }
            else
            {
                pnlSettingsSubmenu.Height = 90;
                btnChangePass.Location = new Point(0, 45);
            }
        }

        private void btn_dashboard_Click(object sender, EventArgs e)
        {
            ucManageBooksPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegUserPage.Visible = false;
            ucadminViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucadminDashboardPage.Visible = true;
            ucadminDashboardPage.BringToFront();
            ucadminDashboardPage.LoadDashboard();
        }

        private void btnBorrowingReq_Click(object sender, EventArgs e)
        {
            ucadminDashboardPage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegUserPage.Visible = false;
            ucadminViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucBorrowingReqPage.Visible = true;
            ucBorrowingReqPage.BringToFront();
            ucBorrowingReqPage.LoadRequests();
        }

        private void btnReturns_Click(object sender, EventArgs e)
        {
            ucadminDashboardPage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegUserPage.Visible = false;
            ucadminViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucReturnsPage.Visible = true;
            ucReturnsPage.BringToFront();
            ucReturnsPage.LoadReturns();
        }

        private void btnDue_Click(object sender, EventArgs e)
        {
            ucadminDashboardPage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucRegUserPage.Visible = false;
            ucadminViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucOverduePage.Visible = true;
            ucOverduePage.BringToFront();
            ucOverduePage.LoadOverdue();
        }

        private void btnRegStud_Click(object sender, EventArgs e)
        {
            ucadminDashboardPage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucadminViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucRegUserPage.Visible = true;
            ucRegUserPage.BringToFront();
        }

        private void btnViewAllAcc_Click(object sender, EventArgs e)
        {
            ucadminDashboardPage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegUserPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucadminViewAllAccPage.Visible = true;
            ucadminViewAllAccPage.BringToFront();
            ucadminViewAllAccPage.LoadAccounts(); //para iload ung registered stud accc
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            ucadminDashboardPage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegUserPage.Visible = false;
            ucadminViewAllAccPage.Visible = false;

            ucChangePassPage.Visible = true;
            ucChangePassPage.BringToFront();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to logout?",
            "Logout",
            MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                AccountSession.ClearSession();
                this.Close();
            }
        }
    }
}
