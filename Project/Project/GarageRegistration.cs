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
    public partial class GarageRegistration : Form
    {
        int userId;
        string garageName;
        string locatiion;
        bool loggedIn=false;

        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";

        public GarageRegistration(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }
        public GarageRegistration(int userId,bool loggedIn)
        {
            InitializeComponent();
            this.userId = userId;
            this.loggedIn = loggedIn;
        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void GarageRegistration_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            garageName = textBox1.Text;
            locatiion = textBox3.Text;
            if (string.IsNullOrWhiteSpace(garageName) || string.IsNullOrWhiteSpace(locatiion))
            {
                MessageBox.Show("All fields must be filled out.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Garage (UserId, GarageName, Location,IsOpen) VALUES (@UserId, @GarageName, @Location,@IsOpen)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@GarageName", garageName);
                    command.Parameters.AddWithValue("@Location", locatiion);
                    command.Parameters.AddWithValue("@IsOpen", true); 
                    try
                    {
                        command.ExecuteNonQuery();
                        MessageBox.Show("Garage registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                        if (loggedIn== false)
                        {
                            SignIn form2 = new SignIn();
                            form2.Show();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while registering the garage: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }


            }
        }
    }
}
