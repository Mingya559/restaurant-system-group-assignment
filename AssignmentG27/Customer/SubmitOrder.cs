using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssignmentG27
{
    public partial class SubmitOrder : Form
    {
        string discountPercent;
        double total, discountAmount, finalPrice;
        ReservationCS rs;
        OrderPayment op;
        public SubmitOrder(List<string[]> cart, int cus_id, int pax)
        {
            InitializeComponent();
            color_Load();
            lstCart.Columns.Add("ID", 35);
            lstCart.Columns.Add("Name", 180);
            lstCart.Columns.Add("Quantity", 80);
            lstCart.Columns.Add("Price", 50);
            lstCart.Columns.Add("Note", 100);
            foreach (var row in cart)
            {
                ListViewItem item = new ListViewItem(row[0]);
                item.SubItems.Add(row[1]);
                item.SubItems.Add(row[2]);
                item.SubItems.Add(row[3]);
                item.SubItems.Add(row[4]);
                total += double.Parse(row[3]);
                lstCart.Items.Add(item);
            }
            if (total > 500)
                discountPercent = "15";
            else if (total > 200)
                discountPercent = "10";
            else if (total > 100)
                discountPercent = "5";
            else if (total > 0)
                discountPercent = "0";
            else
            {
                MessageBox.Show("Error: Negative total price");
                return;
            }
            discountAmount = total * (double.Parse(discountPercent)/100);
            finalPrice = total - discountAmount;
            lblPrice.Text = total.ToString();
            lblDiscountP.Text = discountPercent + "%";
            lblDiscountA.Text = discountAmount.ToString();
            lblTotal.Text = finalPrice.ToString();
            ArrayList payment = new ArrayList();
            payment.Add(discountPercent);
            payment.Add(discountAmount);
            payment.Add(finalPrice);
            rs = new ReservationCS(pax, cus_id);
            op = new OrderPayment(cart, payment);
        }

        private void color_Load()
        {
            string theme = CustomerMenu.Theme;
            switch (theme)
            {
                case "Standard":
                    this.BackColor = SystemColors.Control;
                    pnlSO.BackColor = SystemColors.Menu;
                    lstCart.BackColor = SystemColors.Window;
                    gbPayment.BackColor = SystemColors.Window;
                    break;

                case "Retro Beige & Blue":
                    this.BackColor = Color.FromArgb(62, 88, 121);
                    pnlSO.BackColor = Color.FromArgb(216, 196, 182);
                    lstCart.BackColor = Color.FromArgb(245, 239, 231);
                    gbPayment.BackColor = Color.FromArgb(245, 239, 231);
                    break;

                case "Blue Violet":
                    this.BackColor = Color.BlueViolet;
                    pnlSO.BackColor = Color.Lavender;
                    lstCart.BackColor = Color.GhostWhite;
                    gbPayment.BackColor = Color.GhostWhite;
                    break;

                default:
                    this.BackColor = SystemColors.Control;
                    pnlSO.BackColor = SystemColors.Menu;
                    lstCart.BackColor = SystemColors.Window;
                    gbPayment.BackColor = SystemColors.Window;
                    break;
            }
        }

        private void Payment()
        {
            bool paid = false;
            Payment p1 = new Payment();
            p1.FormClosed += (a, b) => paid = true;
            p1.ShowDialog();
            if (paid)
            {
                if (rs.autoReservation())
                {
                    op.insertOrder(rs.ResID);
                    op.insertPayment(rs.ResID);
                    MessageBox.Show("Payment Successful");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                    MessageBox.Show("Failed to update reservation");
            }
        }

        private void picVisa_Click(object sender, EventArgs e)
        {
            Payment();
        }

        private void picPayPal_Click(object sender, EventArgs e)
        {
            Payment();
        }

        private void picAlipay_Click(object sender, EventArgs e)
        {
            Payment();
        }

        private void picWechat_Click(object sender, EventArgs e)
        {
            Payment();
        }

        private void picTNG_Click(object sender, EventArgs e)
        {
            Payment();
        }

        private void picFPX_Click(object sender, EventArgs e)
        {
            Payment();
        }

        private void picCounter_Click(object sender, EventArgs e)
        {
            Payment();
        }

        private void lblCounter_Click(object sender, EventArgs e)
        {
            Payment();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
