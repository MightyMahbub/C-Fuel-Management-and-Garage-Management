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
using System.Data.SqlClient;


namespace Project
{
    public partial class VehicleUserUpdate : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        int userId;

        public VehicleUserUpdate(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            try
            {

                string query = "SELECT b.BookingID, s.ServiceName, v.Model, g.GarageName, b.Price, b.Status, b.IsDone FROM Booking b INNER JOIN Service s ON b.ServiceID = s.ServiceID INNER JOIN Vehicle v ON b.VehicleID = v.VehicleID INNER JOIN Garage g ON s.GarageID = g.GarageID INNER JOIN [User] u ON b.UserID = u.UserID WHERE b.UserID = @UserID ";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
                
                string query2 = "SELECT fr.RequestID, v.Model, p.PumpName, fr.RequestQuantity, fr.TotalPrice, fr.RequestStatus, fr.QueuePosition FROM FuelRequest fr INNER JOIN Vehicle v ON fr.VehicleID = v.VehicleID INNER JOIN Pump p ON fr.PumpID = p.PumpID WHERE v.UserID = @UserID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query2, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView2.DataSource = dataTable;
                    }
                }
                string comboQuery = @"SELECT DISTINCT p.PumpID, p.PumpName FROM FuelRequest fr INNER JOIN Vehicle v ON fr.VehicleID = v.VehicleID INNER JOIN Pump p ON fr.PumpID = p.PumpID WHERE v.UserID = @UserID";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(comboQuery, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);

                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(reader);     
                        comboBox1.DataSource = dt; 
                        comboBox1.DisplayMember = "PumpName";                        
                        comboBox1.ValueMember = "PumpID";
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
            int pumpId = Convert.ToInt32(comboBox1.SelectedValue);

            try
            {
                string query = @"SELECT ISNULL(MAX(QueuePosition), 0) FROM FuelRequest WHERE PumpID = @PumpID AND RequestStatus = 'Completed'";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PumpID", pumpId);
                        connection.Open();
                        object result = command.ExecuteScalar();
                        int queuePosition = Convert.ToInt32(result);
                        textBox1.Text = (queuePosition + 1).ToString();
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
