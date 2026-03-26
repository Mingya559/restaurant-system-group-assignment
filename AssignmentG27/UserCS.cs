using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentG27
{
    internal class UserCS
    {
        private int userID;
        private string username, password, role;
        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());

        public UserCS() { }

        public UserCS(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        public string getRole()
        {
            bool found = false;
            con.Open();

            SqlCommand cmd1 = new SqlCommand("select count(*) from [user] where user_name=@un and user_password=@up", con);
            cmd1.Parameters.AddWithValue("@un", username);
            cmd1.Parameters.AddWithValue("@up", password);

            int count = Convert.ToInt32(cmd1.ExecuteScalar());
            if (count > 0)
            {
                SqlCommand cmd = new SqlCommand("select user_type from [user] where user_name=@un and user_password=@up", con);
                cmd.Parameters.AddWithValue("@un", username);
                cmd.Parameters.AddWithValue("@up", password);

                role = cmd.ExecuteScalar().ToString();
                found = true;
            }
            con.Close();
            if (found) return role;
            return null;
        }

        public int getID()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select user_id from [user] where user_name=@un and user_password=@up", con);
            cmd.Parameters.AddWithValue("@un", username);
            cmd.Parameters.AddWithValue("@up", password);

            userID = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return userID;
        }
    }
}
