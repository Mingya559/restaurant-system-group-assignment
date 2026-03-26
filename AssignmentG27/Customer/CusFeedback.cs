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
    public partial class CusFeedback : Form
    {
        int cusID;
        public CusFeedback(int cusID)
        {
            InitializeComponent();
            this.cusID = cusID;
        }

        private void CusFeedback_Load(object sender, EventArgs e)
        {
            ArrayList lstPaymentID = OrderPayment.getPaymentID(cusID);
            foreach (int i in lstPaymentID)
            {
                cmbPaymentID.Items.Add(i);
            }
            cmbPaymentID.SelectedIndex = 0;
            color_Load();
        }

        private void color_Load()
        {
            string theme = CustomerMenu.Theme;
            switch (theme)
            {
                case "Standard":
                    this.BackColor = SystemColors.Control;
                    lblFeedback.ForeColor = SystemColors.ControlText;
                    pnlFeedback.BackColor = SystemColors.Menu;
                    txtFeedback.BackColor = SystemColors.Window;
                    cmbPaymentID.BackColor = SystemColors.Window;
                    cmbRating.BackColor = SystemColors.Window;
                    break;

                case "Retro Beige & Blue":
                    this.BackColor = Color.FromArgb(62, 88, 121);
                    lblFeedback.ForeColor = Color.FromArgb(245, 239, 231);
                    pnlFeedback.BackColor = Color.FromArgb(216, 196, 182);
                    txtFeedback.BackColor = Color.FromArgb(245, 239, 231);
                    cmbPaymentID.BackColor = Color.FromArgb(245, 239, 231);
                    cmbRating.BackColor = Color.FromArgb(245, 239, 231);
                    break;

                case "Blue Violet":
                    this.BackColor = Color.BlueViolet;
                    lblFeedback.ForeColor = Color.GhostWhite;
                    pnlFeedback.BackColor = Color.Lavender;
                    txtFeedback.BackColor = Color.GhostWhite;
                    cmbPaymentID.BackColor = Color.GhostWhite;
                    cmbRating.BackColor = Color.GhostWhite;
                    break;

                default:
                    this.BackColor = SystemColors.Control;
                    lblFeedback.ForeColor = SystemColors.ControlText;
                    pnlFeedback.BackColor = SystemColors.Menu;
                    txtFeedback.BackColor = SystemColors.Window;
                    cmbPaymentID.BackColor = SystemColors.Window;
                    cmbRating.BackColor = SystemColors.Window;
                    break;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cmbRating.Text.Length > 0)
            {
                if (OrderPayment.updateFeedback(int.Parse(cmbPaymentID.Text), txtFeedback.Text, int.Parse(cmbRating.Text)))
                {
                    MessageBox.Show("Feedback Sent");
                    this.Close();
                }
                else
                    MessageBox.Show("Failed to send feedback");

            }
            else
                MessageBox.Show("Please give us a rating");
        }
    }
}
