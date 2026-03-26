using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using System.Security.Cryptography;

namespace AssignmentG27
{
    public class ManagerHall
    {
        private string HallName { get; set; }
        private int HallCapacity { get; set; }
        private string PartyType { get; set; }
        private string HallStatus { get; set; }
        private int StaId { get; set; }

        // Constructor
        public ManagerHall(string hallName, int hallCapacity, string partyType, string hallStatus, int staId)
        {
            HallName = hallName;
            HallCapacity = hallCapacity;
            PartyType = partyType;
            HallStatus = hallStatus;
            StaId = staId;
        }

        // Method to add a new hall
        public void AddHall()
        {
            // Define the query for inserting a new hall
            string query = "INSERT INTO hall (hall_name, hall_capacity, hall_partytype, hall_status, sta_id) VALUES (@hall_name, @hall_capacity, @hall_partytype, @hall_status, @sta_id)";

            // Define the parameters for the query
            SqlParameter[] parameters = {
        new SqlParameter("@hall_name", HallName),
        new SqlParameter("@hall_capacity", HallCapacity),
        new SqlParameter("@hall_partytype", PartyType),
        new SqlParameter("@hall_status", HallStatus),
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

        
        public void UpdateHall()
        {
            
            string query = "UPDATE hall SET hall_name = @hall_name, hall_capacity = @hall_capacity, hall_partytype = @hall_partytype, hall_status = @hall_status, sta_id = @sta_id WHERE hall_name = @hall_name";

            SqlParameter[] parameters = {
                new SqlParameter("@hall_name", HallName),
                new SqlParameter("@hall_capacity", HallCapacity),
                new SqlParameter("@hall_partytype", PartyType),
                new SqlParameter("@hall_status", HallStatus),
                new SqlParameter("@sta_id", StaId)
            };

            try
            {
                //  ManagerDatabaseHelper 
                ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
                int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("updated successfully.");
                }
                else
                {
                    MessageBox.Show("The item you want to edit was not found.");
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("An error occurred while updating the item: " + ex.Message);
            }
        }

        // Method to delete a hall
        public void DeleteHall()
        {
            string query = "DELETE FROM hall WHERE hall_name = @hall_name";
            SqlParameter[] parameters = {
                new SqlParameter("@hall_name", HallName)
            };

            ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

            if (rowsAffected > 0)
            {
                MessageBox.Show("The item was successfully deleted.");
            }
            else
            {
                MessageBox.Show("The item you want to delete was not found.");
            }
        }

        // Method to get all halls
        public DataTable GetAllHalls()
        {
            string query = "SELECT * FROM hall";
            ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            return dbHelper.ExecuteQuery(query, null);
        }

        // Method to search halls based on input string
        public DataTable SearchHalls(string searchValue)
        {
            string query = "SELECT * FROM hall WHERE CONCAT(hall_name, hall_capacity, hall_partytype, hall_status, sta_id) LIKE @search";
            // Define the query with LIKE condition
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@search", "%" + searchValue + "%")
            };

            // Create an instance of ManagerDatabaseHelper and execute the query
            ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            DataTable dataTable = dbHelper.ExecuteQuery(query, parameters);

            return dataTable; // Return the resulting DataTable
        }
    }
}