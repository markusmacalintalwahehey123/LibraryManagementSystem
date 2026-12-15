using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Security
{
    internal class PasswordSecurityHash
    {
        public static string HashPassword(string password)
        {
            //ginagamit ung Bcrypt para mag create ng hashed version (meaning ung orig. na password hindi makikita pra syang randomize na ganun)
            string hashedPassword =
                BCrypt.Net.BCrypt.HashPassword(password);

            return hashedPassword;//rereturn lang ung hased pass para ma-store sa db
        }

        //itong method naman na to check lang if ung pass na in-enter ni user nag match ba sa saved hashed pass
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            //use bcrpt again para i-compare ung pass na nilagay sa saved hashed pass
            bool isValid =
                BCrypt.Net.BCrypt.Verify(password, hashedPassword);

            return isValid; //rereturn nya true (cuz boolean to) kung match pag hindi syempre false
        }
    }
}
