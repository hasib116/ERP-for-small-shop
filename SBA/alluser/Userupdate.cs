using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SBA.alluser
{
    public partial class Userupdate : UserControl
    {
        private DataAccess Da;
        private string Sql;

        public Userupdate()
        {
            InitializeComponent();
            Da = new DataAccess();
            this.Load += Userupdate_Load;
        }

        private void Userupdate_Load(object sender, EventArgs e)
        {
            PopulateGridView();

            dgvUserUpdate.ReadOnly = true;
            dgvUserUpdate.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUserUpdate.MultiSelect = false;
            dgvUserUpdate.AllowUserToAddRows = false;

            dgvUserUpdate.CellClick += dgvUserUpdate_CellClick;
        }

        private void dgvUserUpdate_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtupdatename.Text =
                    dgvUserUpdate.Rows[e.RowIndex].Cells["Name"].Value.ToString();

                txtupdtcategory.Text =
                    dgvUserUpdate.Rows[e.RowIndex].Cells["Category"].Value.ToString();

                txtupdtprice.Text =
                    dgvUserUpdate.Rows[e.RowIndex].Cells["Price"].Value.ToString();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtupdatename.Text) ||
                string.IsNullOrWhiteSpace(txtupdtcategory.Text) ||
                string.IsNullOrWhiteSpace(txtupdtprice.Text))
            {
                MessageBox.Show("Please select a row first");
                return;
            }

            if (!float.TryParse(txtupdtprice.Text, out float price))
            {
                MessageBox.Show("Invalid price");
                return;
            }

            try
            {
                if (Da.Sqlcon.State != ConnectionState.Open)
                    Da.Sqlcon.Open();

                string sql = @"UPDATE data_tab
               SET [Name] = @name,
                   Category = @category,
                   Price = @price
               WHERE Sl = @sl";

                using (SqlCommand cmd = new SqlCommand(sql, Da.Sqlcon))
                {
                    cmd.Parameters.Add("@sl", SqlDbType.Int).Value =
         Convert.ToInt32(dgvUserUpdate.SelectedRows[0].Cells["Sl"].Value);

                    cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = txtupdatename.Text.Trim();
                    cmd.Parameters.Add("@category", SqlDbType.VarChar).Value = txtupdtcategory.Text.Trim();
                    cmd.Parameters.Add("@price", SqlDbType.Float).Value =
                        float.Parse(txtupdtprice.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                       ;
                    else
                        MessageBox.Show("No matching record found");
                }

                PopulateGridView();
                ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error:\n" + ex.Message);
            }
            finally
            {
                if (Da.Sqlcon.State == ConnectionState.Open)
                    Da.Sqlcon.Close();
            }
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            Sql = @"SELECT Sl, Name, Category, Price 
                    FROM data_tab
                    WHERE Name LIKE @name + '%'";

            using (SqlCommand cmd = new SqlCommand(Sql, Da.Sqlcon))
            {
                cmd.Parameters.AddWithValue("@name", txtsearch.Text.Trim());
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUserUpdate.DataSource = dt;
            }
        }

        private void PopulateGridView()
        {
            Sql = "SELECT Sl, Name, Category, Price FROM data_tab";
            PopulateGridView(Sql);
        }

        private void PopulateGridView(string sql)
        {
            DataSet ds = Da.ExecuteQuery(sql);
            dgvUserUpdate.DataSource = ds.Tables[0];
        }
        private void ClearAll()
        {
            txtupdatename.Clear();
            txtupdtprice.Clear();
            txtupdtcategory.SelectedIndex = -1;
        }
    }
}
