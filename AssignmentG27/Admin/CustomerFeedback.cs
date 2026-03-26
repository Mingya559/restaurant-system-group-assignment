using System;
using System.Collections;
using System.Configuration;
using System.Data.SqlClient;

namespace AssignmentG27
{
    class CustomerFeedback
    {
        private int id;
        private string username;
        private DateTime datetime;
        private string feedback;
        private int rating;

        // Shared SQL connection
        private static readonly SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ConnectionString);

        // Constructors
        public CustomerFeedback() { }

        public CustomerFeedback(int i)
        {
            id = i;
        }

        // Properties
        public int Id => id;
        public string UserName => username;
        public DateTime DateTime => datetime;
        public string FeedBack => feedback;
        public int Rating => rating;

        // View feedback list
        public ArrayList ViewCustomerFeedback(int sort, string search)
        {
            string sortCommand;
            switch (sort)
            {
                case 0:
                    sortCommand = "ORDER BY u.user_id ASC";
                    break;
                case 1:
                    sortCommand = "ORDER BY u.user_id DESC";
                    break;
                case 2:
                    sortCommand = "ORDER BY u.user_name ASC";
                    break;
                default:
                    sortCommand = "ORDER BY u.user_name DESC";
                    break;
            }

            string searchCommand = "u.user_name LIKE @search";

            ArrayList list = new ArrayList();
            try
            {
                con.Open();

                string query = @"
                    SELECT r.res_id, u.user_name, r.res_datetime, p.rating 
                    FROM payment p
                    JOIN reservation r ON p.res_id = r.res_id
                    JOIN customer c ON r.cus_id = c.cus_id
                    JOIN [user] u ON c.user_id = u.user_id
                    WHERE " + searchCommand + " " + sortCommand;

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@search", $"%{search}%");

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            list.Add(rd.GetInt32(0));     // res_id
                            list.Add(rd.GetString(1));    // user_name
                            list.Add(rd.GetDateTime(2));  // res_datetime
                            list.Add(rd.GetInt32(3));     // rating
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving customer feedback: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return list;
        }

        // View feedback info by ID
        public static void ViewFeedbackInfo(CustomerFeedback feedbackItem)
        {
            try
            {
                con.Open();

                string query = @"
                    SELECT u.user_name, r.res_datetime, r.feedback, r.rating 
                    FROM payment p
                    JOIN reservation r ON p.res_id = r.res_id
                    JOIN customer c ON r.cus_id = c.cus_id
                    JOIN [user] u ON c.user_id = u.user_id
                    WHERE r.res_id = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", feedbackItem.Id);

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            feedbackItem.username = rd.GetString(0);
                            feedbackItem.datetime = rd.GetDateTime(1);
                            feedbackItem.feedback = rd.GetString(2);
                            feedbackItem.rating = rd.GetInt32(3);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving feedback details: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
