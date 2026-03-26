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
    public partial class OrdersHistory : Form
    {
        List<string[]> lst;
        public OrdersHistory(int payID)
        {
            InitializeComponent();
            lst = OrderPayment.getOrderHistory(payID);
        }

        private void OrdersHistory_Load(object sender, EventArgs e)
        {
            lstOrders.Columns.Add("Order ID", 80);
            lstOrders.Columns.Add("Name", 200);
            lstOrders.Columns.Add("Quantity", 100);
            lstOrders.Columns.Add("Total Price", 120);
            lstOrders.Columns.Add("Request", 245);
            lstOrders.Columns.Add("Status", 100);
            foreach (var row in lst)
            {
                ListViewItem item = new ListViewItem(row[0]);
                item.SubItems.Add(row[1]);
                item.SubItems.Add(row[2]);
                item.SubItems.Add(row[3]);
                item.SubItems.Add(row[4]);
                item.SubItems.Add(row[5]);
                lstOrders.Items.Add(item);
            }
            color_Load();
        }

        private void color_Load()
        {
            string theme = CustomerMenu.Theme;
            switch (theme)
            {
                case "Standard":
                    this.BackColor = SystemColors.Control;
                    lblOrder.ForeColor = SystemColors.ControlText;
                    pnlOrder.BackColor = SystemColors.Menu;
                    lstOrders.BackColor = SystemColors.Window;
                    break;

                case "Retro Beige & Blue":
                    this.BackColor = Color.FromArgb(62, 88, 121);
                    lblOrder.ForeColor = Color.FromArgb(245, 239, 231);
                    pnlOrder.BackColor = Color.FromArgb(216, 196, 182);
                    lstOrders.BackColor = Color.FromArgb(245, 239, 231);
                    break;

                case "Blue Violet":
                    this.BackColor = Color.BlueViolet;
                    lblOrder.ForeColor = Color.GhostWhite;
                    pnlOrder.BackColor = Color.Lavender;
                    lstOrders.BackColor = Color.GhostWhite;
                    break;

                default:
                    this.BackColor = SystemColors.Control;
                    lblOrder.ForeColor = SystemColors.ControlText;
                    pnlOrder.BackColor = SystemColors.Menu;
                    lstOrders.BackColor = SystemColors.Window;
                    break;
            }
        }
    }
}
