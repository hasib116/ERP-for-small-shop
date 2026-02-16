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

namespace SBA
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (txtuserName.Text == "" || txtpassword.Text == "")
            {
                MessageBox.Show("Please enter Username and Password");
                return;
            }

            DataAccess da = new DataAccess();

            string sql = "SELECT usertype FROM user_tab " +
                         "WHERE UseName='" + txtuserName.Text +
                         "' AND password='" + txtpassword.Text + "'";

            DataTable dt = da.ExecuteQueryTable(sql);

            if (dt.Rows.Count == 1)
            {
                string usertype = dt.Rows[0]["usertype"].ToString();

                if (usertype == "admin")
                {
                   
                    Dashboard ad = new Dashboard("admin");
                    ad.Show();
                    this.Hide();
                }
                else if (usertype == "staff")
                {
                   
                    Dashboard sd = new Dashboard("staff");
                    sd.Show();
                    this.Hide();
                   
                    
                }

            }
            else
            {
                MessageBox.Show("Invalid Username or Password",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Dashboard ad = new Dashboard("customer");
            ad.Show();
            this.Hide();

        }
    }
}

