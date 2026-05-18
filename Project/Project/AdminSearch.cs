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
    public partial class AdminSearch : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        string keyword;
        public AdminSearch()
        {
            InitializeComponent();
        }

        private void adminSearch_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            keyword = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter a search keyword.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // search for everything in the database by joimimg

            string query = "SELECT U.UserID AS U_UserID, U.Name AS U_Name, U.PhoneNo AS U_PhoneNo, U.Role AS U_Role, U.IsActive AS U_IsActive, P.PumpID AS P_PumpID, P.UserID AS P_UserID, P.PumpName AS P_PumpName, P.Location AS P_Location, P.IsOpen AS P_IsOpen, P.TotalOctaneCapacity AS P_TotalOctaneCapacity, P.TotalDieselCapacity AS P_TotalDieselCapacity, P.TotalPetrolCapacity AS P_TotalPetrolCapacity, P.OctaneAvailable AS P_OctaneAvailable, P.DieselAvailable AS P_DieselAvailable, P.PetrolAvailable AS P_PetrolAvailable, P.OctanePrice AS P_OctanePrice, P.DieselPrice AS P_DieselPrice, P.PetrolPrice AS P_PetrolPrice, G.GarageID AS G_GarageID, G.UserID AS G_UserID, G.GarageName AS G_GarageName, G.Location AS G_Location, G.IsOpen AS G_IsOpen, V.VehicleID AS V_VehicleID, V.UserID AS V_UserID, V.RegistrationNumber AS V_RegistrationNumber, V.Model AS V_Model, V.ProductionYear AS V_ProductionYear, V.FuelType AS V_FuelType, V.Mileage AS V_Mileage, V.FuelTankCapacity AS V_FuelTankCapacity, V.PreviousOdometer AS V_PreviousOdometer, V.CurrentOdometer AS V_CurrentOdometer, V.IsActive AS V_IsActive FROM [User] U LEFT JOIN [Pump] P ON P.UserID = U.UserID LEFT JOIN [Garage] G ON G.UserID = U.UserID LEFT JOIN [Vehicle] V ON V.UserID = U.UserID WHERE CAST(U.UserID AS NVARCHAR(50)) LIKE @term OR U.Name LIKE @term OR U.Role LIKE @term OR CAST(P.PumpID AS NVARCHAR(50)) LIKE @term OR P.PumpName LIKE @term OR CAST(G.GarageID AS NVARCHAR(50)) LIKE @term OR G.GarageName LIKE @term OR V.RegistrationNumber LIKE @term OR V.Model LIKE @term OR CAST(V.ProductionYear AS NVARCHAR(10)) LIKE @term ORDER BY U.UserID, P.PumpID, G.GarageID, V.VehicleID";


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@term", "%" + keyword + "%");
                    try
                    {
                        connection.Open();
                        DataTable dataTable = new DataTable();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                        dataGridView1.DataSource = dataTable;
                        foreach (DataGridViewColumn column in dataGridView1.Columns)
                        {
                            bool allEmpty = true;

                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (row.Cells[column.Index].Value != DBNull.Value &&
                                    row.Cells[column.Index].Value != null &&
                                    row.Cells[column.Index].Value.ToString() != "")
                                {
                                    allEmpty = false;
                                    break;
                                }
                            }

                            column.Visible = !allEmpty;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while searching: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }








            }
    }
}
