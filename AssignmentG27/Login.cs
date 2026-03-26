using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssignmentG27;

namespace AssignmentG27
{
    public partial class Login : Form
    {
        UserCS us;
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Length > 0 && txtPassword.Text.Length > 0)
            {
                us = new UserCS(txtUsername.Text, txtPassword.Text);
                string role = us.getRole();
                if (role != null)
                {
                    int userID = us.getID();
                    switch (role)
                    {
                        case "Admin":
                            this.Hide();
                            User_Management user_Management = new User_Management(userID);
                            user_Management.FormClosed += (a, b) => this.Show();
                            user_Management.ShowDialog();
                            break;

                        case "Manager":
                            this.Hide();
                            Form1 manager = new Form1();
                            manager.FormClosed += (a, b) => this.Show();
                            manager.ShowDialog();
                            break;

                        case "Chef":
                            this.Hide();
                            MainForm chef = new MainForm();
                            chef.FormClosed += (a, b) => this.Show();
                            chef.ShowDialog();
                            break;

                        case "Reservation Coordinator":
                            this.Hide();
                            Coordinator rc = new Coordinator();
                            rc.FormClosed += (a, b) => this.Show();
                            rc.ShowDialog();
                            break;

                        case "Customer":
                            this.Hide();
                            CustomerMenu cus = new CustomerMenu(userID);
                            cus.FormClosed += (a, b) => this.Show();
                            cus.ShowDialog();
                            break;

                        default:
                            MessageBox.Show("Unknown role");
                            break;
                    }
                }
                else MessageBox.Show("Error: Invalid Username/Password");
            }
            else MessageBox.Show("Please insert your username and password");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }
}
