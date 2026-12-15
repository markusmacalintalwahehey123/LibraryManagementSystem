using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector; //para ma use natin MySqlConnection to connect MariaDb/MySql

namespace LibraryManagementSystem.Database
{
    public class DatabaseConnection
    {
        // Stores the details needed to connect to the libro_db (db name natin) database
        private static string connectionString =
            "Server=localhost;Port=3306;Database=libro_db;User ID=root;Password=;";

        public static MySqlConnection GetConnection() //ito ung method na ginagamit when another file needs a db connection
        {
            //nag crecreate to ng connection using ung details na prinovide natin which is the under connectionSting
            MySqlConnection connection =
                new MySqlConnection(connectionString);

            return connection; //babalik niya ung na create na connection sa file na nag request
        }
    }
}