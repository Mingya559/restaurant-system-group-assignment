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
using AssignmentG27;

namespace AssignmentG27
{
    public partial class User_Management : Form
    {
        int id ;
        string theme;
        public User_Management()
        {
            InitializeComponent();
        }
        public User_Management(int i)
        {
            id = i;
            InitializeComponent();
        }
        public User_Management(int i, string t)
        {
            id = i;
            theme = t;
            InitializeComponent();
        }
        private void ListView()
        {
            try
            {
                um_view_lsv.Items.Clear();
                um_view_lsv.BeginUpdate();

                UserManagement um = new UserManagement(id);
                ArrayList users = um.ViewAll(
                    um_acctype_cmb.SelectedItem?.ToString() ?? "All",
                    um_sort_cmb.SelectedIndex,
                    um_search_txt.Text
                );

                // Track unique user IDs to prevent duplicates
                HashSet<int> uniqueUserIds = new HashSet<int>();

                for (int i = 0; i < users.Count; i += 3)
                {
                    if (i + 2 >= users.Count) break;

                    int userId = Convert.ToInt32(users[i]);
                    if (uniqueUserIds.Add(userId)) // Only add if not already present
                    {
                        ListViewItem item = new ListViewItem(userId.ToString());
                        item.SubItems.Add(users[i + 1].ToString());
                        item.SubItems.Add(users[i + 2].ToString());
                        um_view_lsv.Items.Add(item);
                    }
                }

                if (um_view_lsv.Items.Count == 0)
                {
                    ListViewItem emptyItem = new ListViewItem("No users found");
                    emptyItem.SubItems.Add("");
                    emptyItem.SubItems.Add("");
                    um_view_lsv.Items.Add(emptyItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                um_view_lsv.EndUpdate();
                um_view_lsv.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            }
        }
        private void Form2_Load(object sender, EventArgs e)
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
            um_view_lsv.Columns.Clear();
            um_view_lsv.View = View.Details;
            um_view_lsv.Columns.Add("Id", 100); // Wider columns
            um_view_lsv.Columns.Add("User Name", 300);
            um_view_lsv.Columns.Add("Account Type", 200);

            // Add double buffering to reduce flicker
            typeof(ListView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.SetProperty,
                null, um_view_lsv, new object[] { true });

            ListView();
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

        private void um_view_lsv_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Check if any item is selected
            if (um_view_lsv.SelectedItems.Count == 0)
                return;

            try
            {
                // Get the first selected item
                ListViewItem selectedItem = um_view_lsv.SelectedItems[0];

                // Safely parse the user ID
                if (int.TryParse(selectedItem.Text, out int user_id))
                {
                    // Create and show the user info form
                    using (User_Info user_Info = new User_Info(id, theme, user_id))
                    {
                        user_Info.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid user ID format", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading user details: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void um_acctype_cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListView();
        }

        private void um_sort_cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListView();
        }

        private void um_search_txt_TextChanged(object sender, EventArgs e)
        {
            ListView();
        }


    }
}