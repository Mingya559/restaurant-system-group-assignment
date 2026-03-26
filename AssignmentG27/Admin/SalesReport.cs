using System.Collections;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System;

public class SalesReport
{
    static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ConnectionString);

    public ArrayList GetSalesReport(int sort, string search)
    {
        ArrayList result = new ArrayList();
        try
        {
            con.Open();
            string query = @"
                SELECT o.ord_id, m.menu_name, m.menu_categories, 
                       r.res_datetime, o.ord_quantity, s.sta_name
                FROM [order] o
                JOIN menu m ON o.menu_id = m.menu_id
                JOIN reservation r ON o.res_id = r.res_id
                JOIN staff s ON o.sta_id = s.sta_id
                WHERE (@search IS NULL OR m.menu_name LIKE '%' + @search + '%')
                ORDER BY " + GetSortColumn(sort);

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@search", string.IsNullOrEmpty(search) ? (object)DBNull.Value : search);

            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    result.Add(rd["ord_id"]);          // Order ID
                    result.Add(rd["menu_name"]);       // Menu Name
                    result.Add(rd["menu_categories"]); // Categories
                    result.Add(rd["res_datetime"]);    // DateTime
                    result.Add(rd["ord_quantity"]);    // Quantity
                    result.Add(rd["sta_name"]);        // Chef Name
                }
            }
        }
        catch (Exception ex)
        {
            // Log error
            Debug.WriteLine($"Error in GetSalesReport: {ex.Message}");
        }
        finally
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
        return result;
    }

    private string GetSortColumn(int sort)
    {
        switch (sort)
        {
            case 0: return "o.ord_id ASC";
            case 1: return "o.ord_id DESC";
            case 2: return "m.menu_name ASC";
            case 3: return "m.menu_name DESC";
            default: return "o.ord_id ASC";
        }
    }
}