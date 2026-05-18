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
    public partial class AddFuel : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        int userId;
        double addedOctane;
        double addedPetrol;
        double addedDiesel;


        public AddFuel(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter Added Octane quantity.");
                return;
            }

            if (!double.TryParse(textBox1.Text, out addedOctane))
            {
                MessageBox.Show("Please enter valid Octane quantity.");
                return;
            }
            if (addedOctane <= 0)
            {
                MessageBox.Show("Added Octane quantity must be greater than 0.");
                return;
            }
            try 
            {
                string query = "SELECT OctaneAvailable, TotalOctaneCapacity FROM Pump WHERE UserID = @UserId";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                double currentOctane = Convert.ToDouble(reader["OctaneAvailable"]);
                                double totalOctaneCapacity = Convert.ToDouble(reader["TotalOctaneCapacity"]);

                                // ================= CAPACITY CHECK =================

                                if (currentOctane + addedOctane > totalOctaneCapacity)
                                {
                                    MessageBox.Show("Cannot add Octane. Total quantity exceeds maximum capacity.");
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Pump data not found.");
                                return;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while checking Octane quantity: " + ex.Message);
                return;
            }

            try
            {
                string query = "UPDATE Pump SET OctaneAvailable = OctaneAvailable + @AddedOctane WHERE UserID = @UserId";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AddedOctane", addedOctane);
                        command.Parameters.AddWithValue("@UserId", userId);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Octane added successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to add Octane. Please try again.");
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding Octane: " + ex.Message);
            }







        }

        private void AddFuel_Load(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT * FROM Pump WHERE UserID = @UserId";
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
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter Added Petrol quantity.");
                return;
            }
            if (!double.TryParse(textBox2.Text, out addedPetrol))
            {
                MessageBox.Show("Please enter valid Petrol quantity.");
                return;
            }
            if (addedPetrol <= 0)
            {
                MessageBox.Show("Added Petrol quantity must be greater than 0.");
                return;
            }
            // Similar logic for Petrol as Octane
            try
                {
                string query = "SELECT PetrolAvailable, TotalPetrolCapacity FROM Pump WHERE UserID = @UserId";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                double currentPetrol = Convert.ToDouble(reader["PetrolAvailable"]);
                                double totalPetrolCapacity = Convert.ToDouble(reader["TotalPetrolCapacity"]);
                                // ================= CAPACITY CHECK =================
                                if (currentPetrol + addedPetrol > totalPetrolCapacity)
                                {
                                    MessageBox.Show("Cannot add Petrol. Total quantity exceeds maximum capacity.");
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Pump data not found.");
                                return;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while checking Petrol quantity: " + ex.Message);
                return;
            }
            //similar update logic for Petrol as Octane
            try
            {
                string query = "UPDATE Pump SET PetrolAvailable = PetrolAvailable + @AddedPetrol WHERE UserID = @UserId";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AddedPetrol", addedPetrol);
                        command.Parameters.AddWithValue("@UserId", userId);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Petrol added successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to add Petrol. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding Petrol: " + ex.Message);
            }





        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please enter Added Diesel quantity.");
                return;
            }
            if (!double.TryParse(textBox3.Text, out addedDiesel))
            {
                MessageBox.Show("Please enter valid Diesel quantity.");
                return;
            }
            if (addedDiesel <= 0)
            {
                MessageBox.Show("Added Diesel quantity must be greater than 0.");
                return;
            }
            // Similar logic for Diesel as Octane
            try
            {
                string query = "SELECT DieselAvailable, TotalDieselCapacity FROM Pump WHERE UserID = @UserId";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                double currentDiesel = Convert.ToDouble(reader["DieselAvailable"]);
                                double totalDieselCapacity = Convert.ToDouble(reader["TotalDieselCapacity"]);
                                // ================= CAPACITY CHECK =================
                                if (currentDiesel + addedDiesel > totalDieselCapacity)
                                {
                                    MessageBox.Show("Cannot add Diesel. Total quantity exceeds maximum capacity.");
                                    return;
                                }
                            }
                            else
                            {
                                MessageBox.Show("Pump data not found.");
                                return;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while checking Diesel quantity: " + ex.Message);
                return;

            }
            //similar update logic for Diesel as Octane
            try
            {
                string query = "UPDATE Pump SET DieselAvailable = DieselAvailable + @AddedDiesel WHERE UserID = @UserId";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AddedDiesel", addedDiesel);
                        command.Parameters.AddWithValue("@UserId", userId);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Diesel added successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to add Diesel. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding Diesel: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddFuel_Load(sender, e);

        }
    }
}
