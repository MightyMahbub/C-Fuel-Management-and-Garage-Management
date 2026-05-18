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
    public partial class GarageTotalSales : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        int userId;
        int garageId;
        double totalSales;
        public GarageTotalSales(int userId)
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
                MessageBox.Show("Error: " + ex.Message);
            }
            
            
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT b.BookingID, s.ServiceName, v.Model, u.Name, b.Price FROM Booking b INNER JOIN Service s ON b.ServiceID = s.ServiceID INNER JOIN Vehicle v ON b.VehicleID = v.VehicleID INNER JOIN [User] u ON b.UserID = u.UserID WHERE s.GarageID = @GarageID AND b.Status = 'Completed' AND b.IsDone = 1";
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
                string querry2 = "SELECT ISNULL(SUM(b.Price),0) FROM Booking b INNER JOIN Service s ON b.ServiceID = s.ServiceID WHERE s.GarageID = @GarageID AND b.Status = 'Completed' AND b.IsDone = 1";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(querry2, connection))
                    {
                        command.Parameters.AddWithValue("@GarageID", garageId);
                        connection.Open();
                        
                        totalSales = Convert.ToDouble(command.ExecuteScalar());
                       
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            label2.Text = totalSales.ToString();
        }
    }
}
