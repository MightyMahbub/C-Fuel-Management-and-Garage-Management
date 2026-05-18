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
    public partial class ManageRequest : UserControl
    {
        int userId;
        int pumpId;
        
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        public ManageRequest(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            try {
                string query = "SELECT PumpID FROM Pump WHERE UserID = @UserID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            pumpId = reader.GetInt32(0);
                            
                        }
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
                string query = "SELECT TOP 1 fr.RequestID, fr.VehicleID, fr.QuotaID, fr.RequestStatus, fr.RequestQuantity, fr.TotalPrice, fr.QueuePosition, v.FuelType FROM FuelRequest fr JOIN Vehicle v ON fr.VehicleID = v.VehicleID WHERE fr.PumpID = @PumpID AND fr.RequestStatus = 'Pending' ORDER BY fr.QueuePosition ASC ";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PumpID", pumpId);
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
            int requestId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["RequestID"].Value);
            string fuelType = dataGridView1.CurrentRow.Cells["FuelType"].Value.ToString();
            double quantity = Convert.ToDouble(dataGridView1.CurrentRow.Cells["RequestQuantity"].Value);


            try
            {
                string query = "UPDATE FuelRequest SET RequestStatus = 'Completed' WHERE RequestID = @RequestID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@RequestID", requestId);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected== 0)
                        {
                            MessageBox.Show("No request found with the specified ID.");
                            return;
                        }
                    }
                }
                string fuelColumn = "Total" + fuelType.Trim() + "Request";
                string fuelAvailableColumn = fuelType.Trim() + "Available";
                string query2 = $"UPDATE Pump SET {fuelAvailableColumn} = {fuelAvailableColumn} - @quantity, {fuelColumn} = {fuelColumn} - @quantity WHERE PumpID = @PumpID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query2, connection))
                    {
                        command.Parameters.AddWithValue("@quantity", quantity);
                        command.Parameters.AddWithValue("@PumpID", pumpId);
                        connection.Open();
                        int rowsAffected2 = command.ExecuteNonQuery();
                        if (rowsAffected2 == 0)
                        {
                            MessageBox.Show("No pump found with the specified ID.");
                            return;
                        }
                    }
                }
                UserControl1_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
