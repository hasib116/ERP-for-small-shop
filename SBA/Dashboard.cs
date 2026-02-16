using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace SBA
{
    public partial class Dashboard : Form
    {
        private string _userType;

        public Dashboard()
        {
            InitializeComponent();
        }
        public Dashboard(string user)
        {
            InitializeComponent();

            if (user == "customer")
            {
                btnadditem.Enabled = false;
                btnupdateitem.Enabled = false;
                btnremoveitem.Enabled = false;
                btnorder.Enabled = true;
                btnadditem.Hide();
                btnupdateitem.Hide();
                btnremoveitem.Hide();
                lblcreate.Hide();
            }
            else if (user == "staff")
            {

                btnadditem.Enabled = true;
                btnupdateitem.Enabled = true;
                btnremoveitem.Enabled = true;
                btnorder.Enabled = true;
                lblcreate.Hide();
            }

            else if (user == "admin")
            {
                btnadditem.Enabled = true;
                btnupdateitem.Enabled = true;
                btnremoveitem.Enabled = true;
                btnorder.Enabled = true;
            }
        }


        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            l.Show();
            this.Close();
        }
        private void Dashboard_Load(object sender, EventArgs e)
        {
            userdashboard1.Visible = true;
            userdashboard1.BringToFront();
            userorder1.Visible = false;
            useradd1.Visible = false;

        }


        private void btnorder_Click(object sender, EventArgs e)
        {

            userorder1.Visible = true;
            userorder1.BringToFront();

        }

        private void btnorder_Click_1(object sender, EventArgs e)
        {
            userorder1.Visible = true;
            userorder1.BringToFront();

        }

        private void btnadditem_Click(object sender, EventArgs e)
        {
            useradd1.Visible = true;
            useradd1.BringToFront();

            userorder1.Visible = false;
        }

        private void Dashboard_Load_1(object sender, EventArgs e)
        {
            userdashboard1.Visible = true;
            userdashboard1.BringToFront();
            userorder1.Visible = false;
            useradd1.Visible = false;
        }

        private void btnupdateitem_Click(object sender, EventArgs e)
        {
            userupdate1.Visible = true;
            userupdate1.BringToFront();
        }

        private void btnremoveitem_Click(object sender, EventArgs e)
        {
            userremove1.Visible = true;
            userremove1.BringToFront();
        }

        private void lblcreate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            userCreateac1.Visible = true;
            userCreateac1.BringToFront();
        }
    }
}
