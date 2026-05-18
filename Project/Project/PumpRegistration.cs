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
    public partial class PumpRegistration : Form
    {
        int userId;
        string pumpName;
        string pumpLocation;
        double octaneCapacity;
        double dieselCapacity;
        double petrolCapacity;
        double octanePrice;
        double dieselPrice;
        double petrolPrice;
        double octaneAvaiable;
        double dieselAvaiable;
        double petrolAvaiable;

        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        bool loggedIn = false;



        public PumpRegistration(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }
        public PumpRegistration(int userId,bool loggedIn)
        {
            InitializeComponent();
            this.userId = userId;
            this.loggedIn = loggedIn;
        }
        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void PumpRegistration_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) || string.IsNullOrWhiteSpace(textBox6.Text) ||
                string.IsNullOrWhiteSpace(textBox7.Text) || string.IsNullOrWhiteSpace(textBox8.Text) ||
                string.IsNullOrWhiteSpace(textBox9.Text))
            {
                MessageBox.Show("All fields must be filled out.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
             pumpName = textBox1.Text.Trim();
             pumpLocation = textBox2.Text.Trim();
             if (!double.TryParse(textBox3.Text, out octaneCapacity) ||
                 !double.TryParse(textBox9.Text, out dieselCapacity) ||
                 !double.TryParse(textBox6.Text, out petrolCapacity) ||
                 !double.TryParse(textBox5.Text, out octanePrice) ||
                 !double.TryParse(textBox11.Text, out dieselPrice) ||
                 !double.TryParse(textBox8.Text, out petrolPrice) ||
                 !double.TryParse(textBox4.Text, out octaneAvaiable) ||
                 !double.TryParse(textBox10.Text, out dieselAvaiable) ||
                 !double.TryParse(textBox7.Text, out petrolAvaiable))
            {
                MessageBox.Show("Please enter valid numeric values for capacities and prices.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (octaneAvaiable > octaneCapacity || dieselAvaiable > dieselCapacity || petrolAvaiable > petrolCapacity)
            {
                MessageBox.Show("Available fuel cannot exceed total capacity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (octanePrice < 0 || dieselPrice < 0 || petrolPrice < 0)
            {
                MessageBox.Show("Prices cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (octaneAvaiable < 0 || dieselAvaiable < 0 || petrolAvaiable < 0 || octaneCapacity < 0 || dieselCapacity < 0 || petrolCapacity < 0)
            {
                MessageBox.Show("Capacities and available fuel cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
             octaneCapacity=double.Parse(textBox3.Text.Trim());
             dieselCapacity = double.Parse(textBox9.Text.Trim());
             petrolCapacity = double.Parse(textBox6.Text.Trim());
             octanePrice = double.Parse(textBox5.Text.Trim());
             dieselPrice = double.Parse(textBox11.Text.Trim());
             petrolPrice = double.Parse(textBox8.Text.Trim());
             octaneAvaiable= double.Parse(textBox4.Text.Trim());
             dieselAvaiable = double.Parse(textBox10.Text.Trim());
             petrolAvaiable = double.Parse(textBox7.Text.Trim());



            using (SqlConnection connection = new SqlConnection(connectionString))
            { 
                connection.Open();
                string query = "INSERT INTO Pump (UserId, PumpName, Location, TotalOctaneCapacity, TotalDieselCapacity, TotalPetrolCapacity, OctanePrice, DieselPrice, PetrolPrice, OctaneAvailable, DieselAvailable, PetrolAvailable,isOpen) " +
                               "VALUES (@UserId, @PumpName, @Location, @TotalOctaneCapacity, @TotalDieselCapacity, @TotalPetrolCapacity, @OctanePrice, @DieselPrice, @PetrolPrice, @OctaneAvailable, @DieselAvailable, @PetrolAvailable, @isOpen )";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@PumpName", pumpName);
                    command.Parameters.AddWithValue("@Location", pumpLocation);
                    command.Parameters.AddWithValue("@TotalOctaneCapacity", octaneCapacity);
                    command.Parameters.AddWithValue("@TotalDieselCapacity", dieselCapacity);
                    command.Parameters.AddWithValue("@TotalPetrolCapacity", petrolCapacity);
                    command.Parameters.AddWithValue("@OctanePrice", octanePrice);
                    command.Parameters.AddWithValue("@DieselPrice", dieselPrice);
                    command.Parameters.AddWithValue("@PetrolPrice", petrolPrice);
                    command.Parameters.AddWithValue("@OctaneAvailable", octaneAvaiable);
                    command.Parameters.AddWithValue("@DieselAvailable", dieselAvaiable);
                    command.Parameters.AddWithValue("@PetrolAvailable", petrolAvaiable);
                    command.Parameters.AddWithValue("@isOpen", true);
                    try
                    {
                        command.ExecuteNonQuery();
                        MessageBox.Show("Pump registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                        if (loggedIn== false)
                        {
                            SignIn form2 = new SignIn();
                            form2.Show();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while registering the pump: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }





                }

            }







        }
    }
}
