using System;
using System.Data.SqlClient;

namespace PharmStore
{
    class Connect
    {
        //MySqlConnection cnn = new MySqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\PharmData.mdf;Integrated Security=True");
        //SqlConnection cnn = new SqlConnection("Server = localhost;uid=TESTER;password=T54321;database=pharmstore;charset=utf8;convertzerodatetime=true;");
        SqlConnection cnn = new SqlConnection(@"Data Source = (localdb)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Store.mdf;Integrated Security=True");
        SqlConnection cn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|bhole.mdf;Integrated Security=True");

        public String getstr()
        {
            //Data Source = (localdb)\v11.0; Initial Catalog = master; Integrated Security = True; Connect Timeout = 30; Encrypt = False; TrustServerCertificate = True; ApplicationIntent = ReadWrite; MultiSubnetFailover = False
            //return "Server = localhost;uid=TESTER;password=T54321;database=pharmstore;charset=utf8;convertzerodatetime=true;";
            return @"Data Source = (localdb)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Store.mdf;Integrated Security=True";

        }

        public SqlConnection con()
        {
            return this.cn;
        }

        public SqlConnection connect()
        {
            return this.cnn;
        }
    }
}
