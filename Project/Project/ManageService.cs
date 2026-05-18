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
    public partial class ManageService : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        int userId;
        int garageId;
        public ManageService(int userId)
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
                        object result = command.ExecuteScalar();
                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("Garage not found for this user.");
                            return;
                        }
                        garageId = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void ManageService_Load(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT b.BookingID, b.ServiceID, b.VehicleID, s.ServiceName, b.Price, b.Status, b.IsDone FROM Booking b INNER JOIN Service s ON b.ServiceID = s.ServiceID WHERE s.GarageID = @GarageID AND b.Status != 'Cancelled' AND b.IsDone = 0"; 
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GarageID", garageId);
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);

            }
            }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to mark as Confirmed.");
                return;
            }
                
            int bookingId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["BookingID"].Value);
            try 
            {
                string query = "UPDATE Booking SET Status = 'Confirmed' WHERE BookingID = @BookingID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookingID", bookingId);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Booking marked as Confirmed.");
                            ManageService_Load(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Failed to update booking status.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to mark as Cancelled.");
                return;
            }

            int bookingId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["BookingID"].Value);
            try
            {
                string query = "UPDATE Booking SET Status = 'Cancelled' WHERE BookingID = @BookingID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookingID", bookingId);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Booking marked as Cancelled.");
                            ManageService_Load(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Failed to update booking status.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to mark as Completed.");
                return;
            }

            int bookingId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["BookingID"].Value);
            try
            {
                string query = "UPDATE Booking SET IsDone = 1, Status = 'Completed' WHERE BookingID = @BookingID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookingID", bookingId);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Booking marked as Completed.");
                            ManageService_Load(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Failed to update booking status.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
    }
}
