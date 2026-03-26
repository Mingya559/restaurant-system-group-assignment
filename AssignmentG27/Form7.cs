using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace restaurant_project
{
    public partial class Form7 : Form
    {
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\moham\\OneDrive\\Desktop\\c# labs\\lab4\\restaurant project\\restaurant project\\database.mdf\";Integrated Security=True;Connect Timeout=30";

        public Form7()
        {
            InitializeComponent();
        }

       

        private void Form7_Load(object sender, EventArgs e)
        {
            LoadData();

        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM menu", con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل البيانات: " + ex.Message);
            }
        }


        // ✅ تحديث البيانات عند النقر على صف داخل DataGridView
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // التأكد من أن المستخدم لم ينقر على العناوين
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtMenuID.Text = row.Cells["menu_id"].Value?.ToString();
                txtMenuName.Text = row.Cells["menu_name"].Value?.ToString();
                txtMenuCatagory.Text = row.Cells["menu_catagories"].Value?.ToString();
                txtMenuPrice.Text = row.Cells["menu_price"].Value?.ToString();
                txtMenuDetail.Text = row.Cells["menu_detail"].Value?.ToString();
                txtMenuStatus.Text = row.Cells["menu_status"].Value?.ToString();
                txtStaID.Text = row.Cells["sta_id"].Value?.ToString();
                txtInvID.Text = row.Cells["inv_id"].Value?.ToString();
            }
        }

        private void txtMenuID_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtMenuName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMenuCatagory_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMenuPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMenuStatus_TextChanged(object sender, EventArgs e)
        {

        }

        

        private void txtStaID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtInvID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMenuDetail_TextChanged(object sender, EventArgs e)
        {

        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE menu SET menu_name = @name, menu_catagories = @category, menu_price = @price, menu_detail = @detail, " +
                                   "menu_status = @status, sta_id = @sta, inv_id = @inv WHERE menu_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", txtMenuID.Text);
                        cmd.Parameters.AddWithValue("@name", txtMenuName.Text);
                        cmd.Parameters.AddWithValue("@category", txtMenuCatagory.Text);
                        cmd.Parameters.AddWithValue("@price", txtMenuPrice.Text);
                        cmd.Parameters.AddWithValue("@detail", txtMenuDetail.Text);
                        cmd.Parameters.AddWithValue("@status", txtMenuStatus.Text);
                        cmd.Parameters.AddWithValue("@sta", txtStaID.Text);
                        cmd.Parameters.AddWithValue("@inv", txtInvID.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("تم التعديل بنجاح!");
                    }
                }
                LoadData(); // تحديث البيانات في DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء التعديل: " + ex.Message);
            }
        }


        private void deletebtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("هل أنت متأكد من حذف هذا العنصر؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM menu WHERE menu_id = @id";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", txtMenuID.Text);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("تم الحذف بنجاح!");
                        }
                    }
                    LoadData(); // تحديث البيانات في DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحذف: " + ex.Message);
            }
        }


        private void addbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMenuName.Text) ||
                   string.IsNullOrWhiteSpace(txtMenuPrice.Text) ||
                   !decimal.TryParse(txtMenuPrice.Text, out decimal price))
                {
                    MessageBox.Show("يرجى إدخال بيانات صحيحة!");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "INSERT INTO menu (menu_name, menu_catagories, menu_price, menu_detail, menu_status, sta_id, inv_id) " +
                                   "VALUES (@name, @category, @price, @detail, @status, @sta, @inv)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtMenuName.Text);
                        cmd.Parameters.AddWithValue("@category", txtMenuCatagory.Text);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@detail", txtMenuDetail.Text);
                        cmd.Parameters.AddWithValue("@status", txtMenuStatus.Text);
                        cmd.Parameters.AddWithValue("@sta", int.Parse(txtStaID.Text));
                        cmd.Parameters.AddWithValue("@inv", int.Parse(txtInvID.Text));

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("تمت الإضافة بنجاح!");
                    }
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الإضافة: " + ex.Message);
            }
        }


    }
}
