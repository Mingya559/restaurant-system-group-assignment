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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseDataSet1.hall' table. You can move, or remove it, as needed.
            this.hallTableAdapter.Fill(this.databaseDataSet1.hall);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            // Retrieve data from the form
            string hallName = textBox1.Text;
            int hallCapacity = int.Parse(textBox2.Text);
            string partyType = textBox3.Text;
            string hallStatus = textBox4.Text;
            int staId = int.Parse(textBox5.Text);

            // Create a new ManagerHall object and pass the data to it
            ManagerHall newHall = new ManagerHall(hallName, hallCapacity, partyType, hallStatus, staId);

            // Call AddHall method to insert data into the database
            newHall.AddHall();
        }


        private void deletebtn_Click(object sender, EventArgs e)
        {

            // Retrieve hall name from textBox1
            string hallName = textBox1.Text;

            // Create ManagerHall object to delete the selected hall
            ManagerHall hallToDelete = new ManagerHall(hallName, 0, "", "", 0);

            // Call DeleteHall method to delete the hall from the database
            hallToDelete.DeleteHall();
        }


        private void updatebtn_Click(object sender, EventArgs e)
        {
            // Retrieve data from the form
            string hallName = textBox1.Text;
            int hallCapacity = int.Parse(textBox2.Text);
            string partyType = textBox3.Text;
            string hallStatus = textBox4.Text;
            int staId = int.Parse(textBox5.Text);

            // Create a new ManagerHall object and pass the data to it
            ManagerHall updatedHall = new ManagerHall(hallName, hallCapacity, partyType, hallStatus, staId);

            // Call UpdateHall method to update the data in the database
            updatedHall.UpdateHall();
        }

        private void refreshbtn_Click(object sender, EventArgs e)
        {
            ManagerHall hall = new ManagerHall("", 0, "", "", 0);
            DataTable allHalls = hall.GetAllHalls();
            dataGridView1.DataSource = allHalls;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void searchtextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void searchbtn_Click(object sender, EventArgs e)
        {
            string valueToSearch = searchtextbox.Text.Trim(); // Get the search value

            // Create ManagerHall object to search for halls
            ManagerHall hall = new ManagerHall("", 0, "", "", 0);

            // Retrieve the search results and bind them to the DataGridView
            DataTable searchResults = hall.SearchHalls(valueToSearch);
            dataGridView1.DataSource = searchResults;
        }
    }
}

