using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AssignmentG27
{
    public partial class CustomerMenu : Form
    {
        FormSettings fs;
        CustomerCS cs;
        ArrayList cusInf;
        private int cusID;
        private static string theme;

        public static string Theme { get { return theme; } }

        public CustomerMenu(int user_id)
        {
            InitializeComponent();
            fs = new FormSettings(user_id);
            cs = new CustomerCS(user_id);
            cusID = cs.Id;
            color_Load();
        }

        private void color_Load()
        {
            theme = fs.Theme;
            switch (theme)
            {
                case "Standard":
                    this.BackColor = SystemColors.Control;
                    lblRestaurant.ForeColor = SystemColors.ControlText;
                    linkFeedBack.LinkColor = Color.Blue;
                    ctrMenu.BackColor = SystemColors.Menu;
                    ctrReservation.BackColor = SystemColors.Menu;
                    ctrOrderHistory.BackColor = SystemColors.Menu;
                    ctrProfile.BackColor = SystemColors.Menu;
                    lstMenu.BackColor = SystemColors.Window;
                    lstCart.BackColor = SystemColors.Window;
                    lstReservation.BackColor = SystemColors.Window;
                    lstOrderHistory.BackColor = SystemColors.Window;
                    pnlProfile.BackColor = SystemColors.Window;
                    cmbColor.SelectedIndex = 0;
                    break;

                case "Retro Beige & Blue":
                    this.BackColor = Color.FromArgb(62, 88, 121);
                    lblRestaurant.ForeColor = Color.FromArgb(245, 239, 231);
                    linkFeedBack.LinkColor = Color.FromArgb(245, 239, 231);
                    ctrMenu.BackColor = Color.FromArgb(216, 196, 182);
                    ctrReservation.BackColor = Color.FromArgb(216, 196, 182);
                    ctrOrderHistory.BackColor = Color.FromArgb(216, 196, 182);
                    ctrProfile.BackColor = Color.FromArgb(216, 196, 182);
                    lstMenu.BackColor = Color.FromArgb(245, 239, 231);
                    lstCart.BackColor = Color.FromArgb(245, 239, 231);
                    lstReservation.BackColor = Color.FromArgb(245, 239, 231);
                    lstOrderHistory.BackColor = Color.FromArgb(245, 239, 231);
                    pnlProfile.BackColor = Color.FromArgb(245, 239, 231);
                    cmbColor.SelectedIndex = 1;
                    break;

                case "Blue Violet":
                    this.BackColor = Color.BlueViolet;
                    lblRestaurant.ForeColor = Color.GhostWhite;
                    linkFeedBack.LinkColor = Color.GhostWhite;
                    ctrMenu.BackColor = Color.Lavender;
                    ctrReservation.BackColor = Color.Lavender;
                    ctrOrderHistory.BackColor = Color.Lavender;
                    ctrProfile.BackColor = Color.Lavender;
                    lstMenu.BackColor = Color.GhostWhite;
                    lstCart.BackColor = Color.GhostWhite;
                    lstReservation.BackColor = Color.GhostWhite;
                    lstOrderHistory.BackColor= Color.GhostWhite;
                    pnlProfile.BackColor = Color.GhostWhite;
                    cmbColor.SelectedIndex = 2;
                    break;

                default:
                    this.BackColor = SystemColors.Control;
                    lblRestaurant.ForeColor = SystemColors.ControlText;
                    linkFeedBack.LinkColor = Color.Blue;
                    ctrMenu.BackColor = SystemColors.Menu;
                    ctrReservation.BackColor = SystemColors.Menu;
                    ctrOrderHistory.BackColor = SystemColors.Menu;
                    ctrProfile.BackColor = SystemColors.Menu;
                    lstMenu.BackColor = SystemColors.Window;
                    lstCart.BackColor = SystemColors.Window;
                    lstReservation.BackColor = SystemColors.Window;
                    lstOrderHistory.BackColor = SystemColors.Window;
                    pnlProfile.BackColor = SystemColors.Window;
                    cmbColor.SelectedIndex = 0;
                    break;
            }
        }

        private void CustomerMenu_Load(object sender, EventArgs e)
        {
            //Menu Tab
            lstMenu.Columns.Add("ID", 40);
            lstMenu.Columns.Add("Name", 340);
            lstMenu.Columns.Add("Catogories", 120);
            lstMenu.Columns.Add("Price", 65);
            lstMenu.Columns.Add("Status", 105);
            lstMenu.Items.Clear();

            lstCart.Columns.Add("ID", 40);
            lstCart.Columns.Add("Name", 120);
            lstCart.Columns.Add("Quantity", 80);
            lstCart.Columns.Add("Price", 60);
            lstCart.Columns.Add("Note", 0);
            lstCart.Items.Clear();

            //Reservation Tab
            lstReservation.Columns.Add("Reservation ID", 130);
            lstReservation.Columns.Add("Customer Amount", 160);
            lstReservation.Columns.Add("Datetime", 180);
            lstReservation.Columns.Add("Hall ID", 110);
            lstReservation.Columns.Add("Table ID", 110);
            lstReservation.Columns.Add("Staff ID", 110);
            lstReservation.Columns.Add("Status", 195);

            //Order History Tab
            lstOrderHistory.Columns.Add("Payment ID", 110);
            lstOrderHistory.Columns.Add("Datetime", 150);
            lstOrderHistory.Columns.Add("Food Quantity", 115);
            lstOrderHistory.Columns.Add("Amount", 90);
            lstOrderHistory.Columns.Add("Discount Percent", 135);
            lstOrderHistory.Columns.Add("Discount Amount", 135);
            lstOrderHistory.Columns.Add("Final Amount", 135);
            lstOrderHistory.Columns.Add("Status", 120);

            pageRefresh();
        }

        private void pageRefresh()
        {
            lstMenu.Items.Clear();
            List<string[]> menu = MenuCS.getMenu();
            foreach (var row in menu)
            {
                ListViewItem item = new ListViewItem(row[0]);
                item.SubItems.Add(row[1]);
                item.SubItems.Add(row[2]);
                item.SubItems.Add(row[3]);
                item.SubItems.Add(row[4]);
                lstMenu.Items.Add(item);
            }
            List<string[]> orderHistory = OrderPayment.getPaymentHistory(cusID);
            lstOrderHistory.Items.Clear();
            foreach (var row in orderHistory)
            {
                ListViewItem item = new ListViewItem(row[0]);
                item.SubItems.Add(row[1]);
                item.SubItems.Add(row[2]);
                item.SubItems.Add(row[3]);
                item.SubItems.Add(row[4]);
                item.SubItems.Add(row[5]);
                item.SubItems.Add(row[6]);
                item.SubItems.Add(row[7]);
                lstOrderHistory.Items.Add(item);
            }
            lstReservation.Items.Clear();
            List<string[]> reservationList = ReservationCS.getReservation(cusID);
            foreach (var row in reservationList)
            {
                ListViewItem item = new ListViewItem(row[0]);
                item.SubItems.Add(row[1]);
                item.SubItems.Add(row[2]);
                item.SubItems.Add(row[3]);
                item.SubItems.Add(row[4]);
                item.SubItems.Add(row[5]);
                item.SubItems.Add(row[6]);
                lstReservation.Items.Add(item);
            }
            //Profile Tab
            cusInf = cs.cusInformation(cusID);
            lblCusName.Text = cusInf[1].ToString();
            lblCusUsername.Text = cusInf[2].ToString();
            lblCusEmail.Text = cusInf[3].ToString();
            lblCusContact.Text = cusInf[4].ToString();

        }

        double total = 0;
        int quantity = 0;
        private void lstMenu_DoubleClick(object sender, EventArgs e)
        {
            if (lstMenu.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstMenu.SelectedItems[0];
                string food_id = selectedItem.SubItems[0].Text;
                string food_name = selectedItem.SubItems[1].Text;
                string food_price = selectedItem.SubItems[3].Text;
                MenuCS currentMenu = new MenuCS(food_id, food_name, food_price);
                if (currentMenu.getStatus())
                {
                    FoodDetails fd = new FoodDetails(food_name, food_price, food_id);
                    var result = fd.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        food_price = (double.Parse(food_price) * double.Parse(fd.retQuantity)).ToString();
                        ListViewItem item = new ListViewItem(food_id);
                        item.SubItems.Add(food_name);
                        item.SubItems.Add(fd.retQuantity);
                        item.SubItems.Add(food_price);
                        item.SubItems.Add(fd.retNote);
                        lstCart.Items.Add(item);
                        total += double.Parse(food_price);
                        quantity += int.Parse(fd.retQuantity);
                        lblTotal.Text = $"Total: {total}";
                        lblQuantity.Text = quantity.ToString();
                    }
                }
                else
                    MessageBox.Show("Sorry, the food is unavailable now");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstCart.Items.Clear();
            total = 0;
            quantity = 0;
            lblTotal.Text = $"Total Price: {total}";
            lblQuantity.Text = quantity.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstCart.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstCart.SelectedItems[0];
                double food_price = double.Parse(selectedItem.SubItems[3].Text);
                int food_quantity = int.Parse(selectedItem.SubItems[2].Text);
                total -= food_price;
                quantity -= food_quantity;
                lblTotal.Text = $"Total: {total}";
                lblQuantity.Text = quantity.ToString();
                lstCart.Items.Remove(lstCart.SelectedItems[0]);
            }
            else
                MessageBox.Show("Please select an item to remove");
        }

        private void btnSubmitOrder_Click(object sender, EventArgs e)
        {
            if (lstCart.Items.Count > 0)
            {
                int pax = int.Parse(nPax.Value.ToString());
                List<string[]> cart = new List<string[]>();
                foreach (ListViewItem items in lstCart.Items)
                {
                    string[] row = new string[5];
                    row[0] = items.SubItems[0].Text;
                    row[1] = items.SubItems[1].Text;
                    row[2] = items.SubItems[2].Text;
                    row[3] = items.SubItems[3].Text;
                    row[4] = items.SubItems[4].Text;
                    cart.Add(row);
                }
                SubmitOrder so = new SubmitOrder(cart, cs.Id, pax);
                var paid = so.ShowDialog();
                if (paid == DialogResult.OK)
                {
                    lstCart.Items.Clear();
                    total = 0;
                    quantity = 0;
                    lblTotal.Text = $"Total Price: {total}";
                    lblQuantity.Text = quantity.ToString();
                    pageRefresh();
                    tabControl.SelectedTab = ctrOrderHistory;
                }
            }
            else
                MessageBox.Show("Please select item by double click the menu to submit order");
        }


        private void lstOrderHistory_DoubleClick(object sender, EventArgs e)
        {
            if (lstOrderHistory.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstOrderHistory.SelectedItems[0];
                int payID = int.Parse(selectedItem.SubItems[0].Text);
                OrdersHistory oh = new OrdersHistory(payID);
                oh.ShowDialog();
            }
        }

        private void btnMakeReservation_Click(object sender, EventArgs e)
        {
            MakeReservation mr = new MakeReservation(cusID);
            mr.FormClosed += (a, b) => pageRefresh();
            mr.ShowDialog();
        }

        private void btnEditReservation_Click(object sender, EventArgs e)
        {
            if (lstReservation.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lstReservation.SelectedItems[0];
                int resID = int.Parse(selectedItem.SubItems[0].Text);
                string status = selectedItem.SubItems[6].Text;
                if (status == "Pending")
                {
                    CusEditReservation cer = new CusEditReservation(resID);
                    cer.FormClosed += (a, b) => pageRefresh();
                    cer.ShowDialog();
                }
                else
                    MessageBox.Show("Cannot edit reservation that is processing or complete");
            }
            else
                MessageBox.Show("Please select a reservation to edit");
        }
        private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            fs.updateTheme($"{cmbColor.Text}");
            color_Load();
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            CusEditProfile cep = new CusEditProfile(cusInf);
            cep.FormClosed += (a, b) => pageRefresh();
            cep.ShowDialog();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            CusEditPassword cepwd = new CusEditPassword(cusID);
            cepwd.FormClosed += (a, b) => pageRefresh();
            cepwd.ShowDialog();
        }

        private void linkFeedBack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CusFeedback cfb = new CusFeedback(cusID);
            cfb.ShowDialog();
        }
    }
}
