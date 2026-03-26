using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentG27
{
    internal class CustomerCS
    {
        private int id;
        private string email, name, contact, username;
        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());

        public int Id { get => id; }

        public CustomerCS(int user_id)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select cus_id, cus_email, cus_name, cus_contact from customer where user_id=@uid", con);
            cmd.Parameters.AddWithValue("@uid", user_id);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                id = rd.GetInt32(0);
                email = rd.GetString(1);
                name = rd.GetString(2);
                contact = rd.GetString(3);
            }
            rd.Close();

            SqlCommand cmd2 = new SqlCommand("select user_name from [user] where user_id = @uid", con);
            cmd2.Parameters.AddWithValue("@uid", user_id);
            username = cmd2.ExecuteScalar().ToString();
            con.Close();
        }

        public ArrayList cusInformation(int cus_id)
        {
            int userID = 0;
            bool ci = false;
            ArrayList lst = new ArrayList();
            con.Open();
            SqlCommand cmd = new SqlCommand("select cus_id, cus_email, cus_name, cus_contact, user_id from customer where cus_id=@cid", con);
            cmd.Parameters.AddWithValue("@cid", cus_id);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                id = rd.GetInt32(0);
                email = rd.GetString(1);
                name = rd.GetString(2);
                contact = rd.GetString(3);
                userID = rd.GetInt32(4);
                ci = true;
            }
            rd.Close();

            SqlCommand cmd2 = new SqlCommand("select user_name from [user] where user_id=@uid", con);
            cmd2.Parameters.AddWithValue("@uid", userID);
            username = cmd2.ExecuteScalar().ToString();
            lst.Add(cus_id);
            lst.Add(name);
            lst.Add(username);
            lst.Add(email);
            lst.Add(contact);
            con.Close();
            return lst;
        }

        public static bool updateProfile(ArrayList cusInf)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("update customer set cus_name=@cn, cus_email=@ce, cus_contact=@cc where cus_id=@cid", con);
            cmd.Parameters.AddWithValue("@cn", cusInf[1]);
            cmd.Parameters.AddWithValue("@ce", cusInf[3]);
            cmd.Parameters.AddWithValue("@cc", cusInf[4]);
            cmd.Parameters.AddWithValue("@cid", cusInf[0]);
            int cs = cmd.ExecuteNonQuery();

            SqlCommand cmd2 = new SqlCommand("select user_id from customer where cus_id=@cid", con);
            cmd2.Parameters.AddWithValue("@cid", cusInf[0]);
            int userID = Convert.ToInt32(cmd2.ExecuteScalar());

            SqlCommand cmd3 = new SqlCommand("update [user] set user_name=@un where user_id=@uid", con);
            cmd3.Parameters.AddWithValue("@un", cusInf[2]);
            cmd3.Parameters.AddWithValue("@uid", userID);
            int us = cmd3.ExecuteNonQuery();
            con.Close();

            if (us > 0 || cs > 0)
                return true;
            return false;
        }

        public static bool newPassword(int cus_id, string pwd)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select user_id from customer where cus_id=@cid", con);
            cmd.Parameters.AddWithValue("@cid", cus_id);
            int userID = Convert.ToInt32(cmd.ExecuteScalar());

            SqlCommand cmd2 = new SqlCommand("update [user] set user_password=@pwd where user_id=@uid", con);
            cmd2.Parameters.AddWithValue("@pwd", pwd);
            cmd2.Parameters.AddWithValue("@uid", userID);
            int newPwd = cmd2.ExecuteNonQuery();
            con.Close();
            if (newPwd > 0) return true;
            return false;
        }
    }
}
