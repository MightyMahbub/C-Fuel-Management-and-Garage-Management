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
    public partial class GarageOwnerView : Form
    {
        int userId;
        public GarageOwnerView(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }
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
        private void GarageOwnerView_Load(object sender, EventArgs e)
        {
            SetActiveButton(button2);
            EditService uc = new EditService(userId);
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Clear();
            panel2.Controls.Add(uc);
        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            SetActiveButton(button2);
            EditService uc = new EditService(userId);
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Clear();
            panel2.Controls.Add(uc);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SetActiveButton(button3);
            ManageService uc = new ManageService(userId);   
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Clear();
            panel2.Controls.Add(uc);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            SetActiveButton(button4);
            GarageTotalSales uc = new GarageTotalSales(userId);
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Clear();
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
    }
}
