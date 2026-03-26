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
    public partial class Customer_Feedback : Form
    {
        int id;
        string theme;
        public Customer_Feedback()
        {
            InitializeComponent();
        }
        public Customer_Feedback(int i, string t)
        {
            id = i;
            theme = t;
            InitializeComponent();
        }
        private void ListView()
        {
            try
            {
                fb_view_lsv.Items.Clear();
                fb_view_lsv.BeginUpdate(); // Prevent flickering during updates

                CustomerFeedback customerfeedback = new CustomerFeedback();
                ArrayList feedbackData = customerfeedback.ViewCustomerFeedback(
                    fb_sort_cmb.SelectedIndex,
                    fb_search_txt.Text
                );

                // Check if we have complete records (4 fields per record)
                int completeRecords = feedbackData.Count / 4;

                for (int i = 0; i < completeRecords; i++)
                {
                    int baseIndex = i * 4;
                    ListViewItem item = new ListViewItem(feedbackData[baseIndex].ToString());       // ID
                    item.SubItems.Add(feedbackData[baseIndex + 1].ToString());                      // User Name
                    item.SubItems.Add(Convert.ToDateTime(feedbackData[baseIndex + 2]).ToString("g")); // DateTime
                    item.SubItems.Add(feedbackData[baseIndex + 3].ToString());                      // Rating

                    fb_view_lsv.Items.Add(item);
                }

                if (fb_view_lsv.Items.Count == 0)
                {
                    ListViewItem emptyItem = new ListViewItem("No feedback found");
                    emptyItem.SubItems.Add("");
                    emptyItem.SubItems.Add("");
                    emptyItem.SubItems.Add("");
                    fb_view_lsv.Items.Add(emptyItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading feedback: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                fb_view_lsv.EndUpdate();
                fb_view_lsv.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            }
        }
        private void Customer_Feedback_Load(object sender, EventArgs e)
        {
            this.um_lbl.Click += new EventHandler(this.um_lbl_Click);
            this.sr_lbl.Click += new EventHandler(this.sr_lbl_Click);
            this.cf_lbl.Click += new EventHandler(this.cf_lbl_Click);
            this.p_lbl.Click += new EventHandler(this.p_lbl_Click);
            this.logout_lbl.Click += new EventHandler(this.logout_lbl_Click);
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
            fb_view_lsv.Columns.Clear();
            fb_view_lsv.View = View.Details;
            fb_view_lsv.Columns.Add("Id", 50);
            fb_view_lsv.Columns.Add("User Name", 150);
            fb_view_lsv.Columns.Add("Date Time", 150);
            fb_view_lsv.Columns.Add("Rating", 50);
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
            Customer_Feedback_Load(sender, e);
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

        private void fb_search_txt_TextChanged(object sender, EventArgs e)
        {
            ListView();
        }

        private void fb_sort_cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListView();
        }

        private void fb_view_lsv_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndex = fb_view_lsv.SelectedIndices[0];
            ListViewItem selectedItem = fb_view_lsv.Items[selectedIndex];
            int user_id = Int32.Parse(selectedItem.Text);
            Feedback_Info feedback_Info = new Feedback_Info(id, theme, user_id);
            feedback_Info.ShowDialog();
        }
    }
}
