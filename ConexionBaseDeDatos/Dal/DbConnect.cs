using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConexionBaseDeDatos.Dal
{
    public class DbConnect
    {
        public SqlConnection Dbconexion { get; }
        string connectionString = "Data Source=46.183.118.102,54321;" +
                                      "Initial Catalog=SergiEmployee;" +
                                      "User ID=sa;" +
                                      "Password=Sql#123456789;";
        public DbConnect()
        {
            Dbconexion = new SqlConnection(connectionString);
        }

        public void Open()
        {
            try
            {
                Dbconexion.Open();
            }
            catch (Exception ex)
            {
            }
        }

        public void Close()
        {
            try
            {
                Dbconexion.Close();
            }
            catch (Exception ex)
            {
            }
        }
    }

}
