using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    
    public partial class VehicleOwnerView : Form
    {
        int userId;
        VehicleOwner user;

        private void SetActiveButton(Button btn)
        {

            foreach (Control c in panel1.Controls)
            {
                if (c is Button b)
                {
                    b.BackColor = Color.White;
                    b.ForeColor = Color.Black;
                }
            }

            btn.BackColor = Color.FromArgb(30, 91, 255);
            btn.ForeColor = Color.White;
        }

        public VehicleOwnerView(int userId)
        {

            InitializeComponent();
            this.userId = userId;
            user = new VehicleOwner(userId);

        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void VehicleOwnweView_Load(object sender, EventArgs e)
        {
            SetActiveButton(button2);
            MyVehicleView uc = new MyVehicleView(userId);
            panel2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Add(uc);
        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            SetActiveButton(button2);
            MyVehicleView uc = new MyVehicleView(userId);
            panel2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Add(uc);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SetActiveButton(button3);
            FuelRequest uc = new FuelRequest(userId);
            panel2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Add(uc);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SetActiveButton(button4);
            RequestGarageService uc = new RequestGarageService(userId);
            panel2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Add(uc);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                SignIn form2 = new SignIn();
                form2.Show();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            SetActiveButton(button6);
            VehicleUserUpdate uc = new VehicleUserUpdate(userId);
            panel2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Add(uc);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
