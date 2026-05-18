using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Project
{
    public class User
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public int PhoneNo { get; set; }
        public string Role { get; set; }

        public bool isActive { get; set; }

        


        public User(int id)

        { 
            this.UserID = id;
            string query = "SELECT Name, Password, PhoneNo, Role FROM [User] WHERE UserID = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            this.Name = reader["Name"].ToString();
                            this.Password = reader["Password"].ToString();
                            this.PhoneNo = Convert.ToInt32(reader["PhoneNo"]);
                            this.Role = reader["Role"].ToString();
                        }
                    }
                }
            }
        }




    }
}
