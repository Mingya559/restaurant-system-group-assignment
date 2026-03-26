using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AssignmentG27
{
    // ProfileForm for displaying and updating the staff profile
    public partial class ProfileForm : Form
    {
        public ProfileForm()
        {
            InitializeComponent();
        }

        // This function is triggered when the "Update Profile" button is clicked
        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            // Check if all fields are filled out
            if (string.IsNullOrWhiteSpace(TxtStaffId.Text) ||
                string.IsNullOrWhiteSpace(TxtName.Text) ||
                string.IsNullOrWhiteSpace(TxtEmail.Text) ||
                string.IsNullOrWhiteSpace(TxtPhone.Text) ||
                string.IsNullOrWhiteSpace(TxtSalary.Text)) // Changed TxtPassword to TxtSalary
            {
                MessageBox.Show("Please fill in all fields before updating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate Staff ID: It should be a number
            if (!int.TryParse(TxtStaffId.Text.Trim(), out int staffId))
            {
                MessageBox.Show("Invalid Staff ID! Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Email format
            if (!IsValidEmail(TxtEmail.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Phone Number format (10 digits)
            if (!IsValidPhoneNumber(TxtPhone.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Salary to ensure it's a valid decimal value
            if (!decimal.TryParse(TxtSalary.Text.Trim(), out decimal salary))
            {
                MessageBox.Show("Please enter a valid salary amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Create a StaffProfile object using the entered Staff ID
            StaffProfile staff = new StaffProfile(staffId);

            // Check if Staff exists in the database
            if (!staff.StaffExists())
            {
                MessageBox.Show("Staff ID not found! No changes made.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update the properties of the StaffProfile object with new data from text fields
            staff.Name = TxtName.Text.Trim();
            staff.Email = TxtEmail.Text.Trim();
            staff.PhoneNo = TxtPhone.Text.Trim();
            staff.Salary = salary; // Assign salary instead of password

            // Call the method to update the profile in the database
            try
            {
                if (staff.UpdateProfile())
                {
                    MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to update profile!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper function to validate email format
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9_+&*-]+(?:\.[a-zA-Z0-9_+&*-]+)*@(?:[a-zA-Z0-9-]+\.)+[a-zA-Z]{2,7}$";
            Regex regex = new Regex(pattern);
            return regex.IsMatch(email);
        }

        // Helper function to validate phone number format (10 digits)
        private bool IsValidPhoneNumber(string phoneNumber)
        {
            string pattern = @"^\d{10}$";  // Adjust this pattern as per the valid phone number format
            Regex regex = new Regex(pattern);
            return regex.IsMatch(phoneNumber);
        }
    }

    // StaffProfile class that handles database operations related to staff profiles
    public class StaffProfile
    {
        // Connection string to the database (replace with actual connection string)
        private string connectionString = ConfigurationManager.ConnectionStrings["myCS"].ToString();

        // Properties of the StaffProfile
        public int StaffID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public decimal Salary { get; set; }
        public int UserID { get; set; }

        // Constructor to initialize a StaffProfile object with Staff ID
        public StaffProfile(int staffId)
        {
            StaffID = staffId;
            LoadProfile();  // Load the profile data when the object is created
        }

        // Function to check if the Staff exists in the database
        public bool StaffExists()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM staff WHERE sta_id = @StaffID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StaffID", StaffID);
                    return (int)cmd.ExecuteScalar() > 0;  // Return true if Staff exists
                }
            }
        }

        // Function to load the Staff's profile data from the database
        private void LoadProfile()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT sta_name, sta_email, sta_contact, sta_salary, user_id FROM staff WHERE sta_id = @StaffID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StaffID", StaffID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())  // If Staff data is found
                        {
                            Name = reader["sta_name"].ToString();
                            Email = reader["sta_email"].ToString();
                            PhoneNo = reader["sta_contact"].ToString();
                            Salary = (decimal)reader["sta_salary"];
                        }
                    }
                }
            }
        }

        // Function to update the Staff's profile in the database
        public bool UpdateProfile()
        {
            if (!StaffExists()) return false;  // If Staff doesn't exist, return false

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE staff SET sta_name = @Name, sta_email = @Email, sta_contact = @PhoneNo, sta_salary = @Salary,user_id=@UserID WHERE sta_id = @StaffID"; // Changed Password to Salary
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add updated data as parameters to the SQL command
                    cmd.Parameters.AddWithValue("@Name", Name);
                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                    cmd.Parameters.AddWithValue("@Salary", Salary); // Changed Password to Salary
                    cmd.Parameters.AddWithValue("@StaffID", StaffID);
                    cmd.Parameters.AddWithValue("@UserID", UserID);

                    int rowsAffected = cmd.ExecuteNonQuery();  // Execute the update query
                    return rowsAffected > 0;  // If rows were updated, return true
                }
            }
        }
    }
}
