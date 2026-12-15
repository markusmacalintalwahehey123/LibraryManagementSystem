using LibraryManagementSystem.Database;// folder name to inside niya is class para ma-use natin ung db connection class 
using LibraryManagementSystem.Security;//ma-use natin ung class inside na nag checheck nung pass gamit ung BCrypt
using MySqlConnector; // para maexecute ung Mysql comms and connection
using LibraryManagementSystem.Session;// pra ma store n clear natin ung currently lpgged-in user's info
namespace LogIn_Form
{
    public partial class LogIn_Form : Form
    {
        public LogIn_Form()
        {
            InitializeComponent(); //loads forms design n controls
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            txtUsername.Focus();
        }

        private void lbl_libriary_Click(object sender, EventArgs e)
        {

        }
        // mag run to kapag ni-click ni user ung log in btn
        private void btn_Login_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim(); // get nya lang ung username na enter ni user.. then trim un ung reremove nya ung unahan and end na extra space 
            string password = txtPassword.Text;// get nya naman ung pass na eneter ni user

            if (username == "" || password == "") //check lang if empty ba
            {
                MessageBox.Show("Please enter your username and password.");

                return; //stop nya log in process if may empty
            }

            string role = ""; //empty to magkakaron laman to or mag rereceive ng acc's role kapag sucessful pag log in

            try //si try tell the program na irty iexecute ung instruction
            {
                //call nya ung getconnecton sa databaseconnection (ung nasa db folder natin) para makacreate ng connection gamit ung saved db details antin
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    //open dito para maka communicate sa database
                    connection.Open();

                    string query = "SELECT * FROM accounts WHERE username = @username"; //* retrives nya lahat ng info sa acc table natin, dat mag match din ung username, @username placeholder yan mening mareplace yan dun sa actua username

                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@username", username); //to ung actual username the send sa may @username placeholder

                    MySqlDataReader reader = command.ExecuteReader(); //sya mag execute nung sql query

                    if (reader.Read()) //check if ung query found an acc based sa entered username
                    {
                        string hashedPassword = reader.GetString("password_hash"); //get hashed pass sa db
                        string status = reader.GetString("status"); //get acc stats sa db

                        if (PasswordSecurityHash.VerifyPassword(password, hashedPassword))
                        {
                            if (status == "Active") //maka-log in kapag active pa ung acc
                            {
                                role = reader.GetString("role");

                                AccountSession.accountID = reader.GetInt32("account_id");
                                AccountSession.fullName = reader.GetString("full_name");
                                AccountSession.username = reader.GetString("username");
                                AccountSession.role = role;
                            }
                            else
                            {
                                MessageBox.Show("Your account is disabled.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }

                    reader.Close(); //close to after ma retrieve ung acc info
                }

                if (role == "Super Admin")
                {
                    this.Hide(); //hide log in form pag open SA

                    //creates the main page forSA
                    SuperAdmin_Form.SuperAdminMain superAdmin =
                        new SuperAdmin_Form.SuperAdminMain();

                    superAdmin.ShowDialog(); 

                    //clear na ung text boxes natin after iclose ung SA 
                    AccountSession.ClearSession(); 
                    txtUsername.Clear();
                    txtPassword.Clear();

                    this.Show();
                }
                else if (role == "Admin")
                {
                    this.Hide();

                    SuperAdmin_Form.Admin.AdminMain admin =
                        new SuperAdmin_Form.Admin.AdminMain();

                    admin.ShowDialog();

                    AccountSession.ClearSession();
                    txtUsername.Clear();
                    txtPassword.Clear();

                    this.Show();
                }
                else if (role == "Student")
                {
                    this.Hide();

                    LibraryManagementSystem.User.UserMain student =
                        new LibraryManagementSystem.User.UserMain();

                    student.ShowDialog();

                    AccountSession.ClearSession();
                    txtUsername.Clear();
                    txtPassword.Clear();

                    this.Show();
                } 
            }
            //handle unexpected error sa system
            catch (Exception ex) //ex here is variable name, exception class to na represent error while running
            {
                MessageBox.Show("Error: " + ex.Message);//display lang ng error, retrieves ung description sa error na nangyari
            }
        }
    }
}
