using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssignmentG27
{
    internal class OrderPayment
    {
        private List<string[]> cart;
        private ArrayList payment;
        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());
        public OrderPayment(List<string[]> cart, ArrayList payment)
        {
            this.cart = cart;
            this.payment = payment;
        }

        public void insertOrder(int resID)
        {
            foreach (var row in cart)
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert [order] (menu_id, ord_quantity, ord_request, ord_totalprice, ord_status, res_id) values (@mid, @orq, @orr, @ort, @ors, @rid)", con);
                cmd.Parameters.AddWithValue("@mid", row[0]);
                cmd.Parameters.AddWithValue("@orq", row[2]);
                cmd.Parameters.AddWithValue("@orr", row[4]);
                cmd.Parameters.AddWithValue("@ort", row[3]);
                cmd.Parameters.AddWithValue("@ors", "Preparing");
                cmd.Parameters.AddWithValue("@rid", resID); 
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        public void insertPayment(int resID)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("insert payment (pay_discountpercent, pay_discountamount, pay_amount, rating, feedback, res_id) values (@pdp, @pda, @pa, @ra, @fb, @rid)", con);
            cmd.Parameters.AddWithValue("@pdp", payment[0]);
            cmd.Parameters.AddWithValue("@pda", payment[1]);
            cmd.Parameters.AddWithValue("@pa", payment[2]);
            cmd.Parameters.AddWithValue("@ra", 0);
            cmd.Parameters.AddWithValue("@fb", "");
            cmd.Parameters.AddWithValue("@rid", resID);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public static List<string[]> getPaymentHistory(int cusID)
        {
            con.Open();
            List<string[]> lst = new List<string[]>();
            SqlCommand cmdPayment = new SqlCommand("select pay_id, reservation.res_datetime, sum([order].ord_quantity), sum([order].ord_totalprice), pay_discountpercent, pay_discountamount, pay_amount, [order].ord_status from payment join reservation on payment.res_id = reservation.res_id join [order] on [order].res_id = reservation.res_id where reservation.cus_id = @cid group by pay_id, reservation.res_datetime, pay_discountpercent, pay_discountamount, pay_amount, [order].ord_status order by pay_id desc", con);
            cmdPayment.Parameters.AddWithValue("@cid", cusID);

            SqlCommand cmdFoodQuantity = new SqlCommand("select reservation.res_id, count(*), sum(ord_totalprice), ord_status from [order] join reservation on reservation.res_id = order.res_id where reservation.cus_id = @cid group by reservation.res_id", con);
            cmdFoodQuantity.Parameters.AddWithValue("@cid", cusID);

            SqlDataReader rd = cmdPayment.ExecuteReader();
            while (rd.Read())
            {
                string[] row = new string[8];
                row[0] = rd.GetInt32(0).ToString();
                row[1] = rd.GetDateTime(1).ToString();
                row[2] = rd.GetInt32(2).ToString();
                row[3] = rd.GetDecimal(3).ToString();
                row[4] = rd.GetDecimal(4).ToString();
                row[5] = rd.GetDecimal(5).ToString();
                row[6] = rd.GetDecimal(6).ToString();
                row[7] = rd.GetString(7).ToString();
                lst.Add(row);
            }
            rd.Close();
            con.Close();
            return lst;
        }

        public static List<string[]> getOrderHistory(int payID)
        {
            List<string[]> lst = new List<string[]>();
            con.Open();
            SqlCommand cmd = new SqlCommand("select res_id from payment where pay_id = @pid", con);
            cmd.Parameters.AddWithValue("@pid", payID);
            int resID = int.Parse(cmd.ExecuteScalar().ToString());

            SqlCommand cmd2 = new SqlCommand("select ord_id, menu_id, ord_quantity, ord_totalprice, ord_request, ord_status from [order] where res_id = @rid", con);
            cmd2.Parameters.AddWithValue("@rid", resID);
            SqlDataReader rd = cmd2.ExecuteReader();
            while (rd.Read())
            {
                string[] row = new string[6];
                row[0] = rd.GetInt32(0).ToString();
                row[1] = rd.GetInt32(1).ToString();
                row[2] = rd.GetInt32(2).ToString();
                row[3] = rd.GetDecimal(3).ToString();
                row[4] = rd.GetString(4);
                row[5] = rd.GetString(5);
                lst.Add(row);
            }
            rd.Close();
            foreach (string[] row in lst)
            {
                SqlCommand cmd3 = new SqlCommand("select menu_name from menu where menu_id = @mid", con);
                cmd3.Parameters.AddWithValue("@mid", row[1]);
                row[1] = cmd3.ExecuteScalar().ToString();
            }
            con.Close();
            return lst;
        }

        public static ArrayList getPaymentID(int cusID)
        {
            ArrayList lst = new ArrayList();
            con.Open();
            SqlCommand cmd = new SqlCommand("select pay_id from payment join reservation on reservation.res_id = payment.pay_id where reservation.cus_id=@cid order by pay_id desc", con);
            cmd.Parameters.AddWithValue("@cid", cusID);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                lst.Add(rd.GetInt32(0));
            }
            con.Close();
            return lst;
        }

        public static bool updateFeedback(int payID, string feedback, int rating)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("update payment set rating=@ra, feedback=@fb where pay_id=@pid", con);
            cmd.Parameters.AddWithValue("@ra", rating);
            cmd.Parameters.AddWithValue("@fb", feedback);
            cmd.Parameters.AddWithValue("@pid", payID);
            int py = cmd.ExecuteNonQuery();
            con.Close();
            if (py > 0)
                return true;
            else return false;
        }
    }
}
