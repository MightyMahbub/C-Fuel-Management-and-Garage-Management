using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace Project
{
    public class Admin : User

    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        public int totalUser { get; set; }
        public int totalGarage { get; set; }
        public int totalPump { get; set; }
        public Admin(int id) : base(id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Get total users
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM [User]", connection))
                {
                    totalUser = (int)command.ExecuteScalar();
                }

                // Get total garages
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Garage", connection))
                {
                    totalGarage = (int)command.ExecuteScalar();
                }

                // Get total pumps
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM Pump", connection))
                {
                    totalPump = (int)command.ExecuteScalar();
                }

            }
        }
    }
}
