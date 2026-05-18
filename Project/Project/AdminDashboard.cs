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
    public partial class AdminDashboard : UserControl
    {
        string connectionString = "data source=SHAHIR\\SQLEXPRESS; database=FuelGarageDB; integrated security=SSPI";
        Admin user;
        public AdminDashboard()
        {
            InitializeComponent();
            
        }
        public AdminDashboard(Admin user)
        {
            InitializeComponent();
            this.user = user;
            
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            
            label3.Text = user.Name ;  
            label4.Text = '0'+ user.PhoneNo.ToString();
            label6.Text = user.totalUser.ToString();
            label12.Text = user.totalGarage.ToString();
            label13.Text = user.totalPump.ToString();

            try
            {
                string query = "SELECT ISNULL(Max(OctanePrice),0) FROM Pump";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        decimal maxPrice = Convert.ToDecimal(result);   
                        label14.Text = maxPrice.ToString();

                    }
                }
                string query2 = "SELECT ISNULL(Max(DieselPrice),0) FROM Pump";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query2, connection))
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        decimal maxPrice = Convert.ToDecimal(result);
                        label15.Text = maxPrice.ToString();
                    }
                }
                string query3 = "SELECT ISNULL(Max(PetrolPrice),0) FROM Pump";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query3, connection))
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        decimal maxPrice = Convert.ToDecimal(result);
                        label16.Text = maxPrice.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }


        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }
    }
}
