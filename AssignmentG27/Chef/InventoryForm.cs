// Represents an individual inventory item
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AssignmentG27
{
    // Inventory form with improved OOP structure
    public partial class InventoryForm : Form
    {
        private InventoryManager inventoryManager;
        private string selectedImagePath = string.Empty;

        public InventoryForm()
        {
            InitializeComponent();
            inventoryManager = new InventoryManager();
            LoadInventory();
        }

        private void LoadInventory()
        {
            DataTable inventoryData = inventoryManager.GetAll();
            InventoryGridView.DataSource = inventoryData;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtInventoryName.Text))
            {
                MessageBox.Show("Please enter a valid Ingredient Name.");
                return;
            }

            if (!inventoryManager.IngredientExists(TxtInventoryName.Text.Trim()))
            {
                MessageBox.Show("No ingredient found with the given name.");
                return;
            }

            DataTable dt = inventoryManager.GetAll();
            DataRow row = dt.AsEnumerable().FirstOrDefault(r =>
                r["inv_name"].ToString().Equals(TxtInventoryName.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            if (row != null)
            {
                TxtIngredientId.Text = row["inv_id"].ToString();
                TxtInventoryName.Text = row["inv_name"].ToString();
                NumQuantity.Text = row["inv_quantity"].ToString();
                CmbCategory.Text = row["inv_catagories"].ToString();
                NumPrice.Text = row["inv_price"].ToString();
                CmbStatus.Text = row["inv_status"].ToString();
                TxtStaffId.Text = row["sta_id"].ToString();

                foreach (DataGridViewRow dgvRow in InventoryGridView.Rows)
                {
                    if (Convert.ToInt32(dgvRow.Cells["inv_id"].Value) == Convert.ToInt32(row["inv_id"]))
                    {
                        dgvRow.Selected = true;
                        InventoryGridView.CurrentCell = dgvRow.Cells[0];
                        break;
                    }
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string name = TxtInventoryName.Text;
            string category = CmbCategory.SelectedItem?.ToString();
            int quantity = (int)NumQuantity.Value;
            decimal price = NumPrice.Value;
            string status = CmbStatus.SelectedItem?.ToString();

            if (!int.TryParse(TxtStaffId.Text, out int staffId))
            {
                MessageBox.Show("Invalid staff ID.");
                return;
            }

            if (!inventoryManager.StaffExists(staffId))
            {
                MessageBox.Show("Staff ID not found in the database.");
                return;
            }

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            InventoryItem newItem = new InventoryItem(0, name, category, quantity, price, selectedImagePath, status, staffId);
            inventoryManager.Add(newItem);
            MessageBox.Show("Ingredient added successfully!");
            LoadInventory();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TxtIngredientId.Text, out int ingredientId))
            {
                MessageBox.Show("Invalid Ingredient ID.");
                return;
            }

            string name = TxtInventoryName.Text;
            string category = CmbCategory.SelectedItem?.ToString();
            int quantity = (int)NumQuantity.Value;
            decimal price = NumPrice.Value;
            string status = CmbStatus.SelectedItem?.ToString();

            if (!int.TryParse(TxtStaffId.Text, out int staffId))
            {
                MessageBox.Show("Invalid staff ID.");
                return;
            }

            if (!inventoryManager.StaffExists(staffId))
            {
                MessageBox.Show("Staff ID not found in the database.");
                return;
            }

            InventoryItem updatedItem = new InventoryItem(ingredientId, name, category, quantity, price, selectedImagePath, status, staffId);
            inventoryManager.Edit(updatedItem);
            MessageBox.Show("Ingredient updated successfully!");
            LoadInventory();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(TxtIngredientId.Text, out int ingredientId))
            {
                MessageBox.Show("Invalid Ingredient ID.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure to delete this ingredient?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                inventoryManager.Delete(ingredientId);
                MessageBox.Show("Ingredient deleted.");
                LoadInventory();
            }
        }

        private void BtnUploadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = openFileDialog.FileName;
                    labelImagePath.Text = "Selected: " + Path.GetFileName(selectedImagePath);
                }
            }
        }

    }
    public class InventoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public string Status { get; set; }
        public int StaffId { get; set; }

        public InventoryItem(int id, string name, string category, int quantity, decimal price, string imagePath, string status, int staffId)
        {
            Id = id;
            Name = name;
            Category = category;
            Quantity = quantity;
            Price = price;
            ImagePath = imagePath;
            Status = status;
            StaffId = staffId;
        }
    }

    // Abstract class for common database operations
    public abstract class InventoryDatabaseManager
    {
        protected string connectionString = ConfigurationManager.ConnectionStrings["myCS"].ToString();
        public abstract DataTable GetAll();
        public abstract void Add(object item);
        public abstract void Edit(object item);
        public abstract void Delete(int id);
    }

    // Concrete class that handles inventory-specific database operations
    public class InventoryManager : InventoryDatabaseManager
    {
        public override DataTable GetAll()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM inventory", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public override void Add(object item)
        {
            if (item is InventoryItem inventoryItem)
            {
                string query = "INSERT INTO inventory (inv_name, inv_catagories, inv_quantity, inv_price, inv_image, inv_status, sta_id) " +
                               "VALUES (@name, @category, @quantity, @price, @imgPath, @status, @staffId)";
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", inventoryItem.Name);
                        cmd.Parameters.AddWithValue("@category", inventoryItem.Category);
                        cmd.Parameters.AddWithValue("@quantity", inventoryItem.Quantity);
                        cmd.Parameters.AddWithValue("@price", inventoryItem.Price);
                        cmd.Parameters.AddWithValue("@imgPath", inventoryItem.ImagePath ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@status", inventoryItem.Status);
                        cmd.Parameters.AddWithValue("@staffId", inventoryItem.StaffId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while adding inventory: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        public override void Edit(object item)
        {
            if (item is InventoryItem inventoryItem)
            {
                string query = "UPDATE inventory SET inv_name=@name, inv_catagories=@category, inv_quantity=@quantity, " +
                               "inv_price=@price, inv_image=@imgPath, inv_status=@status, sta_id=@staffId WHERE inv_id=@id";
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", inventoryItem.Id);
                        cmd.Parameters.AddWithValue("@name", inventoryItem.Name);
                        cmd.Parameters.AddWithValue("@category", inventoryItem.Category);
                        cmd.Parameters.AddWithValue("@quantity", inventoryItem.Quantity);
                        cmd.Parameters.AddWithValue("@price", inventoryItem.Price);
                        cmd.Parameters.AddWithValue("@imgPath", inventoryItem.ImagePath ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@status", inventoryItem.Status);
                        cmd.Parameters.AddWithValue("@staffId", inventoryItem.StaffId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while editing inventory: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        public override void Delete(int id)
        {
            string query = "DELETE FROM inventory WHERE inv_id = @id";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting inventory: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public bool StaffExists(int staffId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM staff WHERE sta_id = @staffId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@staffId", staffId);
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking staff existence: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool IngredientExists(string name)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT COUNT(*) FROM inventory WHERE inv_name = @name";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        conn.Open();
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking ingredient existence: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

    }


}