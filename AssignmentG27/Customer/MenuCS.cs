using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentG27
{
    internal class MenuCS
    {
        private string food_id, food_name, food_price, food_details;
        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());

        public string Id { get => food_id; }
        public string Name { get => food_name; }
        public string Price { get => food_price; }

        public MenuCS() { }

        public MenuCS(string id, string name, string price)
        {
            food_id = id;
            food_name = name;
            food_price = price;
            food_details = null;
        }

        public static List<string[]> getMenu()
        {
            List<string[]> lst = new List<string[]>();
            con.Open();
            SqlCommand cmd = new SqlCommand("select menu_id, menu_name, menu_catagories, menu_price, menu_status from menu", con);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                string[] row = new string[5];
                row[0] = rd.GetInt32(0).ToString();
                row[1] = rd.GetString(1);
                row[2] = rd.GetString(2);
                row[3] = rd.GetDecimal(3).ToString();
                row[4] = rd.GetString(4);
                lst.Add(row);
            }
            rd.Close();
            con.Close();
            return lst;
        }

        public string getPic()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("select menu_image from menu where menu_id=@mid", con);
            cmd.Parameters.AddWithValue("@mid", food_id);

            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                string pic = rd.GetString(0);
                con.Close();
                return pic;
            }
            rd.Close();
            con.Close();
            return "questionmark";
        }

        public bool getStatus()
        {
            string status = "";
            con.Open();
            SqlCommand cmd = new SqlCommand("select menu_status from menu where menu_id=@mid", con);
            cmd.Parameters.AddWithValue("@mid", food_id);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
                status = rd.GetString(0);
            rd.Close();
            con.Close();
            if (status == "Available")
                return true;
            return false;
        }

        public string getDetails()
        {
            food_details = "No details";
            con.Open();
            SqlCommand cmd = new SqlCommand("select menu_detail from menu where menu_id=@mid", con);
            cmd.Parameters.AddWithValue("@mid", food_id);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
                food_details = rd.GetString(0);
            rd.Close();
            con.Close();
            return food_details;
        }
    }
}
