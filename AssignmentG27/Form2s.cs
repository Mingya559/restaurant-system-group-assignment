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
    public partial class Form2s : Form
    {
        public Form2s()
        {
            InitializeComponent();
        }

        private void Form2s_Load(object sender, EventArgs e)
        {
            {
                databaseDataSet dataset = new databaseDataSet();

                
                dataset.EnforceConstraints = false;

             
                menuTableAdapter.Fill(dataset.menu);

                MessageBox.Show("Number of rows loaded: " + dataset.menu.Rows.Count);
            }
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            // Get data from the form
            string menuName = textBox1.Text;
            string category = textBox2.Text;
            decimal price = decimal.Parse(textBox3.Text);
            string details = textBox4.Text;
            string status = textBox5.Text;
            string image = textBox6.Text;
            string ingredients = textBox7.Text;
            int staId = int.Parse(textBox8.Text);

            // // Create an object from ManagerMenu and pass data
            ManagerMenu newMenu = new ManagerMenu(menuName, category, price, details, status, image, ingredients, staId);

            // Calling the AddMenu method
            newMenu.AddMenu();
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            string menuName = textBox1.Text;

            ManagerMenu menuToDelete = new ManagerMenu(menuName, "", 0, "", "", "", "", 0);
            menuToDelete.DeleteMenu();
        }


        private void refreshbtn_Click(object sender, EventArgs e)
        {
            ManagerMenu menu = new ManagerMenu("", "", 0, "", "", "", "", 0);
            DataTable allMenus = menu.GetAllMenus();
            dataGridView1.DataSource = allMenus;
        }

        

        private void updatebtn_Click(object sender, EventArgs e)
        {
            {
                string menuName = textBox1.Text;
                string category = textBox2.Text;
                decimal price = decimal.Parse(textBox3.Text);
                string details = textBox4.Text;
                string status = textBox5.Text;
                string image = textBox6.Text;
                string ingredients = textBox7.Text;
                int staId = int.Parse(textBox8.Text);

                ManagerMenu updatedMenu = new ManagerMenu(menuName, category, price, details, status, image, ingredients, staId);
                updatedMenu.UpdateMenu();
            }
        }

        private void searchtextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void searchbtn_Click(object sender, EventArgs e)
        {
            {
                string valueToSearch = searchtextbox.Text.Trim(); // Get the search value

                // Create ManagerMenu object to search for menu items
                ManagerMenu menu = new ManagerMenu( "", "", 0, "", "", "", "", 0);

                // Retrieve the search results and bind them to the DataGridView
                DataTable searchResults = menu.SearchMenu(valueToSearch);
                dataGridView1.DataSource = searchResults;
            }
        }
    }
}
