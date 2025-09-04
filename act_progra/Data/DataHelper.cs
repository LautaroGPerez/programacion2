using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using act_progra.Properties;
using Microsoft.Data.SqlClient;

namespace act_progra.Data
{
    public class DataHelper
    {
        private static DataHelper _instance;
        private static SqlConnection _connection;

        private DataHelper()
        {
            _connection = new SqlConnection(Properties.Resources.BDConnection);
        }
        
        public static DataHelper GetInstance()
        {
            if (_instance == null)
            {
                _instance = new DataHelper();
            }
            return _instance;
        }

        public DataTable ExecuteSPQuery(string sp)
        {
            DataTable dt = new DataTable();
            try
            {
                _connection.Open();
                var cmd = new SqlCommand(sp, _connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = sp;
                dt.Load(cmd.ExecuteReader());
            }
            catch (SqlException)
            {
                dt = null;
            }
            finally
            { 
                _connection.Close();
            }
            return dt;
        }
    }
}
