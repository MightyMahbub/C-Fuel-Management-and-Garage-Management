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
   

    public partial class VehicleRegistration : Form
    {
        int userId;
        string registrationNumber;
        string model;
        int productionYear;
        string fuelType;
        int mileage;
        int fuelTankCapacity;
        int odometerReading;
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        bool loggedIn = false;

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public VehicleRegistration(int userId)
        {
            this.userId = userId;
            InitializeComponent();
        }

        public VehicleRegistration(int userId,bool loggedIn)
        {
            this.userId = userId;
            InitializeComponent();
            this.loggedIn = loggedIn;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void VehicleRegistration_Load(object sender, EventArgs e)
        {
            for (int year = DateTime.Now.Year; year >= 1900; year--)
            {
                comboBox2.Items.Add(year);
            }
        }

        private void button1_Click(object sender, EventArgs e)

        {
            
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                comboBox1.SelectedItem == null ||
                comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all required fields.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

           
            if (!int.TryParse(textBox4.Text, out mileage) ||
                !int.TryParse(textBox5.Text, out fuelTankCapacity) ||
                !int.TryParse(textBox3.Text, out odometerReading))
            {
                MessageBox.Show("Mileage, Fuel Tank Capacity, and Odometer Reading must be valid integers.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (mileage < 0 || fuelTankCapacity <= 0 || odometerReading < 0)
            {
                MessageBox.Show("Mileage, Fuel Tank Capacity, and Odometer Reading must be positive numbers.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }



            registrationNumber = textBox1.Text.Trim();
            model = textBox2.Text.Trim();

            fuelType = comboBox1.Text;
            productionYear = Convert.ToInt32(comboBox2.SelectedItem);

            mileage = Convert.ToInt32(textBox4.Text);
            fuelTankCapacity = Convert.ToInt32(textBox5.Text);
            odometerReading = Convert.ToInt32(textBox3.Text);






            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Vehicle (UserId, RegistrationNumber, Model, ProductionYear, FuelType, Mileage, FuelTankCapacity, PreviousOdometer, CurrentOdometer, isActive) " +
                               "VALUES (@UserId, @RegistrationNumber, @Model, @ProductionYear, @FuelType, @Mileage, @FuelTankCapacity, @PreviousOdometer, @CurrentOdometer, @isActive)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@RegistrationNumber", registrationNumber);
                    command.Parameters.AddWithValue("@Model", model);
                    command.Parameters.AddWithValue("@ProductionYear", productionYear);
                    command.Parameters.AddWithValue("@FuelType", fuelType);
                    command.Parameters.AddWithValue("@Mileage", mileage);
                    command.Parameters.AddWithValue("@FuelTankCapacity", fuelTankCapacity);
                    command.Parameters.AddWithValue("@PreviousOdometer", odometerReading);
                    command.Parameters.AddWithValue("@CurrentOdometer", odometerReading);
                    command.Parameters.AddWithValue("@isActive", true);

                    try
                    {
                        command.ExecuteNonQuery();
                        MessageBox.Show("Vehicle registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                        if (loggedIn == false)
                        {
                            SignIn signIn = new SignIn();
                            signIn.Show();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while registering the vehicle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }






        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
