using System;
using System.Data;
using System.Windows.Forms;
using System.Configuration;
using System.Drawing;
using System.Data.SqlClient;

namespace AssignmentG27
{
    public partial class Coordinator : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["MyCS"].ToString();

        public Coordinator()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // Panel Management
        private void ShowPanel(Panel panel)
        {
            panelManageReservation.Visible = false;
            panelViewRequest.Visible = false;
            panelUpdateStatus.Visible = false;
            panelEditProfile.Visible = false;
            panel.Visible = true;
        }

        // Main Button Click Handlers
        private void btnManageReservation_Click(object sender, EventArgs e)
        {
            ShowPanel(panelManageReservation);
            LoadReservation();
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            ShowPanel(panelUpdateStatus);
            LoadReservation();
        }

        private void btnViewRequest_Click(object sender, EventArgs e)
        {
            ShowPanel(panelViewRequest);
            LoadReservation();
        }

        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            ShowPanel(panelEditProfile);
            LoadCoordinatorProfile();
        }

        // Reservation Management

        private void LoadReservation()
        {
            listViewManageReservations.Items.Clear();
            listViewUpdateStatus.Items.Clear();
            listViewViewRequests.Items.Clear();

            // Set up ListView for column headers (recreate each time if needed)
            foreach (ListView listView in new ListView[] { listViewManageReservations, listViewUpdateStatus, listViewViewRequests })
            {
                listView.Columns.Clear();
                listView.View = View.Details;
                listView.FullRowSelect = true;
                listView.GridLines = true;
                listView.Columns.Add("ReservationID", 80);
                listView.Columns.Add("CustomerID", 80);
                listView.Columns.Add("HallID", 80);
                listView.Columns.Add("Capacity", 80);
                listView.Columns.Add("DateTime", 120);
                listView.Columns.Add("Request", 150);
                listView.Columns.Add("Status", 100);
                listView.Columns.Add("Reply", 150);
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM reservation";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new ListViewItem(reader["res_id"].ToString());

                        // Handle NULL values
                        item.SubItems.Add(reader["cus_id"]?.ToString() ?? "N/A");
                        item.SubItems.Add(reader["hall_id"]?.ToString() ?? "N/A");
                        item.SubItems.Add(reader["res_cusamount"]?.ToString() ?? "0");
                        item.SubItems.Add(Convert.ToDateTime(reader["res_datetime"]).ToString("MM/dd/yyyy hh:mm tt"));
                        item.SubItems.Add(reader["res_request"]?.ToString() ?? "");
                        item.SubItems.Add(reader["res_status"]?.ToString() ?? "Pending");
                        item.SubItems.Add(reader["reply_message"]?.ToString() ?? "");

                        // Add to all ListViews
                        listViewManageReservations.Items.Add((ListViewItem)item.Clone());
                        listViewUpdateStatus.Items.Add((ListViewItem)item.Clone());
                        listViewViewRequests.Items.Add((ListViewItem)item.Clone());
                    }
                }
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateReservationFields())
            {
                AddReservation();
                LoadReservation();
                ClearFields();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listViewManageReservations.SelectedItems.Count > 0)
            {
                EditReservation();
                LoadReservation();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please select a reservation to edit.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listViewManageReservations.SelectedItems.Count > 0)
            {
                if (MessageBox.Show("Confirm deletion?", "Delete Reservation",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    DeleteReservation();
                    LoadReservation();
                }
            }
            else
            {
                MessageBox.Show("Please select a reservation to delete.");
            }
        }

        // Database Operations
        private void AddReservation()
        {
            try
            {
                int customerId = Convert.ToInt32(txtCustomerID.Text);
                int hallId = Convert.ToInt32(txtHallID.Text);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 1. FIRST Check if customer exists
                    bool customerExists;
                    using (SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM customer WHERE cus_id = @customerId", con))
                    {
                        checkCmd.Parameters.AddWithValue("@customerId", customerId);
                        customerExists = (int)checkCmd.ExecuteScalar() > 0;
                    }

                    if (!customerExists)
                    {
                        MessageBox.Show($"Customer ID {customerId} does not exist!");
                        return;
                    }

                    // 2. Check if hall exists
                    bool hallExists;
                    using (SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM hall WHERE hall_id = @hallId", con))
                    {
                        checkCmd.Parameters.AddWithValue("@hallId", hallId);
                        hallExists = (int)checkCmd.ExecuteScalar() > 0;
                    }

                    if (!hallExists)
                    {
                        MessageBox.Show($"Hall ID {hallId} does not exist!");
                        return;
                    }

                    // 3. Only proceed if both exist
                    string query = @"INSERT INTO reservation 
                          (res_cusamount, res_datetime, res_request, res_status, hall_id, cus_id) 
                          VALUES (@capacity, @date, @request, @status, @hall, @customer)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@customer", customerId);
                        cmd.Parameters.AddWithValue("@hall", hallId);
                        cmd.Parameters.AddWithValue("@capacity", Convert.ToInt32(txtCapacity.Text));
                        cmd.Parameters.AddWithValue("@date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@request", txtRequest.Text);
                        cmd.Parameters.AddWithValue("@status", "Pending");



                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Reservation added successfully!");
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers ");
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
        private void EditReservation()
        {
            try
            {
                if (listViewManageReservations.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a reservation to edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int resId = Convert.ToInt32(listViewManageReservations.SelectedItems[0].SubItems[0].Text);
                int customerId = Convert.ToInt32(txtCustomerID.Text);
                int hallId = Convert.ToInt32(txtHallID.Text);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // 1. Check if customer exists
                    bool customerExists;
                    using (SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM customer WHERE cus_id = @customerId", con))
                    {
                        checkCmd.Parameters.AddWithValue("@customerId", customerId);
                        customerExists = (int)checkCmd.ExecuteScalar() > 0;
                    }

                    if (!customerExists)
                    {
                        MessageBox.Show($"Customer ID {customerId} does not exist!");
                        return;
                    }

                    // 2. Check if hall exists
                    bool hallExists;
                    using (SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM hall WHERE hall_id = @hallId", con))
                    {
                        checkCmd.Parameters.AddWithValue("@hallId", hallId);
                        hallExists = (int)checkCmd.ExecuteScalar() > 0;
                    }

                    if (!hallExists)
                    {
                        MessageBox.Show($"Hall ID {hallId} does not exist!");
                        return;
                    }

                    // 3. Proceed to update if both exist
                    string query = @"UPDATE reservation 
                             SET res_cusamount = @capacity, 
                                 res_datetime = @date, 
                                 res_request = @request, 
                                 res_status = @status, 
                                 hall_id = @hall, 
                                 cus_id = @customer 
                             WHERE res_id = @resId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@resId", resId);
                        cmd.Parameters.AddWithValue("@customer", customerId);
                        cmd.Parameters.AddWithValue("@hall", hallId);
                        cmd.Parameters.AddWithValue("@capacity", Convert.ToInt32(txtCapacity.Text));
                        cmd.Parameters.AddWithValue("@date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@request", txtRequest.Text);

                        // Get status from radio buttons
                        string newStatus = "Pending";
                        if (rbConfirmed.Checked) newStatus = "Confirmed";
                        else if (rbCancelled.Checked) newStatus = "Cancelled";
                        cmd.Parameters.AddWithValue("@status", newStatus);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Reservation updated successfully!");

                        }
                        else
                        {
                            MessageBox.Show("No reservation updated. Please check your inputs.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please fill in all fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }


        private void DeleteReservation()
        {
            if (listViewManageReservations.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a reservation to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int res_id = Convert.ToInt32(listViewManageReservations.SelectedItems[0].SubItems[0].Text);

            // Confirm deletion
            DialogResult result = MessageBox.Show("Are you sure you want to delete this reservation?", "Confirm Deletion",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "DELETE FROM reservation WHERE res_id = @res_id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@res_id", res_id);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Reservation deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadReservation();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete reservation.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }


        private string GetAvailableHall(string capacity)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT TOP 1 hall_id FROM hall WHERE hall_capacity >= @capacity AND hall_status = 'Available'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@capacity", capacity);
                    object result = cmd.ExecuteScalar();
                    return result?.ToString() ?? string.Empty;
                }
            }
        }

        private bool ValidateReservationFields()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text) ||
                string.IsNullOrWhiteSpace(txtHallID.Text) ||
                string.IsNullOrWhiteSpace(txtCapacity.Text) ||
                string.IsNullOrWhiteSpace(txtRequest.Text))
            {
                MessageBox.Show("Please fill in all fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            txtCustomerID.Clear();
            txtRequest.Clear();
            txtCapacity.Clear();
            txtHallID.Clear();
        }

        // Additional Button Handlers
        private void button1_Click(object sender, EventArgs e)
        {
            if (listViewUpdateStatus.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a reservation.");
                return;
            }

            if (!rbConfirmed.Checked && !rbCancelled.Checked && !rbPending.Checked)
            {
                MessageBox.Show("Please select a status.");
                return;
            }

            UpdateReservationStatus();
        }

        private void UpdateReservationStatus()
        {
            try
            {
                string newStatus = "";

                // Determine which radio button is selected
                if (rbConfirmed.Checked)
                    newStatus = "Confirmed";
                else if (rbCancelled.Checked)
                    newStatus = "Cancelled";
                else if (rbPending.Checked)
                    newStatus = "Pending";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE reservation SET res_status = @status WHERE res_id = @resId";

                    int updatedCount = 0;

                    foreach (ListViewItem item in listViewUpdateStatus.SelectedItems)
                    {
                        int resId = Convert.ToInt32(item.SubItems[0].Text);

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@status", newStatus);
                            cmd.Parameters.AddWithValue("@resId", resId);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                updatedCount++;
                            }
                        }
                    }

                    if (updatedCount > 0)
                    {
                        MessageBox.Show("Status updated successfully");
                        LoadReservation();
                    }
                    else
                    {
                        MessageBox.Show("No reservations were updated. Please try again.");
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnReply_Click_1(object sender, EventArgs e)
        {
            ReplyToRequest();
            LoadReservation();
        }

        private void LoadRequests()
        {
            try
            {
                listViewViewRequests.Items.Clear();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT res_id, cus_id,res_request, reply_message FROM reservation WHERE res_request IS NOT NULL";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem item = new ListViewItem(reader["res_id"].ToString()); // Reservation ID
                                item.SubItems.Add(reader["cus_id"].ToString()); // Customer Name
                                item.SubItems.Add(reader["res_request"].ToString()); // Customer Request
                                item.SubItems.Add(reader["reply_message"]?.ToString() ?? "No Reply"); // Reply (if exists)
                                listViewViewRequests.Items.Add(item);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}");
            }
        }

        private void ReplyToRequest()
        {
            try
            {
                if (listViewViewRequests.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a customer request to reply.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtReplyMessage.Text))
                {
                    MessageBox.Show("Please enter a reply message.", "Error");
                    return;
                }

                int resId = Convert.ToInt32(listViewViewRequests.SelectedItems[0].SubItems[0].Text);
                string replyMessage = txtReplyMessage.Text;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE reservation SET reply_message = @reply WHERE res_id = @resId";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@reply", replyMessage);
                        cmd.Parameters.AddWithValue("@resId", resId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Reply sent successfully!", "Success");
                            LoadRequests(); // Refresh ListView
                        }
                        else
                        {
                            MessageBox.Show("Failed to send reply. Please try again.", "Error");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}");
            }
        }






        private void button3_Click(object sender, EventArgs e)
        {
            if (ValidateProfileFields())
            {
                UpdateCoordinatorProfile();
            }
        }
        private int currentStaffId;
        private void LoadCoordinatorProfile()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Assuming there's only one staff member (the coordinator)
                    string query = "SELECT TOP 1 sta_id, sta_name, sta_email, sta_contact FROM staff";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            currentStaffId = Convert.ToInt32(reader["sta_id"]);
                            txtReservationCoordinatorID.Text = currentStaffId.ToString();
                            txtFullName.Text = reader["sta_name"].ToString();
                            txtBusinessEmail.Text = reader["sta_email"].ToString();
                            txtPhoneNumber.Text = reader["sta_contact"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("No staff profile found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading profile: {ex.Message}");
            }
        }

        private bool ValidateProfileFields()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter your full name.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBusinessEmail.Text) || !txtBusinessEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Please enter your phone number.");
                return false;
            }

            return true;
        }


        private void UpdateCoordinatorProfile()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"UPDATE staff 
                           SET sta_name = @name,
                               sta_email = @email,
                               sta_contact = @phone
                           WHERE sta_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", currentStaffId);
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@email", txtBusinessEmail.Text);
                        cmd.Parameters.AddWithValue("@phone", txtPhoneNumber.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Profile updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No changes were made.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating profile: {ex.Message}");
            }
        }

        private void btnChangeColour_Click(object sender, EventArgs e)
        {
      
            Color[] namedColors = {
            Color.LightPink,
            Color.LightBlue,
            Color.LightGreen,
            Color.PeachPuff,
            Color.Plum,
            Color.PaleGreen,
            Color.PaleTurquoise,
            Color.Bisque,
            Color.Khaki,
            Color.Thistle,
            Color.NavajoWhite,
            Color.Lavender,
            Color.MistyRose,
            Color.Honeydew,
            Color.Beige,
            Color.PapayaWhip,
            Color.AliceBlue,
            Color.SeaShell,
            Color.Gainsboro,
            Color.Moccasin,
            Color.PowderBlue,
            Color.AntiqueWhite,
            Color.OldLace,
            Color.Wheat,
            Color.LemonChiffon
    };

            Random random = new Random();
            panelLeft.BackColor = namedColors[random.Next(0, namedColors.Length)];

            // Display the exact .NET color name
            lblColourName.Text = $"{panelLeft.BackColor.Name}";
            lblColourName.ForeColor = ContrastColor(panelLeft.BackColor);
        }

        // Helper method for text visibility
        private Color ContrastColor(Color bgColor)
        {
            double luminance = (0.299 * bgColor.R + 0.587 * bgColor.G + 0.114 * bgColor.B) / 255;
            return luminance > 0.5 ? Color.Black : Color.White;
        }
    }
}

