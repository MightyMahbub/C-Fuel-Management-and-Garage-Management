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

namespace Project
{
    public partial class SignIn : Form
    {
        public SignIn()
        {
            InitializeComponent();
        }
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        string id;
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SignUp form4 = new SignUp();
            form4.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            id = textBox1.Text;
            string password = textBox2.Text;   
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Please enter both ID and Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(id, out int parsedId))
                {
                    MessageBox.Show("ID must be a valid integer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (password.Length < 5)
                {
                    MessageBox.Show("Password must be at least 5 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            string query = "SELECT Role FROM [User] WHERE UserID = @Id AND Password = @Password AND IsActive = 1";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    
                    command.Parameters.AddWithValue("@Id", parsedId);
                    command.Parameters.AddWithValue("@Password", password);

                    try
                    {
                        connection.Open();

                        object result = command.ExecuteScalar();

                        if (result != null )
                        {
                            string userRole = result.ToString();
                            if (userRole == "Admin")
                            {
                                MessageBox.Show($"Login Successful! Welcome, your role is: {userRole}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide();
                                AdminView form5 = new AdminView(int.Parse(id));
                                form5.Show();

                            }
                            else if (userRole == "Vehicle Owner")
                            {
                                MessageBox.Show($"Login Successful! Welcome, your role is: {userRole}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();
                                VehicleOwnerView form= new VehicleOwnerView(int.Parse(id));
                                form.Show();

                            }
                            else if (userRole == "Garage Owner")
                            {
                                MessageBox.Show($"Login Successful! Welcome, your role is: {userRole}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();
                                GarageOwnerView form = new GarageOwnerView(int.Parse(id));
                                form.Show();
                            }
                            else if (userRole == "Pump Owner")
                            {
                                MessageBox.Show($"Login Successful! Welcome, your role is: {userRole}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();
                                PumpOwnerView form = new PumpOwnerView(int.Parse(id));
                                form.Show();
                            }
                            else {
                                MessageBox.Show("An error occurred: " , " Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                        }
                        else
                        {
                            MessageBox.Show("Invalid ID or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            StartPage form1 = new StartPage();
            form1.Show();
        }
    }
}
