using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";


        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SignIn form2 = new SignIn();
            form2.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string phoneNumber = textBox3.Text;
            string role = comboBox1.Text;
            string password;
            if (textBox2.Text == textBox4.Text)
            {
                if (textBox2.TextLength >= 5)
                {
                    password = textBox2.Text;
                }
                else {
                    MessageBox.Show("Password can not be less then 5 character.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phoneNumber) ||
                string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("All fields must be filled out.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(phoneNumber, out int parsedphoneNumber))
            {
                MessageBox.Show("Phone Number must be a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = "INSERT INTO [User] (Name, Password, PhoneNo, Role) OUTPUT INSERTED.UserID VALUES (@Name, @Password, @PhoneNo, @Role)";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@PhoneNo", phoneNumber);
                    command.Parameters.AddWithValue("@Role", role);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null)

                    {
                        int newUserId = Convert.ToInt32(result);
                        MessageBox.Show($"Sign Up successfully! Your User ID: {newUserId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();// need form for garage/car/pump registration for their profile
                        if (role == "Garage Owner")
                        {
                            GarageRegistration garageForm = new GarageRegistration(newUserId);
                            garageForm.Show();
                        }
                        if(role== "Vehicle Owner")
                            {
                            VehicleRegistration vehicleForm = new VehicleRegistration(newUserId);
                            vehicleForm.Show();
                        }
                        if (role== "Pump Owner")
                        {
                            PumpRegistration pumpForm = new PumpRegistration(newUserId);
                            pumpForm.Show();
                        }
                        if (role == "Admin")
                        {
                            SignIn form2 = new SignIn();
                            form2.Show();
                        }


                        }
                    else
                    {
                        MessageBox.Show("Failed to create the profile. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void SignUp_Load(object sender, EventArgs e)
        {

        }
    }
}