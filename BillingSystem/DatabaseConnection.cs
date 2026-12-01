
using MySql.Data.MySqlClient;

namespace BillingSystem
{
    internal class DatabaseConnection
    {
        private static string connectionString =
            "Server=192.168.100.41;" +
            "Port=3306;" +
            "Database=billingdb;" +
            "Uid=billing_user;" +
            "Pwd=BillingPass123!;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }

}
