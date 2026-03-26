using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace AssignmentG27
{
    public class ManagerDatabaseHelper
    {
        // Database connection string
        private string connectionString = ConfigurationManager.ConnectionStrings["myCS"].ToString();

       
        private SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

       
        public int ExecuteNonQuery(string query, SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddRange(parameters);  
                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                con.Close();
                return rowsAffected;
            }
        }

        
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, con);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters); 
                }

                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                con.Open();
                dataAdapter.Fill(dataTable);  
                con.Close();
                return dataTable;
            }
        }
    }
}
