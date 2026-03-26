using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentG27
{
    internal class FormSettings
    {
        private int userID;
        private string theme;
        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());

        public string Theme { get => theme; }

        public FormSettings(int user_id)
        {
            userID = user_id;
            con.Open();
            SqlCommand cmd = new SqlCommand("select theme from [user] where user_id=@uid", con);
            cmd.Parameters.AddWithValue("@uid", user_id);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
                this.theme = rd.GetString(0);
            rd.Close();
            con.Close();
        }

        public void updateTheme(string newTheme)
        {
            con.Open();
            theme = newTheme;
            SqlCommand cmd = new SqlCommand("update [user] set theme=@nt where user_id=@uid", con);
            cmd.Parameters.AddWithValue("@nt", newTheme);
            cmd.Parameters.AddWithValue("@uid", userID);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
