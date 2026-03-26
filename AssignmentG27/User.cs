using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AssignmentG27
{
    public class User
    {
      
        private string userName;
        private string password;
        private string userType;
        private string theme;
       

       
        public User(string userName, string password, string userType, string theme)
        {
            this.userName = userName;
            this.password = password;
            this.userType = userType;
            this.theme = theme;
        }

        
        public void UpdateUser()
        {
          string query = "UPDATE [user] SET user_name = @user_name, user_password = @user_password, user_type = @user_type, theme = @theme WHERE user_name = @user_name";

        SqlParameter[] parameters = {

        new SqlParameter("@user_name", userName),
        new SqlParameter("@user_password", password),
        new SqlParameter("@user_type", userType),
        new SqlParameter("@theme", theme),
       
    };

        ManagerDatabaseHelper dbHelper = new ManagerDatabaseHelper();
            int rowsAffected = dbHelper.ExecuteNonQuery(query, parameters);

            if (rowsAffected > 0)
            {
                MessageBox.Show("Data updated successfully.");
            }
            else
            {
                MessageBox.Show("Data updated successfully.");
            }
        }
    }
}
