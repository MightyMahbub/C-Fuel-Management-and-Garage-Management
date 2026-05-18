using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    public partial class AdminView : Form
    {
        int userId;
        Admin user;
        public AdminView()
        {
            InitializeComponent();
        }
        public AdminView(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            user = new Admin(userId);  //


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

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            SetActiveButton(button1);

            AdminDashboard uc = new AdminDashboard(user);

            panel2.Controls.Clear();        
            uc.Dock = DockStyle.Fill;       
            panel2.Controls.Add(uc);        
        
            

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SetActiveButton(button3);
            AdminEditUser uc = new AdminEditUser();
            panel2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Add(uc);



        }

        private void button1_Click(object sender, EventArgs e)
        {
            SetActiveButton(button1);

            AdminDashboard uc = new AdminDashboard(user);

            panel2.Controls.Clear();        
            uc.Dock = DockStyle.Fill;       
            panel2.Controls.Add(uc);        
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SetActiveButton(button2);
            AdminSearch uc = new AdminSearch();
            panel2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Add(uc);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SetActiveButton(button4);
            AdminPumpEdit uc = new AdminPumpEdit();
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
           

        }

        private void button6_Click(object sender, EventArgs e)
        {
            SetActiveButton(button6);
            AdminGarageEdit uc = new AdminGarageEdit();
            panel2.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel2.Controls.Add(uc);

        }
    }
}
