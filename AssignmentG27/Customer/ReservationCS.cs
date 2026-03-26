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
    internal class ReservationCS
    {
        private int pax, cusID, resID;
        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());

        public int ResID { get => resID; }

        public ReservationCS() { }

        public ReservationCS(int resID)
        {
            this.resID = resID;
        }

        public ReservationCS(int pax, int cusID)
        {
            this.pax = pax;
            this.cusID = cusID;
        }
        public bool autoReservation()
        {
            DateTime now = DateTime.Now;
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into reservation(res_cusamount, res_datetime, res_request, res_status, cus_id) values (@ra, @dt, @re, @rs, @id); select scope_identity();", con);
            cmd.Parameters.AddWithValue("@ra", pax);
            cmd.Parameters.AddWithValue("@dt", now);
            cmd.Parameters.AddWithValue("@re", "");
            cmd.Parameters.AddWithValue("@rs", "Processing");
            cmd.Parameters.AddWithValue("@id", cusID);
            object id = cmd.ExecuteScalar();
            con.Close();
            if (id != null)
            {
                resID = Int32.Parse(id.ToString());
                return true;
            }
            return false;
        }

        public bool cusReservation(DateTime dt, string request)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into reservation(res_cusamount, res_datetime, res_request, res_status, cus_id) values (@ra, @dt, @re, @rs, @id)", con);
            cmd.Parameters.AddWithValue("@ra", pax);
            cmd.Parameters.AddWithValue("@dt", dt);
            cmd.Parameters.AddWithValue("@re", request);
            cmd.Parameters.AddWithValue("@rs", "Pending");
            cmd.Parameters.AddWithValue("@id", cusID);
            int check = cmd.ExecuteNonQuery();
            con.Close();
            if (check > 0)
            {
                return true;
            }
            return false;
        }

        public static List<string[]> getReservation(int cusID)
        {
            con.Open();
            List<string[]> lst = new List<string[]>();
            SqlCommand cmd = new SqlCommand("select res_id, res_cusamount, res_datetime, hall_id, tab_id, sta_id, res_status from reservation where cus_id = @cid", con);
            cmd.Parameters.AddWithValue("@cid", cusID);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                string[] row = new string[7];
                row[0] = rd.GetInt32(0).ToString();
                row[1] = rd.GetInt32(1).ToString();
                row[2] = rd.GetDateTime(2).ToString();
                if (!rd.IsDBNull(3))
                    row[3] = rd.GetInt32(3).ToString();
                else
                    row[3] = "Arranging";
                if (!rd.IsDBNull(4))
                    row[4] = rd.GetInt32(4).ToString();
                else
                    row[4] = "Arranging";
                if (!rd.IsDBNull(5))
                    row[5] = rd.GetInt32(5).ToString();
                else
                    row[5] = "Arranging";
                row[6] = rd.GetString(6);
                lst.Add(row);
            }
            rd.Close();
            con.Close();
            return lst;
        }

        public static ArrayList getEditReservation(int res_id)
        {
            ArrayList lst = new ArrayList();
            con.Open();
            SqlCommand cmd = new SqlCommand("select res_id, res_cusamount, res_datetime, res_request from reservation where res_id = @rid", con);
            cmd.Parameters.AddWithValue("@rid", res_id);
            SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                lst.Add(rd.GetInt32(1));
                lst.Add(rd.GetDateTime(2));
                lst.Add(rd.GetString(3));
            }
            rd.Close();
            con.Close();
            return lst;
        }

        public bool updateReservation(int pax, DateTime dt, string request)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("update reservation set res_cusamount = @rc, res_datetime = @rdt, res_request = @rr where res_id = @rid", con);
            cmd.Parameters.AddWithValue("@rc", pax);
            cmd.Parameters.AddWithValue("@rdt", dt);
            cmd.Parameters.AddWithValue("@rr", request);
            cmd.Parameters.AddWithValue("@rid", resID);
            int a = cmd.ExecuteNonQuery();
            con.Close();
            if (a > 0)
                return true;
            return false;
        }
    }
}
