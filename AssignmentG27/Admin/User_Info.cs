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
    public partial class User_Info : Form
    {
        int id, userid;
        string theme;
        public User_Info()
        {
            InitializeComponent();
        }
        public User_Info(int i, string t, int u)
        {
            id = i;
            theme = t;
            userid = u;
            InitializeComponent();
        }
        private void User_Info_Load(object sender, EventArgs e)
        {
            Admin admin = new Admin(id);
            Admin.ViewProfile(admin);
            switch (admin.Theme)
            {
                case "Standard":
                    back_gbx.BackColor = SystemColors.Control;
                    back_gbx1.BackColor = SystemColors.Control;
                    admin_lbl.BackColor = SystemColors.ControlText;
                    admin_lbl.ForeColor = SystemColors.Control;
                    um_lbl.BackColor = SystemColors.Control;
                    um_lbl.ForeColor = SystemColors.ControlText;
                    sr_lbl.BackColor = SystemColors.Control;
                    sr_lbl.ForeColor = SystemColors.ControlText;
                    cf_lbl.BackColor = SystemColors.Control;
                    cf_lbl.ForeColor = SystemColors.ControlText;
                    p_lbl.BackColor = SystemColors.Control;
                    p_lbl.ForeColor = SystemColors.ControlText;
                    logout_lbl.BackColor = SystemColors.Control;
                    logout_lbl.ForeColor = SystemColors.ControlText;
                    break;

                case "Retro Beige & Blue":
                    back_gbx.BackColor = Color.FromArgb(62, 88, 121);
                    back_gbx1.BackColor = Color.FromArgb(216, 196, 182);
                    admin_lbl.BackColor = Color.FromArgb(245, 239, 231);
                    admin_lbl.ForeColor = Color.FromArgb(216, 196, 182);
                    um_lbl.BackColor = Color.FromArgb(216, 196, 182);
                    um_lbl.ForeColor = Color.FromArgb(245, 239, 231);
                    sr_lbl.BackColor = Color.FromArgb(216, 196, 182);
                    sr_lbl.ForeColor = Color.FromArgb(245, 239, 231);
                    cf_lbl.BackColor = Color.FromArgb(216, 196, 182);
                    cf_lbl.ForeColor = Color.FromArgb(245, 239, 231);
                    p_lbl.BackColor = Color.FromArgb(216, 196, 182);
                    p_lbl.ForeColor = Color.FromArgb(245, 239, 231);
                    logout_lbl.BackColor = Color.FromArgb(216, 196, 182);
                    logout_lbl.ForeColor = Color.FromArgb(245, 239, 231);
                    break;

                case "Blue Violet":
                    back_gbx.BackColor = Color.Lavender;
                    back_gbx1.BackColor = Color.BlueViolet;
                    admin_lbl.BackColor = Color.GhostWhite;
                    admin_lbl.ForeColor = Color.BlueViolet;
                    um_lbl.BackColor = Color.BlueViolet;
                    um_lbl.ForeColor = Color.GhostWhite;
                    sr_lbl.BackColor = Color.BlueViolet;
                    sr_lbl.ForeColor = Color.GhostWhite;
                    cf_lbl.BackColor = Color.BlueViolet;
                    cf_lbl.ForeColor = Color.GhostWhite;
                    p_lbl.BackColor = Color.BlueViolet;
                    p_lbl.ForeColor = Color.GhostWhite;
                    logout_lbl.BackColor = Color.BlueViolet;
                    logout_lbl.ForeColor = Color.GhostWhite;
                    break;

                default:
                    back_gbx.BackColor = SystemColors.Control;
                    back_gbx1.BackColor = SystemColors.Control;
                    admin_lbl.BackColor = SystemColors.ControlText;
                    admin_lbl.ForeColor = SystemColors.Control;
                    um_lbl.BackColor = SystemColors.Control;
                    um_lbl.ForeColor = SystemColors.ControlText;
                    sr_lbl.BackColor = SystemColors.Control;
                    sr_lbl.ForeColor = SystemColors.ControlText;
                    cf_lbl.BackColor = SystemColors.Control;
                    cf_lbl.ForeColor = SystemColors.ControlText;
                    p_lbl.BackColor = SystemColors.Control;
                    p_lbl.ForeColor = SystemColors.ControlText;
                    logout_lbl.BackColor = SystemColors.Control;
                    logout_lbl.ForeColor = SystemColors.ControlText;
                    break;
             
            }
            UserManagement userManagement = new UserManagement(userid);
            UserManagement.ViewProfile(userManagement);


            um_username_txt.Text = userManagement.UserName;
            um_email_txt.Text = userManagement.Email;
            um_contact_txt.Text = userManagement.Contact;
            um_name_txt.Text = userManagement.Name;
            um_usertype_cmb.SelectedItem = userManagement.AccType;
        }

        private void um_lbl_Click(object sender, EventArgs e)
        {
            User_Management user_Management = new User_Management(id, theme);
            user_Management.ShowDialog();
        }

        private void sr_lbl_Click(object sender, EventArgs e)
        {
            Sales_Report sales_Report = new Sales_Report(id, theme);
            sales_Report.ShowDialog();
        }

        private void cf_lbl_Click(object sender, EventArgs e)
        {
            Customer_Feedback customer_Feedback = new Customer_Feedback(id, theme);
            customer_Feedback.ShowDialog();
        }

        private void p_lbl_Click(object sender, EventArgs e)
        {
            Admin_Profile admin_Profile = new Admin_Profile(id, theme);
            admin_Profile.ShowDialog();
        }

        private void logout_lbl_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void um_reset_btn_Click(object sender, EventArgs e)
        {
            UserManagement userManagement = new UserManagement(userid);
            UserManagement.ViewProfile(userManagement);
            MessageBox.Show(userManagement.ResetPassword());
        }

        private void um_edit_btn_Click(object sender, EventArgs e)
        {
            UserManagement userManagement = new UserManagement(id);
            UserManagement.ViewProfile(userManagement);
            MessageBox.Show(userManagement.UpdateProfile());
        }

        private void um_delete_btn_Click(object sender, EventArgs e)
        {
            UserManagement userManagement = new UserManagement(id);
            UserManagement.ViewProfile(userManagement);
            MessageBox.Show(userManagement.DeleteUser());
        }
    }
}
