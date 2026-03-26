using System;
using System.Drawing;
using System.Windows.Forms;

namespace AssignmentG27
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

        }
        // when Order btn is clicked Order Interface Opens
        private void BtnOrders_Click_1(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm();
            ordersForm.Show();
        }
        // Function to Open Profile Section
        private void BtnProfile_Click(object sender, EventArgs e)
        {
            ProfileForm profileForm = new ProfileForm();
            profileForm.Show();
        }
        // Function to Open Inventory Section
        private void BtnInventory_Click_1(object sender, EventArgs e)
        {
            InventoryForm inventoryForm = new InventoryForm();
            inventoryForm.Show();
        }
    }
}