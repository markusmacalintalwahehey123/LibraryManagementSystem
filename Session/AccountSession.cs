using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Session
{
    internal class AccountSession
    {
        // para sa storing lang to 
        public static int accountID;
        public static string fullName = "";
        public static string username = "";
        public static string role = "";

        // ni rereset here ung saved acc info (wag kau ma-confused here, hindi to visible basta niki-clear lang nya)
        public static void ClearSession()
        {
            accountID = 0;
            fullName = "";
            username = "";
            role = "";
        }
    }
}
