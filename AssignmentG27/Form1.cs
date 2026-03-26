using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssignmentG27
{
    // Attribute to describe the class
    [Description("This is the main form for the restaurant project.")]
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
             
        }

        
 

        // Methods to load different forms into the mainPanel
        [Description("Loads Form7 inside the main panel.")]
        private void button1_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new Form2s());
        }

        [Description("Loads Form3 inside the main panel.")]
        private void button2_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new Form3());
        }

        [Description("Loads Form4 inside the main panel.")]
        private void button3_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new Form4());
        }

        [Description("Loads Form6 inside the main panel.")]
        private void button4_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new Form6());
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void button5_Click(object sender, EventArgs e)
        {
          


        }
        private void mainPanel_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        //  Attribute to describe the purpose of this method
        [Description("Loads a selected form inside the main panel.")]
        private void LoadFormIntoPanel(Form selectedForm)
        {
            mainPanel.Controls.Clear(); // Remove the previous form
            selectedForm.TopLevel = false;
            selectedForm.FormBorderStyle = FormBorderStyle.None;
            selectedForm.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(selectedForm);
            selectedForm.BringToFront();
            selectedForm.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
    }
}
