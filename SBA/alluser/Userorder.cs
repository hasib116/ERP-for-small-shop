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

namespace SBA.alluser
{
    public partial class Userorder : UserControl
    {
        private DataAccess Da;
        private string Sql;
        private DataSet Ds;

        private readonly DataGridViewCellEventHandler dgvUserUpdate_CellClick;

        public Userorder()
        {
            InitializeComponent();

            Da = new DataAccess();

            dgvUserUpdate_CellClick = new DataGridViewCellEventHandler(dgvorder_CellClick);

            this.Load += Userorder_Load;

            // FIX: quantity event hookup
            nudqun.ValueChanged += nudqun_ValueChanged;
        }

        private void Userorder_Load(object sender, EventArgs e)
        {
            PopulateGridView();

            dgvobox.ReadOnly = true;
            dgvobox.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvobox.MultiSelect = false;
            dgvobox.AllowUserToAddRows = false;
            dgvobox.CellClick += dgvUserUpdate_CellClick;

            // FIX: second grid setup
            dgvOrderList.AllowUserToAddRows = false;
            dgvOrderList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderList.MultiSelect = false;
        }

        private void dgvorder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtname.Text = dgvobox.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                txtprice.Text = dgvobox.Rows[e.RowIndex].Cells["Price"].Value.ToString();

                nudqun_ValueChanged(null, null); // FIX: auto total update
            }
        }

        private void PopulateGridView()
        {
            Sql = "SELECT Name, Category, Price FROM data_tab";
            PopulateGridView(Sql);
        }

        private void PopulateGridView(string sql)
        {
            DataSet ds = Da.ExecuteQuery(sql);
            dgvobox.DataSource = ds.Tables[0];
        }

        private void ClearAll()
        {
            txtname.Clear();
            txtprice.Clear();
            txttotal.Clear();
            nudqun.Value = 0;
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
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
                dgvobox.DataSource = dt;
            }
        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Sql = @"SELECT Sl, Name, Category, Price
                    FROM data_tab
                    WHERE Category LIKE @category + '%'
                    AND Name LIKE @name + '%'";

            using (SqlCommand cmd = new SqlCommand(Sql, Da.Sqlcon))
            {
                cmd.Parameters.AddWithValue("@category", comcategory.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtsearch.Text.Trim());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvobox.DataSource = dt;
            }
        }

        private void nudqun_ValueChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtprice.Text, out decimal price))
            {
                decimal quantity = nudqun.Value;
                txttotal.Text = (price * quantity).ToString("0.00");
            }
            else
            {
                txttotal.Text = "0.00";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtname.Text) ||
                string.IsNullOrWhiteSpace(txtprice.Text) ||
                nudqun.Value == 0)
            {
                MessageBox.Show("Select item and quantity first");
                return;
            }

            dgvOrderList.Rows.Add(
                txtname.Text,
                txtprice.Text,
                nudqun.Value.ToString(),
                txttotal.Text
            );

            CalculateGrandTotal(); // FIX
            ClearAll();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvOrderList.SelectedRows.Count > 0)
            {
                dgvOrderList.Rows.RemoveAt(dgvOrderList.SelectedRows[0].Index);
                CalculateGrandTotal(); // FIX
            }
            else
            {
                MessageBox.Show("Please select a row to remove");
            }
        }

        private void CalculateGrandTotal()
        {
            decimal grandTotal = 0;

            foreach (DataGridViewRow row in dgvOrderList.Rows)
            {
                if (row.Cells["Column4"].Value != null)
                {
                    decimal.TryParse(row.Cells["Column4"].Value.ToString(), out decimal value);
                    grandTotal += value;
                }
            }

            lblGrandTotal.Text = grandTotal.ToString("0.00");
        }
    }
}
