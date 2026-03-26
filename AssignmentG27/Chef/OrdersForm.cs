using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AssignmentG27
{
    public partial class OrdersForm : Form
    {
        private readonly OrdersManager _ordersManager;

        public OrdersForm()
        {
            InitializeComponent();
            _ordersManager = new OrdersManager();
            LoadOrders();  // Load all orders on form load
        }

        private void LoadOrders()
        {
            try
            {
                OrdersGridView.DataSource = _ordersManager.RetrieveOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (OrdersGridView.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an order to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (CmbStatus.SelectedItem == null)
                {
                    MessageBox.Show("Please select a status.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int orderId = Convert.ToInt32(OrdersGridView.SelectedRows[0].Cells["ord_id"].Value);
                string newStatus = CmbStatus.SelectedItem.ToString();

                Order order = new Order(orderId, newStatus);
                bool success = _ordersManager.UpdateOrderStatus(order);

                if (success)
                {
                    MessageBox.Show("Order status updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                }
                else
                {
                    MessageBox.Show("Failed to update order status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    #region Entity Class
    public class Order
    {
        public int OrderId { get; set; }
        public string Status { get; set; }

        public Order(int orderId, string status)
        {
            OrderId = orderId;
            Status = status;
        }
    }
    #endregion

    #region Abstract Base Class (Abstraction)
    public abstract class DatabaseManager
    {
        protected string connectionString= ConfigurationManager.ConnectionStrings["myCS"].ToString();

        protected SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public abstract DataTable RetrieveAll();
    }
    #endregion

    #region OrdersManager Class (Handles DB logic)
    public class OrdersManager : DatabaseManager
    {
        public override DataTable RetrieveAll()
        {
            return RetrieveOrders();
        }

        public DataTable RetrieveOrders()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    string query = "SELECT * FROM [order]";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve orders.", ex);
            }
        }

        public bool OrderExists(int orderId)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM [order] WHERE ord_id = @OrderID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking if order exists.", ex);
            }
        }

        public bool UpdateOrderStatus(Order order)
        {
            if (!OrderExists(order.OrderId))
                return false;

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE [order] SET ord_status = @Status WHERE ord_id = @OrderID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", order.Status);
                        cmd.Parameters.AddWithValue("@OrderID", order.OrderId);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update order status.", ex);
            }
        }
    }
    #endregion
}
