using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Project
{
    public partial class MyVehicleView : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        int userId;
        string key;
        public MyVehicleView(int userId)
        {
            InitializeComponent();
            this.userId = userId;

        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            string query = "SELECT VehicleID,UserID, RegistrationNumber, Model, ProductionYear, FuelType, Mileage, FuelTankCapacity,PreviousOdometer,CurrentOdometer, isActive FROM Vehicle WHERE UserID = @UserId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataGridView1.DataSource = dataTable;
                    }
                }


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            key = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT VehicleID,UserID, RegistrationNumber, Model, ProductionYear, FuelType, Mileage, FuelTankCapacity,PreviousOdometer,CurrentOdometer, isActive FROM Vehicle WHERE UserID = @UserId AND (RegistrationNumber LIKE @Key OR Model LIKE @Key)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Key", "%" + key + "%");
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataGridView1.DataSource = dataTable;
                    }
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int vehicleId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["VehicleID"].Value);
            string query = "UPDATE Vehicle SET isActive = 0 WHERE UserID = @UserId AND VehicleId = @VehicleId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@VehicleId", vehicleId);
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Vehicle deactivated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UserControl1_Load(sender, e); // Refresh the data grid view
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the vehicle. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int vehicleId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["VehicleID"].Value);
            string query = "UPDATE Vehicle SET isActive = 1 WHERE UserID = @UserId AND VehicleId = @VehicleId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@VehicleId", vehicleId);
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Vehicle Activated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UserControl1_Load(sender, e); // Refresh the data grid view
                    }
                    else
                    {
                        MessageBox.Show("Failed to restore the vehicle. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            VehicleRegistration form = new VehicleRegistration(userId,true);
            form.Show();
           
           




        }

        private void button2_Click(object sender, EventArgs e)
        {
            int vehicleId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["VehicleID"].Value);
            string query = "delete from Vehicle where UserID = @UserId and VehicleId = @VehicleId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@VehicleId", vehicleId);
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Vehicle deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UserControl1_Load(sender, e); // Refresh the data grid view
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the vehicle. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            UserControl1_Load(sender, e);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
