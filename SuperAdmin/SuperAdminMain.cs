using LibraryManagementSystem.Session;
using SuperAdmin_Form.Admin;
using SuperAdmin_Form.SA_Pages.UserControls;
using SuperAdmin_Form.SuperAdmin.UserControls;

namespace SuperAdmin_Form
{
    public partial class SuperAdminMain : Form
    {
        public SuperAdminMain()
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

            // Show Dashboard when the system start
            ucDashboardPage.Visible = true;
            ucDashboardPage.BringToFront();
            ucDashboardPage.LoadDashboard();
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {

        }

        private void dvgRecentActivity_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_dashboard_Click(object sender, EventArgs e)
        {
            ucManageBooksPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegAdminPage.Visible = false;
            ucRegUserPage.Visible = false;
            ucViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucDashboardPage.Visible = true;
            ucDashboardPage.BringToFront();
            ucDashboardPage.LoadDashboard();
        }


        private void btnManageBooks_Click(object sender, EventArgs e)
        {
            ucDashboardPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegAdminPage.Visible = false;
            ucRegUserPage.Visible = false;
            ucViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucManageBooksPage.Visible = true;
            ucManageBooksPage.BringToFront();
            ucManageBooksPage.LoadCategories(); // Load book categories from the database
            ucManageBooksPage.LoadBooks(); // loas the book recs sa mngbooks
            ucManageBooksPage.ResetBookInputs(); // clear inpput fields 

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
        private void lblUserRole_Click(object sender, EventArgs e)
        {

        }



        private void ucDashboardPage_Load(object sender, EventArgs e)
        {

        }


        private void btnBorrowingMgt_Click(object sender, EventArgs e)
        {
            pnlBorrowingSubmenu.Visible = !pnlBorrowingSubmenu.Visible;

            if (pnlBorrowingSubmenu.Visible == true)
            {

                btnSettings.Location = new Point(0, 370); //move setting downward pra magkaron space

            }
            else
            {

                btnSettings.Location = new Point(0, 234); // rerturn setins sa orig poosition
            }
            pnlSettingsSubmenu.Location = new Point(30, btnSettings.Bottom);// laagy ung submenu undrthe settings btn
        }

        private void btnBorrowingReq_Click(object sender, EventArgs e)
        {
            ucDashboardPage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegAdminPage.Visible = false;
            ucRegUserPage.Visible = false;
            ucViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucBorrowingReqPage.Visible = true;
            ucBorrowingReqPage.BringToFront();
            ucBorrowingReqPage.LoadRequests();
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

                pnlSettingsSubmenu.Visible = false; // Keep the  submenu hidden when the button is clicked ulit
            }
        }

        private void btnReturns_Click(object sender, EventArgs e)
        {
            ucDashboardPage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucOverduePage.Visible = false;
            ucRegAdminPage.Visible = false;
            ucRegUserPage.Visible = false;
            ucViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucReturnsPage.Visible = true;
            ucReturnsPage.BringToFront();
            ucReturnsPage.LoadReturns();
        }

        private void btnOverdue_Click(object sender, EventArgs e)
        {
            ucDashboardPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucRegAdminPage.Visible = false;
            ucRegUserPage.Visible = false;
            ucViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucOverduePage.Visible = true;
            ucOverduePage.BringToFront();
            ucOverduePage.LoadOverdue();
        }

        private void lblSystemName_Click(object sender, EventArgs e)
        {

        }

        private void btnRegAdmin_Click(object sender, EventArgs e)
        {
            ucDashboardPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucRegUserPage.Visible = false;
            ucViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucRegAdminPage.Visible = true;
            ucRegAdminPage.BringToFront();
        }

        private void btnManageAccounts_Click(object sender, EventArgs e)
        {
            pnlManageAccountsSubmenu.Visible = !pnlManageAccountsSubmenu.Visible;

            if (pnlManageAccountsSubmenu.Visible == true)
            {
                pnlSettingsSubmenu.Height = 225;
                pnlManageAccountsSubmenu.Location = new Point(0, 45);
                btnChangePass.Location = new Point(0, 180);
            }
            else
            {
                pnlSettingsSubmenu.Height = 90;
                btnChangePass.Location = new Point(0, 45);
            }
        }

        private void btnRegStud_Click(object sender, EventArgs e)
        {
            ucDashboardPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucRegAdminPage.Visible = false;
            ucViewAllAccPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucRegUserPage.Visible = true;
            ucRegUserPage.BringToFront();
        }

        private void btnViewAllAcc_Click(object sender, EventArgs e)
        {
            ucDashboardPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucRegAdminPage.Visible = false;
            ucRegUserPage.Visible = false;
            ucChangePassPage.Visible = false;

            ucViewAllAccPage.Visible = true;
            ucViewAllAccPage.BringToFront();
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            ucDashboardPage.Visible = false;
            ucBorrowingReqPage.Visible = false;
            ucReturnsPage.Visible = false;
            ucOverduePage.Visible = false;
            ucManageBooksPage.Visible = false;
            ucRegAdminPage.Visible = false;
            ucRegUserPage.Visible = false;
            ucViewAllAccPage.Visible = false;

            ucChangePassPage.Visible = true;
            ucChangePassPage.BringToFront();
        }
    }
}
