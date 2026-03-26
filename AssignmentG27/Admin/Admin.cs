
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentG27
{
    internal class Admin
    {
        private int id;
        private string username;
        private string password;
        private string theme;
        private string email;
        private string name;
        private string contact; 
        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ConnectionString);


        public Admin(int i)
        {
            id = i;
        }
        public int Id
        {
            get { return id; }
        }
        public string UserName
        {
            get { return username; }
            set { username = value; }
        }
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        public string Theme
        {
            get { return theme; }
            set { theme = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public string Contact
        {
            get { return contact; }
            set { contact = value; }
        }
        public static void ViewProfile(Admin a1)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand($"select user_name, user_password, theme, sta_email, sta_name, sta_contact from [user] u join staff s on u.user_id = s.user_id where u.user_id = @id", con);
            cmd.Parameters.AddWithValue("@id", a1.Id);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                a1.username = rd.GetString(0);
                a1.password = rd.GetString(1);
                a1.theme = rd.GetString(2);
                a1.email = rd.GetString(3);
                a1.name = rd.GetString(4);
                a1.contact = rd.GetString(5);
            }
            con.Close();

        }
        public string UpdateProfile()
        {
            string status;
            con.Open();
            SqlCommand cmd1 = new SqlCommand($"update [user] set user_name = @username , user_password = @password, theme = @theme where user_id = {id};", con);
            cmd1.Parameters.AddWithValue("@username", username);
            cmd1.Parameters.AddWithValue("@password", password);
            cmd1.Parameters.AddWithValue("@theme", theme);
            SqlCommand cmd2 = new SqlCommand($"update staff set sta_email = @email , sta_name =  @name , sta_contact = @contact where user_id = {id};", con);
            cmd2.Parameters.AddWithValue("@email", email);
            cmd2.Parameters.AddWithValue("@name", name);
            cmd2.Parameters.AddWithValue("@contact", contact);
            int i1 = cmd1.ExecuteNonQuery();
            int i2 = cmd2.ExecuteNonQuery();
            if (i1 != 0 && i2 != 0)
                status = "Update Successfully.";
            else
                status = "Unable to Update.";
            con.Close();
            return status;

        }
    }
}
