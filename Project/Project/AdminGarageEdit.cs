using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data.SqlClient;

namespace Project
{
    public partial class AdminGarageEdit : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        string garageName;
        int garageID;
        int userID;
        public AdminGarageEdit()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            garageName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(garageName) || string.IsNullOrEmpty(textBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter all feilds.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox2.Text.Trim(), out garageID))
            {
                MessageBox.Show("Please enter a valid garage ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = "SELECT GarageID, UserID, GarageName, Location, isOpen  FROM Garage WHERE GarageID = @GarageID AND GarageName = @GarageName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@GarageID", garageID);
                    command.Parameters.AddWithValue("@GarageName", garageName);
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
                            MessageBox.Show("No garage found with the provided ID and name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while fetching garage information: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }



            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            garageName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(garageName) || string.IsNullOrEmpty(textBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter all feilds.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox2.Text.Trim(), out garageID))
            {
                MessageBox.Show("Please enter a valid garage ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = "UPDATE Garage SET isOpen = 0 WHERE GarageID = @GarageID AND GarageName = @GarageName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@GarageID", garageID);
                    command.Parameters.AddWithValue("@GarageName", garageName);
                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Garage has been closed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No garage found with the provided ID and name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while updating garage status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            garageName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(garageName) || string.IsNullOrEmpty(textBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter all feilds.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox2.Text.Trim(), out garageID))
            {
                MessageBox.Show("Please enter a valid garage ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = "UPDATE Garage SET isOpen = 1 WHERE GarageID = @GarageID AND GarageName = @GarageName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@GarageID", garageID);
                    command.Parameters.AddWithValue("@GarageName", garageName);
                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Garage has been opened successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No garage found with the provided ID and name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while updating garage status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            garageName = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(garageName) || string.IsNullOrEmpty(textBox2.Text.Trim()))
            {
                MessageBox.Show("Please enter all feilds.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox2.Text.Trim(), out garageID))
            {
                MessageBox.Show("Please enter a valid garage ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this garage? This action cannot be undone.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                return;
            }

            string query = "DELETE FROM Garage WHERE GarageID = @GarageID AND GarageName = @GarageName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@GarageID", garageID);
                    command.Parameters.AddWithValue("@GarageName", garageName);
                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Garage has been deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No garage found with the provided ID and name.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while deleting the garage: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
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

           GarageRegistration garageRegistration= new GarageRegistration(userID,true);
            garageRegistration.ShowDialog();

        }

        private void AdminGarageEdit_Load(object sender, EventArgs e)
        {

        }
    }
}
/*if (!int.TryParse(textBox3.Text.Trim(), out userID))
{
    MessageBox.Show("Please enter a valid user ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    return;
}*/