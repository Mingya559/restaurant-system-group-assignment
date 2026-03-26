using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssignmentG27
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

       

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseDataSet2.reservation' table. You can move, or remove it, as needed.
            this.reservationTableAdapter.Fill(this.databaseDataSet2.reservation);
            // TODO: This line of code loads data into the 'databaseDataSet.reservation' table. You can move, or remove it, as needed.

        }

        private void searchbtn_Click(object sender, EventArgs e)
        {
            string valueToSearch = searchtextbox.Text.Trim(); // Get the search value

            ReservationManager hall = new ReservationManager(0, 0, DateTime.Now, "", "", 0, 0, 0, 0);

            // Retrieve the search results and bind them to the DataGridView
            DataTable searchResults = hall.SearchReservations(valueToSearch);
            dataGridView1.DataSource = searchResults;

        }
    

        private void searchtextbox_TextChanged(object sender, EventArgs e)
        {
            string valueToSearch = searchtextbox.Text.Trim(); 

           
            ReservationManager reservation = new ReservationManager(0, 0, DateTime.Now, "", "", 0, 0, 0, 0);

            // Retrieve the search results and bind them to the DataGridView
            DataTable searchResults = reservation.SearchReservations(valueToSearch);
            dataGridView1.DataSource = searchResults;
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void refreshbtn_Click(object sender, EventArgs e)
        {
            ReservationManager reservation = new ReservationManager(0, 0, DateTime.Now, "", "", 0, 0, 0, 0);

            DataTable allHalls = reservation.GetAllReservations();
            dataGridView1.DataSource = allHalls;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int height = dataGridView1.Height;  // Save the original height of the DataGridView

            // Adjust the height to fit all rows
            dataGridView1.Height = dataGridView1.RowCount * dataGridView1.RowTemplate.Height * 2;

            // Create a Bitmap image with the new height of the DataGridView
            Bitmap bmp = new Bitmap(dataGridView1.Width, dataGridView1.Height);

            // Draw the DataGridView to the Bitmap
            dataGridView1.DrawToBitmap(bmp, new Rectangle(0, 0, dataGridView1.Width, dataGridView1.Height));

            // Restore the original height of the DataGridView
            dataGridView1.Height = height;

            // Set up the PrintPreviewDialog
            PrintPreviewDialog printPreviewDialog1 = new PrintPreviewDialog();
            printPreviewDialog1.Document = new PrintDocument(); // Make sure a PrintDocument is assigned

            // Print the bitmap to the PrintPreviewDialog
            printPreviewDialog1.Document.PrintPage += (s, args) =>
            {
                // Draw the Bitmap on the print page
                args.Graphics.DrawImage(bmp, 0, 0);
            };

            // Show the print preview dialog
            printPreviewDialog1.ShowDialog();
        }

    }
}
