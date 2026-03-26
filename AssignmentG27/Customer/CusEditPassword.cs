using System;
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
    public partial class CusEditPassword : Form
    {
        int cusID;
        public CusEditPassword(int cusID)
        {
            InitializeComponent();
            this.cusID = cusID;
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
                    txtNP.BackColor = SystemColors.Window;
                    txtNP2.BackColor = SystemColors.Window;
                    break;

                case "Retro Beige & Blue":
                    this.BackColor = Color.FromArgb(62, 88, 121);
                    lblProfile.ForeColor = Color.FromArgb(245, 239, 231);
                    pnlProfile.BackColor = Color.FromArgb(216, 196, 182);
                    txtNP.BackColor = Color.FromArgb(245, 239, 231);
                    txtNP2.BackColor = Color.FromArgb(245, 239, 231);
                    break;

                case "Blue Violet":
                    this.BackColor = Color.BlueViolet;
                    lblProfile.ForeColor = Color.GhostWhite;
                    pnlProfile.BackColor = Color.Lavender;
                    txtNP.BackColor = Color.GhostWhite;
                    txtNP2.BackColor = Color.GhostWhite;
                    break;

                default:
                    this.BackColor = SystemColors.Control;
                    lblProfile.ForeColor = SystemColors.ControlText;
                    pnlProfile.BackColor = SystemColors.Menu;
                    txtNP.BackColor = SystemColors.Window;
                    txtNP2.BackColor = SystemColors.Window;
                    break;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (txtNP.Text == txtNP2.Text)
            {
                if (CustomerCS.newPassword(cusID, txtNP.Text))
                {
                    MessageBox.Show("New Password Updated");
                    this.Close();
                }
                else
                    MessageBox.Show("Failed to Update Password");
            }
            else
                MessageBox.Show("Confirm New Password not match to New Password");
        }
    }
}
