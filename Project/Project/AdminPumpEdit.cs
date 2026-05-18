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
    public partial class AdminPumpEdit : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        string pumpName;
        int pumpID;
        int userID;

        public AdminPumpEdit()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pumpName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(pumpName) || string.IsNullOrEmpty(textBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter all feilds.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox2.Text.Trim(), out pumpID))
            {
                MessageBox.Show("Please enter a valid pump ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT PumpID, UserID, PumpName, Location, IsOpen, TotalOctaneCapacity, TotalDieselCapacity, TotalPetrolCapacity, OctaneAvailable, DieselAvailable, PetrolAvailable, OctanePrice, DieselPrice, PetrolPrice FROM Pump WHERE PumpID = @PumpId AND PumpName = @PumpName";


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PumpId", pumpID);
                    command.Parameters.AddWithValue("@PumpName", pumpName);
                    try
                    {
                        connection.Open();
                        DataTable dataTable = new DataTable();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dataTable.Load(reader);
                        }
                        dataGridView1.DataSource = dataTable;
                        if (dataTable.Rows.Count == 0)
                        {
                            MessageBox.Show("No pump found with the provided ID and name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while fetching pump information: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pumpName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(pumpName) || string.IsNullOrEmpty(textBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter all feilds.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox2.Text.Trim(), out pumpID))
            {
                MessageBox.Show("Please enter a valid pump ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = "Update Pump SET IsOpen = 0 WHERE PumpID = @PumpId AND PumpName = @PumpName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PumpId", pumpID);
                    command.Parameters.AddWithValue("@PumpName", pumpName);
                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Pump closed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No pump found with the provided ID and name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while closing the pump: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            pumpName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(pumpName) || string.IsNullOrEmpty(textBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter all feilds.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox2.Text.Trim(), out pumpID))
            {
                MessageBox.Show("Please enter a valid pump ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = "Update Pump SET IsOpen = 1 WHERE PumpID = @PumpId AND PumpName = @PumpName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PumpId", pumpID);
                    command.Parameters.AddWithValue("@PumpName", pumpName);
                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Pump opened successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No pump found with the provided ID and name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while opening the pump: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }    
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pumpName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(pumpName) || string.IsNullOrEmpty(textBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter all feilds.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox2.Text.Trim(), out pumpID))
            {
                MessageBox.Show("Please enter a valid pump ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this pump? This action cannot be undone.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                return;
            }

            string query = "DELETE FROM Pump WHERE PumpID = @PumpId AND PumpName = @PumpName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PumpId", pumpID);
                    command.Parameters.AddWithValue("@PumpName", pumpName);
                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Pump deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No pump found with the provided ID and name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while deleting the pump: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox3.Text.Trim()))
            {
                MessageBox.Show("Please enter the User ID to register.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox3.Text.Trim(), out userID))
            {
                MessageBox.Show("Please enter a valid user ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PumpRegistration pumpRegistrationForm = new PumpRegistration(userID, true);
            pumpRegistrationForm.Show();

        }
    }
}
