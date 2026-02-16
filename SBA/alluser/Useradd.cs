using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SBA.alluser
{
    public partial class Useradd : UserControl
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }


        public Useradd()
        {
            InitializeComponent();
            Da = new DataAccess();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtaddname.Text) ||
                string.IsNullOrWhiteSpace(txtaddprice.Text) ||
                string.IsNullOrWhiteSpace(cbaddcategory.Text))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (!float.TryParse(txtaddprice.Text, out float price))
            {
                MessageBox.Show("Invalid price value");
                return;
            }

            try
            {
                if (Da.Sqlcon.State != ConnectionState.Open)
                    Da.Sqlcon.Open();

                this.Sql = "SELECT COUNT(*) FROM data_tab WHERE Name = @name";
                SqlCommand checkCmd = new SqlCommand(this.Sql, Da.Sqlcon);
                checkCmd.Parameters.AddWithValue("@name", txtaddname.Text.Trim());

                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (exists == 1)
                {
                    this.Sql = @"UPDATE data_tab
                                 SET Category = @category,
                                     Price = @price
                                 WHERE Name = @name";

                    SqlCommand updateCmd = new SqlCommand(this.Sql, Da.Sqlcon);
                    updateCmd.Parameters.AddWithValue("@name", txtaddname.Text.Trim());
                    updateCmd.Parameters.AddWithValue("@category", cbaddcategory.Text);
                    updateCmd.Parameters.AddWithValue("@price", price);

                    updateCmd.ExecuteNonQuery();
                    
                }
               
                else
                {
                    this.Sql = @"INSERT INTO data_tab (Name, Category, Price)
                                 VALUES (@name, @category, @price)";

                    SqlCommand insertCmd = new SqlCommand(this.Sql, Da.Sqlcon);
                    insertCmd.Parameters.AddWithValue("@name", txtaddname.Text.Trim());
                    insertCmd.Parameters.AddWithValue("@category", cbaddcategory.Text);
                    insertCmd.Parameters.AddWithValue("@price", price);

                    insertCmd.ExecuteNonQuery();
                    
                }

                PopulateGridView();
                ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving data\n\n" + ex.Message);
            }
            finally
            {
                if (Da.Sqlcon.State == ConnectionState.Open)
                    Da.Sqlcon.Close();
            }
        }

        private void PopulateGridView()
        {
            this.Sql = "SELECT Name, Category, Price FROM data_tab";
            this.Ds = Da.ExecuteQuery(this.Sql);
            
        }

        private void ClearAll()
        {
            txtaddname.Clear();
            txtaddprice.Clear();
            cbaddcategory.SelectedIndex = -1;
        }
    }
}
