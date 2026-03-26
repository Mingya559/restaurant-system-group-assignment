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
    public partial class MakeReservation : Form
    {
        int cusID;
        public MakeReservation(int cus_id)
        {
            InitializeComponent();
            cusID = cus_id;
            color_Load();
        }

        private void color_Load()
        {
            string theme = CustomerMenu.Theme;
            switch (theme)
            {
                case "Standard":
                    this.BackColor = SystemColors.Control;
                    lblRes.ForeColor = SystemColors.ControlText;
                    pnlRes.BackColor = SystemColors.Menu;
                    txtRequest.BackColor = SystemColors.Window;
                    break;

                case "Retro Beige & Blue":
                    this.BackColor = Color.FromArgb(62, 88, 121);
                    lblRes.ForeColor = Color.FromArgb(245, 239, 231);
                    pnlRes.BackColor = Color.FromArgb(216, 196, 182);
                    txtRequest.BackColor = Color.FromArgb(245, 239, 231);
                    break;

                case "Blue Violet":
                    this.BackColor = Color.BlueViolet;
                    lblRes.ForeColor = Color.GhostWhite;
                    pnlRes.BackColor = Color.Lavender;
                    txtRequest.BackColor = Color.GhostWhite;
                    break;

                default:
                    this.BackColor = SystemColors.Control;
                    lblRes.ForeColor = SystemColors.ControlText;
                    pnlRes.BackColor = SystemColors.Menu;
                    txtRequest.BackColor = SystemColors.Window;
                    break;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DateTime reservationtime = timeDate.Value;
            string request = txtRequest.Text;
            ReservationCS rs = new ReservationCS(int.Parse(nudPax.Value.ToString()), cusID);
            if (rs.cusReservation(reservationtime, request))
                MessageBox.Show("Reservation request send");
            else
                MessageBox.Show("Failed to send reservation request");
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
