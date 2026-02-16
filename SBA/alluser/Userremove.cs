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
    public partial class Userremove : UserControl
    {

        private DataAccess Da;
        private string Sql;
        public Userremove()
        {
            InitializeComponent();
            Da = new DataAccess();
            this.Load += Userremove_Load;
        }

        private void Userremove_Load(object sender, EventArgs e)
        {
            PopulateGridView();
            dgvUserRemove.ReadOnly = true;
            dgvUserRemove.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUserRemove.MultiSelect = false;
            dgvUserRemove.AllowUserToAddRows = false;

        }



        private void PopulateGridView()
        {
            Sql = "SELECT Sl, [Name], Category, Price FROM data_tab";
            PopulateGridView(Sql);
        }

        private void PopulateGridView(string sql)
        {
            DataSet ds = Da.ExecuteQuery(sql);
            dgvUserRemove.DataSource = ds.Tables[0];
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtdsearch_TextChanged(object sender, EventArgs e)
        {
            Sql = "SELECT Sl, Name, category, price FROM data_tab " + "WHERE Name LIKE '" + txtdsearch.Text + "%'"; PopulateGridView(Sql);
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dgvUserRemove.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (Da.Sqlcon.State != ConnectionState.Open)
                    Da.Sqlcon.Open();

                string sql = @"DELETE FROM data_tab WHERE Sl = @sl";

                using (SqlCommand cmd = new SqlCommand(sql, Da.Sqlcon))
                {
                    cmd.Parameters.Add("@sl", SqlDbType.Int).Value =
                        Convert.ToInt32(dgvUserRemove.SelectedRows[0].Cells["Sl"].Value);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Record deleted successfully");
                    else
                        MessageBox.Show("Delete failed");
                }

                PopulateGridView();
                ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error:\n" + ex.Message);
            }
            finally
            {
                if (Da.Sqlcon.State == ConnectionState.Open)
                    Da.Sqlcon.Close();
            }
        }

        private void ClearAll()
        {
            throw new NotImplementedException();
        }
    }
}
