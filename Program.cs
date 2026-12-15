
namespace SuperAdmin_Form
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            

            //this is where i test

            Application.Run(new LogIn_Form.LogIn_Form());
            //Application.Run(new SuperAdminMain());
            //Application.Run(new SuperAdmin_Form.Admin.AdminMain());
            //Application.Run(new LibraryManagementSystem.User.UserMain());


       
        }
    }
}