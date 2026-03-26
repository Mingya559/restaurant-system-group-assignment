using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssignmentG27
{
    public partial class CusEditProfile : Form
    {
        ArrayList cusInf;
        public CusEditProfile(ArrayList cusInf)
        {
            InitializeComponent();
            this.cusInf = cusInf;
        }

        private void CusEditProfile_Load(object sender, EventArgs e)
        {
            txtCusName.Text = cusInf[1].ToString();
            txtCusUsername.Text = cusInf[2].ToString();
            txtCusEmail.Text = cusInf[3].ToString();
            txtCusContact.Text = cusInf[4].ToString();
            color_Load();
        }

        private void color_Load()
        {
            string theme = CustomerMenu.Theme;
            switch (theme)
            {
                case "Standard":
                    this.BackColor = SystemColors.Control;
                    lblProfile.ForeColor = SystemColors.ControlText;
                    pnlProfile.BackColor = SystemColors.Menu;
                    txtCusName.BackColor = SystemColors.Window;
                    txtCusUsername.BackColor = SystemColors.Window;
                    txtCusEmail.BackColor = SystemColors.Window;
                    txtCusContact.BackColor = SystemColors.Window;
                    break;

                case "Retro Beige & Blue":
                    this.BackColor = Color.FromArgb(62, 88, 121);
                    lblProfile.ForeColor = Color.FromArgb(245, 239, 231);
                    pnlProfile.BackColor = Color.FromArgb(216, 196, 182);
                    txtCusName.BackColor = Color.FromArgb(245, 239, 231);
                    txtCusUsername.BackColor = Color.FromArgb(245, 239, 231);
                    txtCusEmail.BackColor = Color.FromArgb(245, 239, 231);
                    txtCusContact.BackColor = Color.FromArgb(245, 239, 231);
                    break;

                case "Blue Violet":
                    this.BackColor = Color.BlueViolet;
                    lblProfile.ForeColor = Color.GhostWhite;
                    pnlProfile.BackColor = Color.Lavender;
                    txtCusName.BackColor = Color.GhostWhite;
                    txtCusUsername.BackColor = Color.GhostWhite;
                    txtCusEmail.BackColor = Color.GhostWhite;
                    txtCusContact.BackColor = Color.GhostWhite;
                    break;

                default:
                    this.BackColor = SystemColors.Control;
                    lblProfile.ForeColor = SystemColors.ControlText;
                    pnlProfile.BackColor = SystemColors.Menu;
                    txtCusName.BackColor = SystemColors.Window;
                    txtCusName.BackColor = SystemColors.Window;
                    txtCusUsername.BackColor = SystemColors.Window;
                    txtCusEmail.BackColor = SystemColors.Window;
                    txtCusContact.BackColor = SystemColors.Window;
                    break;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            bool error = false;
            if (txtCusName.Text.Length < 4)
            {
                MessageBox.Show("Name need at least 4 character");
                error = true;
            }
            else if (txtCusUsername.Text.Length < 4)
            {
                MessageBox.Show("Username need at least 4 character");
                error = true;
            }
            else if (txtCusEmail.Text.Length < 4)
            {
                MessageBox.Show("Error: Invalid Email");
                error = true;
            }
            else if (txtCusContact.Text.Length < 4)
            {
                MessageBox.Show("Error: Invalid Contact Number");
                error = true;
            }

            if (!error)
            {
                cusInf[1] = txtCusName.Text;
                cusInf[2] = txtCusUsername.Text;
                cusInf[3] = txtCusEmail.Text;
                cusInf[4] = txtCusContact.Text;
                if (CustomerCS.updateProfile(cusInf))
                {
                    MessageBox.Show("Profile updated");
                    this.Close();
                }
                else
                    MessageBox.Show("Failed to update profile");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
