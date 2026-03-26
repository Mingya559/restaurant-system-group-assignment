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
    public partial class FoodDetails : Form
    {
        public string retQuantity, retNote;
        MenuCS m1;
        public FoodDetails(string name, string price, string id)
        {
            InitializeComponent();
            m1 = new MenuCS(id, name, price);
        }

        private void FoodDetails_Load(object sender, EventArgs e)
        {
            color_Load();
            picBox.Image = Properties.Resources.questionmark;
            lblName.Text = m1.Name;
            lblPrice.Text = $"Price: {m1.Price}";
            lblDetails.Text = m1.getDetails();
            string pic = m1.getPic();
            switch (pic)
            {
                case "questionmark":
                    picBox.Image = Properties.Resources.questionmark;
                    break;

                case "chicken_rice":
                    picBox.Image = Properties.Resources.chicken_rice;
                    break;

                case "chicken_wings":
                    picBox.Image = Properties.Resources.chicken_wings;
                    break;

                case "grilled_salmon":
                    picBox.Image = Properties.Resources.grilled_salmon;
                    break;

                case "vegan_chickpea_curry":
                    picBox.Image = Properties.Resources.vegan_chickpea_curry;
                    break;

                case "matcha_tiramisu":
                    picBox.Image = Properties.Resources.matcha_tiramisu;
                    break;

                case "chocolate_lava_cake":
                    picBox.Image = Properties.Resources.chocolate_lava_cake;
                    break;

                default:
                    picBox.Image = Properties.Resources.questionmark;
                    break;
            }
        }

        private void color_Load()
        {
            string theme = CustomerMenu.Theme;
            switch (theme)
            {
                case "Standard":
                    this.BackColor = SystemColors.Control;
                    pnlFD.BackColor = SystemColors.Menu;
                    rtxtNote.BackColor = SystemColors.Window;
                    break;

                case "Retro Beige & Blue":
                    this.BackColor = Color.FromArgb(62, 88, 121);
                    pnlFD.BackColor = Color.FromArgb(216, 196, 182);
                    rtxtNote.BackColor = Color.FromArgb(245, 239, 231);
                    break;

                case "Blue Violet":
                    this.BackColor = Color.BlueViolet;
                    pnlFD.BackColor = Color.Lavender;
                    rtxtNote.BackColor = Color.GhostWhite;
                    break;

                default:
                    this.BackColor = SystemColors.Control;
                    pnlFD.BackColor = SystemColors.Menu;
                    rtxtNote.BackColor = SystemColors.Window;
                    break;
            }
        }

        private void btnAddCart_Click(object sender, EventArgs e)
        {
            retQuantity = nupQuantity.Value.ToString();
            retNote = rtxtNote.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
