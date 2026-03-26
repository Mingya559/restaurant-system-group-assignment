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
    public partial class Sales_Report : Form
    {
        int id;
        string theme;
        public Sales_Report()
        {
            InitializeComponent();
        }
        public Sales_Report(int i, string t)
        {
            id = i;
            theme = t;
            InitializeComponent();
        }
        private void ListView()
        {
            try
            {
                sr_view_lsv.Items.Clear();
                sr_view_lsv.BeginUpdate(); // Prevent flickering during updates

                // Use SalesReport class instead of CustomerFeedback
                SalesReport salesReport = new SalesReport();
                ArrayList salesData = salesReport.GetSalesReport(
                    sr_sort_cmb.SelectedIndex,
                    sr_search_txt.Text
                );

                // Check if we have complete records (6 fields per record)
                int completeRecords = salesData.Count / 6;

                for (int i = 0; i < completeRecords; i++)
                {
                    int baseIndex = i * 6;
                    ListViewItem item = new ListViewItem(salesData[baseIndex].ToString());       // Order ID
                    item.SubItems.Add(salesData[baseIndex + 1].ToString());                      // Menu Name
                    item.SubItems.Add(salesData[baseIndex + 2].ToString());                      // Categories
                    item.SubItems.Add(Convert.ToDateTime(salesData[baseIndex + 3]).ToString("g")); // DateTime
                    item.SubItems.Add(salesData[baseIndex + 4].ToString());                      // Quantity
                    item.SubItems.Add(salesData[baseIndex + 5].ToString());                      // Chef Name

                    sr_view_lsv.Items.Add(item);
                }

                if (sr_view_lsv.Items.Count == 0)
                {
                    ListViewItem emptyItem = new ListViewItem("No sales records found");
                    emptyItem.SubItems.Add("");
                    emptyItem.SubItems.Add("");
                    emptyItem.SubItems.Add("");
                    emptyItem.SubItems.Add("");
                    emptyItem.SubItems.Add("");
                    sr_view_lsv.Items.Add(emptyItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sales data: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                sr_view_lsv.EndUpdate();
                sr_view_lsv.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            }
        }
        private void Form7_Load(object sender, EventArgs e)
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
            sr_view_lsv.Columns.Clear();
            sr_view_lsv.View = View.Details;
            sr_view_lsv.FullRowSelect = true;

            // Adjust column widths as needed
            sr_view_lsv.Columns.Add("Order Id", 80);
            sr_view_lsv.Columns.Add("Menu Name", 150);
            sr_view_lsv.Columns.Add("Menu Categories", 150); // Fixed typo in "Categories"
            sr_view_lsv.Columns.Add("DateTime", 120);
            sr_view_lsv.Columns.Add("Quantity", 70);
            sr_view_lsv.Columns.Add("Chef", 120); // Fixed spelling of "Chef"

            // Add double buffering to reduce flicker
            typeof(ListView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.SetProperty,
                null, sr_view_lsv, new object[] { true });

            ListView();
        }

        private void um_lbl_Click(object sender, EventArgs e)
        {
            User_Management user_Management = new User_Management(id, theme);
            user_Management.ShowDialog();
        }

        private void sr_lbl_Click(object sender, EventArgs e)
        {
            Form7_Load(sender, e);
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

        private void fb_view_lsv_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void sr_search_txt_TextChanged(object sender, EventArgs e)
        {
            ListView();
        }

        private void sr_sort_cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListView();
        }
    }
}
