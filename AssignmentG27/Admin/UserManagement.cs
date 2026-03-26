using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentG27
{
    internal class UserManagement
    {
        private int id;
        private string username;
        private string acctype;
        private string theme;
        private string email;
        private string name;
        private string contact;
        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ConnectionString);
        public UserManagement(int i)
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
        public string AccType
        {
            get { return acctype; }
            set { acctype = value; }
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
        public static void ViewProfile(UserManagement al)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
            SELECT u.user_name, u.user_type, u.theme, 
                   c.cus_email, c.cus_name, c.cus_contact 
            FROM [user] u 
            LEFT JOIN customer c ON u.user_id = c.user_id 
            WHERE u.user_id = @id", con);
                cmd.Parameters.AddWithValue("@id", al.Id);

                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    al.username = rd.GetString(0);
                    al.acctype = rd.GetString(1);
                    al.theme = rd.GetString(2);
                    if (!rd.IsDBNull(3)) al.email = rd.GetString(3);
                    if (!rd.IsDBNull(4)) al.name = rd.GetString(4);
                    if (!rd.IsDBNull(5)) al.contact = rd.GetString(5);
                }
            }
            catch (Exception ex)
            {
                // Log error or show message
                throw;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
        public string UpdateProfile()
        {
            string status, table, att;
            if (acctype == "customer")
            {
                table = acctype;
                att = "cus_";
            }
            else
            {
                table = "staff";
                att = "sta_";
            }
           
            con.Open();
            SqlCommand cmd1 = new SqlCommand($"update [user] set user_name = @username , user_type = @acctype , theme = @theme where user_id = {id};", con);
            cmd1.Parameters.AddWithValue("@username", username);
            cmd1.Parameters.AddWithValue("@acctype", acctype);
            cmd1.Parameters.AddWithValue("@theme", theme);
            SqlCommand cmd2 = new SqlCommand($"update {table} set {att}email = @email , {att}name =  @name , {att}contact = @contact where user_id = {id};", con);
            cmd2.Parameters.AddWithValue("@email", email);
            cmd2.Parameters.AddWithValue("@name", name);
            cmd2.Parameters.AddWithValue("@contact", contact); int i1 = cmd1.ExecuteNonQuery();
            int i2 = cmd2.ExecuteNonQuery();
            if (i1 != 0 && i2 != 0)
                status = "Update Successfully.";
            else
                status = "Unable to Update.";
            con.Close();
            return status;

        }

        public string ResetPassword()
        {
            string status;
            con.Open();
            SqlCommand cmd = new SqlCommand($"update [user] set user_password = 'ResetPassword' where user_id = @id;", con);
            cmd.Parameters.AddWithValue("@id", Id);

            int i = cmd.ExecuteNonQuery();
            if (i != 0)
                status = "Password Reset Successfully.";
            else
                status = "Unable to Reset Password.";
            con.Close();
            return status;
        }
        public string AddUser()
        {
            string status, table, att;
            if (acctype == "customer")
            {
                table = acctype;
                att = "cus_";
            }
            else
            {
                table = "staff";
                att = "sta_";
            }
                
            con.Open();
            SqlCommand cmd1 = new SqlCommand($"insert into user(user_name,user_password,user_type) values ( @username, 'DefaultPassword', @acctype) ", con);
            cmd1.Parameters.AddWithValue ("@username", username);
            cmd1.Parameters.AddWithValue("@acctype", acctype);
            SqlCommand cmd2 = new SqlCommand($"insert into {table}({att}email,{att}name,{att}contact) values ( @email, @name, @contact)", con);
            int i1 = cmd1.ExecuteNonQuery();
            int i2 = cmd2.ExecuteNonQuery();
            if (i1 != 0 && i2 != 0)
                status = "Update Successfully.";
            else
                status = "Unable to Update.";
            con.Close();
            return status;

        }
        public ArrayList ViewAll(string acc, int sort, string search)
        {
            ArrayList result = new ArrayList();

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ConnectionString))
                {
                    con.Open();

                    string query = @"
                SELECT DISTINCT u.user_id, u.user_name, u.user_type 
                FROM [user] u
                LEFT JOIN customer c ON u.user_id = c.user_id
                LEFT JOIN staff s ON u.user_id = s.user_id
                WHERE (@acc = 'All' OR u.user_type = @acc)
                AND (@search IS NULL OR u.user_name LIKE '%' + @search + '%')
                ORDER BY " + GetSortColumn(sort);

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@acc", acc);
                    cmd.Parameters.AddWithValue("@search", string.IsNullOrEmpty(search) ? (object)DBNull.Value : search);

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            result.Add(rd["user_id"]);
                            result.Add(rd["user_name"]);
                            result.Add(rd["user_type"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error
                Debug.WriteLine($"Error in ViewAll: {ex.Message}");
            }

            return result;
        }

        private string GetSortColumn(int sort)
        {
            switch (sort)
            {
                case 0: return "u.user_id ASC";
                case 1: return "u.user_id DESC";
                case 2: return "u.user_name ASC";
                case 3: return "u.user_name DESC";
                default: return "u.user_id ASC";
            }
        }
        public string DeleteUser()
        {
            string status;
            con.Open();
            SqlCommand cmd = new SqlCommand($"delete from [user] where user_id = @id;", con);
            cmd.Parameters.AddWithValue("@id",id);
            int i = cmd.ExecuteNonQuery();
            if (i != 0)
                status = "Delete Successfully.";
            else
                status = "Unable to Delete.";
            con.Close();
            return status;
        }
    }
}
