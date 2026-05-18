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
using static AntdUI.Win32;

namespace Project
{
    public partial class FuelRequest : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        int userId;
        double requestFuelQuantity;
        string requestFuelType;
        double OdometerAtRequest;
        int selectedPumpId;
        int quotaID;

        int Quota = 60;
        double TotalFuelThisMonth;

        int VehicleId;
        string RegistrationNumber;
        int RefuelingCount;
        double Mileage;
        double FuelTankCapacity;
        double PreviousOdometer;
        double CurrentOdometer;
        bool isActive;
        double previousRefuelQuantity;

        public FuelRequest(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        public void VehicleData(int VehicleId)
        {
            try
            {
                string query = "SELECT *, ISNULL(RefuelingCount,0) AS RefuelingCount FROM Vehicle WHERE VehicleID = @VehicleId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VehicleId", VehicleId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                if (reader["RegistrationNumber"] != DBNull.Value)
                                {
                                    RegistrationNumber = reader["RegistrationNumber"].ToString();
                                }

                                if (reader["RefuelingCount"] != DBNull.Value)
                                {
                                    RefuelingCount = Convert.ToInt32(reader["RefuelingCount"]);
                                }
                                else
                                {
                                    RefuelingCount = 0;
                                }

                                if (reader["Mileage"] != DBNull.Value)
                                {
                                    Mileage = Convert.ToDouble(reader["Mileage"]);
                                }
                                else
                                {
                                    Mileage = 0;
                                }

                                if (reader["FuelTankCapacity"] != DBNull.Value)
                                {
                                    FuelTankCapacity = Convert.ToDouble(reader["FuelTankCapacity"]);
                                }
                                else
                                {
                                    FuelTankCapacity = 0;
                                }

                                if (reader["PreviousOdometer"] != DBNull.Value)
                                {
                                    PreviousOdometer = Convert.ToDouble(reader["PreviousOdometer"]);
                                }
                                else
                                {
                                    PreviousOdometer = 0;
                                }

                                if (reader["CurrentOdometer"] != DBNull.Value)
                                {
                                    CurrentOdometer = Convert.ToDouble(reader["CurrentOdometer"]);
                                }
                                else
                                {
                                    CurrentOdometer = 0;
                                }

                                if (reader["isActive"] != DBNull.Value)
                                {
                                    isActive = Convert.ToBoolean(reader["isActive"]);
                                }
                                else
                                {
                                    isActive = false;
                                }
                            }
                        }
                    }
                }

                string query2 = "SELECT TOP 1 * FROM FuelRequest WHERE VehicleID = @VehicleId ORDER BY RequestDate DESC";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query2, connection))
                    {
                        command.Parameters.AddWithValue("@VehicleId", VehicleId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                previousRefuelQuantity = Convert.ToDouble(reader["RequestQuantity"]);
                            }
                            else
                            {
                                previousRefuelQuantity = 0;
                            }
                        }
                    }
                }

                string query3 = "SELECT ISNULL(SUM(RequestQuantity),0) FROM FuelRequest WHERE VehicleID = @VehicleId AND MONTH(RequestDate)=MONTH(GETDATE()) AND YEAR(RequestDate)=YEAR(GETDATE())";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query3, connection))
                    {
                        command.Parameters.AddWithValue("@VehicleId", VehicleId);

                        connection.Open();

                        TotalFuelThisMonth = Convert.ToDouble(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading data: " + ex.Message);
            }
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT VehicleID, RegistrationNumber, Model, ProductionYear, FuelType, Mileage, FuelTankCapacity, isActive FROM Vehicle WHERE UserID = @UserId AND IsActive = 1";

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
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading data: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter fuel quantity.");
                return;
            }

            if (!double.TryParse(textBox1.Text, out requestFuelQuantity))
            {
                MessageBox.Show("Please enter valid fuel quantity.");
                return;
            }

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a vehicle.");
                return;
            }

            requestFuelType = dataGridView1.CurrentRow.Cells["FuelType"].Value.ToString();

            VehicleId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["VehicleID"].Value);

            VehicleData(VehicleId);

            

            if (requestFuelQuantity > FuelTankCapacity)
            {
                MessageBox.Show("Requested fuel exceeds vehicle fuel tank capacity.");
                return;
            }

            try
            {
                string query = $"SELECT PumpName, PumpID, {requestFuelType}Price, Location, isOpen, CAST({requestFuelType}Price * @ReqFuelQuantity AS DECIMAL(18,2)) AS [Total price] FROM Pump WHERE ({requestFuelType}Available - ISNULL(Total{requestFuelType}Request,0)) >= @ReqFuelQuantity AND IsOpen = 1";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReqFuelQuantity", requestFuelQuantity);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);
                            dataGridView2.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading pumps: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter odometer.");
                return;
            }

            double odometer;

            if (!double.TryParse(textBox2.Text, out odometer))
            {
                MessageBox.Show("Please enter valid odometer.");
                return;
            }

            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Please select a pump.");
                return;
            }

            VehicleData(VehicleId);

            

            selectedPumpId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["PumpID"].Value);

            

            double distanceTravelled = odometer - PreviousOdometer;

            double requiredDistance = (Mileage - 3) * previousRefuelQuantity;

            double remainingQuota = Quota - TotalFuelThisMonth;

            

           /* MessageBox.Show(
                "Previous Odometer: " + PreviousOdometer +
                "\nEntered Odometer: " + odometer +
                "\nDistance Travelled: " + distanceTravelled +
                "\nRequired Distance: " + requiredDistance +
                "\nRemaining Quota: " + remainingQuota
            );*/

            bool eligible = false;

            
            if (RefuelingCount == 0 && odometer >= PreviousOdometer)
            {
                eligible = true;
            }

            
            else if (odometer > PreviousOdometer && distanceTravelled >= requiredDistance)
            {
                eligible = true;
            }

            if (!eligible)
            {
                MessageBox.Show("Not eligible for fuel request. Please check your odometer reading and refueling history.");
                return;
            }

            

            if (remainingQuota < requestFuelQuantity)
            {
                MessageBox.Show("Quota exceeded.");
                return;
            }

            OdometerAtRequest = odometer;

            try
            {
                

                string query = @"INSERT INTO FuelQuota 
                                (VehicleID, Eligible, [Fuel taken]) 
                                OUTPUT INSERTED.QuotaID
                                VALUES 
                                (@VehicleID, @Eligible, @FuelTaken)";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VehicleID", VehicleId);
                        command.Parameters.AddWithValue("@Eligible", true);
                        command.Parameters.AddWithValue("@FuelTaken", requestFuelQuantity);

                        connection.Open();

                        object result = command.ExecuteScalar();

                        quotaID = Convert.ToInt32(result);
                    }
                }

                string query2 = @"INSERT INTO FuelRequest 
                                (VehicleID, PumpID, QuotaID, RequestQuantity, TotalPrice, RequestDate, OdometerAtRequest, RequestStatus, QueuePosition)
                                VALUES
                                (@VehicleID, @PumpID, @QuotaID, @RequestQuantity, @TotalPrice, GETDATE(), @OdometerAtRequest, @RequestStatus,
                                (SELECT ISNULL(MAX(QueuePosition),0)+1 FROM FuelRequest WHERE PumpID=@PumpID))";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query2, connection))
                    {
                        command.Parameters.AddWithValue("@VehicleID", VehicleId);
                        command.Parameters.AddWithValue("@PumpID", selectedPumpId);
                        command.Parameters.AddWithValue("@QuotaID", quotaID);
                        command.Parameters.AddWithValue("@RequestQuantity", requestFuelQuantity);
                        command.Parameters.AddWithValue("@TotalPrice", Convert.ToDouble(dataGridView2.CurrentRow.Cells["Total price"].Value));
                        command.Parameters.AddWithValue("@OdometerAtRequest", OdometerAtRequest);
                        command.Parameters.AddWithValue("@RequestStatus", "Pending");

                        connection.Open();

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Fuel request submitted successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to submit request.");
                            return;
                        }
                    }
                }
                

                string fuelColumn = "Total" + requestFuelType.Trim() + "Request";

                string query4 = $@"UPDATE Pump SET {fuelColumn} = ISNULL({fuelColumn},0) + @RequestQuantity
                                WHERE PumpID = @PumpID";

                using (SqlConnection connection4 = new SqlConnection(connectionString))
                {
                    using (SqlCommand command4 = new SqlCommand(query4, connection4))
                    {
                        command4.Parameters.AddWithValue("@RequestQuantity", requestFuelQuantity);
                        command4.Parameters.AddWithValue("@PumpID", selectedPumpId);

                        connection4.Open();

                        command4.ExecuteNonQuery();
                    }
                }

                

                string query3 = @"UPDATE Vehicle
                                  SET PreviousOdometer = CurrentOdometer,
                                      CurrentOdometer = @CurrentOdometer,
                                      RefuelingCount = ISNULL(RefuelingCount,0) + 1
                                  WHERE VehicleID = @VehicleId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query3, connection))
                    {
                        command.Parameters.AddWithValue("@CurrentOdometer", OdometerAtRequest);
                        command.Parameters.AddWithValue("@VehicleId", VehicleId);

                        connection.Open();

                        command.ExecuteNonQuery();
                    }
                }

                UserControl1_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while processing your request: " + ex.Message);
            }
        }
    }
}