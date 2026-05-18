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
    public partial class RequestGarageService : UserControl
    {
        int userId;
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        public RequestGarageService(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            dateTimePicker1.MinDate = DateTime.Today;
            dateTimePicker1.MaxDate = DateTime.Today.AddDays(7);
            try
            {
                string query = "SELECT VehicleID, RegistrationNumber, ProductionYear, Model FROM Vehicle WHERE UserID = @UserId AND IsActive = 1";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            dataGridView1.DataSource = dt;
                        }

                    }
                }
                string query2 = "SELECT s.ServiceID, s.ServiceName,s.Price, s.Duration,s.GarageID, g.GarageName  FROM Service s JOIN Garage g ON s.GarageID = g.GarageID WHERE s.IsAvailable = 1";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query2, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            dataGridView2.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0 || dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a vehicle and a service.");
                return;
            }
            int vehicleId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["VehicleID"].Value);
            int serviceId = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["ServiceID"].Value);
            
            DateTime selectedDate = dateTimePicker1.Value;
            int serviceCapacity;
            double price = Convert.ToDouble(dataGridView2.SelectedRows[0].Cells["Price"].Value);
            try
            {
                string query1 = "SELECT Capacity FROM Service WHERE ServiceID = @ServiceId";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query1, connection))
                    {
                        command.Parameters.AddWithValue("@ServiceId", serviceId);
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("Service not found.");
                            return;
                        }
                        serviceCapacity = (int)command.ExecuteScalar();



                    }
                }
                string duplicateQuery = @"SELECT COUNT(*) FROM Booking WHERE VehicleID = @VehicleId AND ServiceID = @ServiceId AND CAST(ScheduledAt AS DATE) = @ScheduledAt";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(duplicateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@VehicleId", vehicleId);
                        command.Parameters.AddWithValue("@ServiceId", serviceId);
                        command.Parameters.AddWithValue("@ScheduledAt", selectedDate);
                        connection.Open();
                        int duplicateCount = Convert.ToInt32(command.ExecuteScalar());
                        if (duplicateCount > 0)
                        {
                            MessageBox.Show("You already booked this service for this date.");
                            return;
                        }
                    }
                }
                string query2 = "SELECT COUNT(*) FROM Booking WHERE ServiceID = @ServiceId AND ScheduledAt = @ScheduledAt";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query2, connection))
                    {
                        command.Parameters.AddWithValue("@ServiceId", serviceId);
                        command.Parameters.AddWithValue("@ScheduledAt", selectedDate);
                        connection.Open();
                        int count = (int)command.ExecuteScalar();
                        if (count >= serviceCapacity)
                        {
                            MessageBox.Show("Service has reached maximum capacity for the selected date.");
                            return;
                        }
                    }
                }

                string Query3 = "INSERT INTO Booking (UserID, VehicleID, ServiceID, ScheduledAt, Status,IsDone,Price) VALUES (@UserId, @VehicleId, @ServiceId, @ScheduledAt, 'Pending',0,@Price)";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(Query3, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@VehicleId", vehicleId);
                        command.Parameters.AddWithValue("@ServiceId", serviceId);
                        command.Parameters.AddWithValue("@ScheduledAt", selectedDate);
                        command.Parameters.AddWithValue("@Price", price);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Service booking submitted successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to submit booking.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);

            }
        }
    }
}
