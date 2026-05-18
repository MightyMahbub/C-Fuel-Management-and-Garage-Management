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
   

    public partial class EditService : UserControl
    {
        int userId;
        int garageId;
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        public EditService(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            try 
            {
                string query = "SELECT GarageID FROM Garage WHERE UserID = @UserID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            garageId = reader.GetInt32(0);
                            
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void EditService_Load(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT * FROM Service WHERE GarageID = @GarageID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GarageID", garageId);
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string serviceName;
            double servicePrice;
            int serviceCapacity;
            int serviceDuration;

            
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a service name.");
                return;
            }

            serviceName = textBox1.Text.Trim();

            if (!double.TryParse(textBox2.Text.Trim(), out servicePrice))
            {
                MessageBox.Show("Please enter a valid service price.");
                return;
            }

            if (servicePrice < 0)
            {
                MessageBox.Show("Service price cannot be negative.");
                return;
            }

            
            if (!int.TryParse(textBox3.Text.Trim(), out serviceCapacity))
            {
                MessageBox.Show("Please enter a valid service capacity.");
                return;
            }

            if (serviceCapacity <= 0)
            {
                MessageBox.Show("Service capacity must be greater than 0.");
                return;
            }

            if (!int.TryParse(textBox4.Text.Trim(), out serviceDuration))
            {
                MessageBox.Show("Please enter a valid service duration.");
                return;
            }

            if (serviceDuration <= 0)
            {
                MessageBox.Show("Service duration must be greater than 0.");
                return;
            }
            try
            {
                string query = "INSERT INTO Service (GarageID, ServiceName, Price, Capacity, Duration, isAvailable) VALUES (@GarageID, @ServiceName, @Price, @Capacity, @Duration, 1)";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GarageID", garageId);
                        command.Parameters.AddWithValue("@ServiceName", serviceName);
                        command.Parameters.AddWithValue("@Price", servicePrice);
                        command.Parameters.AddWithValue("@Capacity", serviceCapacity);
                        command.Parameters.AddWithValue("@Duration", serviceDuration);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Service added successfully.");
                            EditService_Load(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Failed to add service. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }



        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int serviceId = (int)dataGridView1.SelectedRows[0].Cells["ServiceID"].Value;
                try
                {
                    string query = "UPDATE Service SET isAvailable = CASE WHEN isAvailable = 1 THEN 0 ELSE 1 END WHERE ServiceID = @ServiceID";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@ServiceID", serviceId);
                            connection.Open();
                            int rowsAffected = command.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Service availability toggled successfully.");
                                EditService_Load(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Failed to toggle service availability. Please try again.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a service to toggle availability.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int serviceId = (int)dataGridView1.SelectedRows[0].Cells["ServiceID"].Value;
                try
                {
                    string query = "DELETE FROM Service WHERE ServiceID = @ServiceID";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@ServiceID", serviceId);
                            connection.Open();
                            int rowsAffected = command.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Service deleted successfully.");
                                EditService_Load(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("Failed to delete service. Please try again.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a service to delete.");
            }
        }
    }
}
