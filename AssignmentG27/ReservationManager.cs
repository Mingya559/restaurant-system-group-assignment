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

    public class ReservationManager
    {
        private int ResId { get; set; }
        private int ResCusAmount { get; set; }
        private DateTime ResDateTime { get; set; }
        private string ResRequest { get; set; }
        private string ResStatus { get; set; }
        private int HallId { get; set; }
        private int TabId { get; set; }
        private int StaId { get; set; }
        private int CusId { get; set; }

        // Constructor
        public ReservationManager(int resId, int resCusAmount, DateTime resDateTime, string resRequest, string resStatus, int hallId, int tabId, int staId, int cusId)
        {
            ResId = resId;
            ResCusAmount = resCusAmount;
            ResDateTime = resDateTime;
            ResRequest = resRequest;
            ResStatus = resStatus;
            HallId = hallId;
            TabId = tabId;
            StaId = staId;
            CusId = cusId;
        }

        public DataTable GetAllReservations()
        {
            string query = "SELECT * FROM reservation";
            ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            return dbHelper.ExecuteQuery(query, null);
        }

       

        // Method to filter reservations based on the selected month
      

        public DataTable SearchReservations(string searchValue)
        {
            string query = "SELECT * FROM reservation WHERE CONCAT(res_id, res_cusamount, res_datetime, res_request, res_status, hall_id, tab_id, sta_id, cus_id) LIKE @search";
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
