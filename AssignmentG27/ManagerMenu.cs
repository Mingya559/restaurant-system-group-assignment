using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssignmentG27
{
    public class ManagerMenu
    {
        // Properties for the Menu
        private string MenuName { get; set; }
        private string Category { get; set; }
        private decimal Price { get; set; }
        private string Details { get; set; }
        private string Status { get; set; }
        private string Image { get; set; }
        private string Ingredients { get; set; }
        private int StaId { get; set; }


        // Constructor to initialize the properties
        public ManagerMenu(string menuName, string category, decimal price, string details, string status, string image, string ingredients, int staId)
        {
            MenuName = menuName;
            Category = category;
            Price = price;
            Details = details;
            Status = status;
            Image = image;
            Ingredients = ingredients;
            StaId = staId;
        }

        // Method to add a new menu item
        public void AddMenu()
        {
            string query = "INSERT INTO menu (menu_name, menu_catagories, menu_price, menu_detail, menu_status, menu_image, menu_ingredient, sta_id) VALUES (@menu_name, @menu_catagories, @menu_price, @menu_detail, @menu_status, @menu_image, @menu_ingredient, @sta_id)";
            SqlParameter[] parameters = {
                new SqlParameter("@menu_name", MenuName),
                new SqlParameter("@menu_catagories", Category),
                new SqlParameter("@menu_price", Price),
                new SqlParameter("@menu_detail", Details),
                new SqlParameter("@menu_status", Status),
                new SqlParameter("@menu_image", Image),
                new SqlParameter("@menu_ingredient", Ingredients),
                new SqlParameter("@sta_id", StaId)
            };

            ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

            if (rowsAffected > 0)
            {
                MessageBox.Show("Item added successfully.");
            }
            else
            {
                MessageBox.Show("An error occurred while adding data.");
            }
        }

        // Method to update an existing menu item using menu_name
        public void UpdateMenu()
        {
            string query = "UPDATE menu SET menu_name = @menu_name, menu_catagories = @menu_catagories, menu_price = @menu_price, menu_detail = @menu_detail, menu_status = @menu_status, menu_image = @menu_image, menu_ingredient = @menu_ingredient, sta_id = @sta_id WHERE menu_name = @menu_name";
            SqlParameter[] parameters = {
                new SqlParameter("@menu_name", MenuName),
                new SqlParameter("@menu_catagories", Category),
                new SqlParameter("@menu_price", Price),
                new SqlParameter("@menu_detail", Details),
                new SqlParameter("@menu_status", Status),
                new SqlParameter("@menu_image", Image),
                new SqlParameter("@menu_ingredient", Ingredients),
                new SqlParameter("@sta_id", StaId)
            };

            ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

            if (rowsAffected > 0)
            {
                MessageBox.Show("The item has been updated successfully..");
            }
            else
            {
                MessageBox.Show("The item you want to edit was not found..");
            }
        }

        // Method to delete a menu item by menu_name
        public void DeleteMenu()
        {
            string query = "DELETE FROM menu WHERE menu_name = @menu_name";
            SqlParameter[] parameters = {
                new SqlParameter("@menu_name", MenuName)
            };

            ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

            if (rowsAffected > 0)
            {
                MessageBox.Show("The item was successfully deleted..");
            }
            else
            {
                MessageBox.Show("The item you want to delete was not found..");
            }
        }

        // Method to get all menu items
        public DataTable GetAllMenus()
        {
            string query = "SELECT * FROM menu";
            ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            return dbHelper.ExecuteQuery(query, null);
        }
        // Method to search menu based on input string
        public DataTable SearchMenu(string searchValue)
        {
            // Define the query with LIKE condition
            string query = "SELECT * FROM menu WHERE CONCAT(menu_name, menu_catagories, menu_price, menu_detail, menu_status, menu_image, menu_ingredient, sta_id) LIKE @search";

            // Define the parameters for the query
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@search", "%" + searchValue + "%")
            };

            // Create an instance of ManagerDatabaseHelper and execute the query
            ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            DataTable dataTable = dbHelper.ExecuteQuery(query, parameters);

            return dataTable; // Return the resulting DataTable
        }
    }
}