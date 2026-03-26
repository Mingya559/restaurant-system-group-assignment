using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AssignmentG27
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

      
        private void button4_Click(object sender, EventArgs e)
        {
            
            string userName = textBox1.Text;      
            string password = textBox2.Text;      
            string userType = textBox3.Text;     
            string theme = textBox4.Text;         

           
            User currentUser = new User(userName, password, userType, theme);

            
            currentUser.UpdateUser();

          
            MessageBox.Show("Data updated successfully.");
        }
    }
}
        



    
