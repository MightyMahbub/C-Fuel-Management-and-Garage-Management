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
    public partial class TotalSales : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        int userId;
        int pumpId;
        double totalSales;
        public TotalSales(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            try
            {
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
                string query = "SELECT VehicleID,RequestDate,RequestQuantity,TotalPrice As [Paid Price] FROM FuelRequest WHERE RequestStatus = 'Completed' and PumpID =@PumpID ORDER BY RequestDate DESC";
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
                string query2 = "SELECT ISNULL(SUM(TotalPrice), 0) FROM FuelRequest WHERE RequestStatus = 'Completed' and PumpID = @PumpID";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query2, connection))
                    {
                        command.Parameters.AddWithValue("@PumpID", pumpId);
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

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
