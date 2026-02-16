using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SBA.alluser
{
    public partial class UserCreateac : UserControl
    {
        private DataAccess Da;
        private DataSet Ds;

        public UserCreateac()
        {
            InitializeComponent();
            Da = new DataAccess();
            PopulateGridView();
        }

        private void btncrt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtcuser.Text) ||
                string.IsNullOrWhiteSpace(txtcpass.Text) ||
                string.IsNullOrWhiteSpace(txtctype.Text))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            try
            {
                string checkSql =
                    "SELECT COUNT(*) FROM user_tab WHERE usename = @usename";

                using (SqlCommand checkCmd = new SqlCommand(checkSql, Da.Sqlcon))
                {
                    checkCmd.Parameters.AddWithValue("@usename", txtcuser.Text.Trim());

                    if (Da.Sqlcon.State != ConnectionState.Open)
                        Da.Sqlcon.Open();

                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                    Da.Sqlcon.Close();

                    if (exists > 0)
                    {
                        string updateSql =
                            @"UPDATE user_tab
                              SET password = @password,
                                  usertype = @usertype
                              WHERE usename = @usename";

                        SqlParameter[] updateParams =
                        {
                            new SqlParameter("@usename", txtcuser.Text.Trim()),
                            new SqlParameter("@password", txtcpass.Text.Trim()),
                            new SqlParameter("@usertype", txtctype.Text.Trim())
                        };

                        Da.ExecuteDML(updateSql, updateParams);
                        MessageBox.Show("User updated successfully");
                    }
                    else
                    {
                        string insertSql =
                            @"INSERT INTO user_tab (usename, password, usertype)
                              VALUES (@usename, @password, @usertype)";

                        SqlParameter[] insertParams =
                        {
                            new SqlParameter("@usename", txtcuser.Text.Trim()),
                            new SqlParameter("@password", txtcpass.Text.Trim()),
                            new SqlParameter("@usertype", txtctype.Text.Trim())
                        };

                        Da.ExecuteDML(insertSql, insertParams);
                        MessageBox.Show("User created successfully");
                    }
                }

                PopulateGridView();
                ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n" + ex.Message);
            }
        }

        private void PopulateGridView()
        {
            string sql = "SELECT usename, usertype FROM user_tab";
            Ds = Da.ExecuteQuery(sql);
            dataGridView1.DataSource = Ds.Tables[0];
        }

        private void ClearAll()
        {
            txtcuser.Clear();
            txtcpass.Clear();
            txtctype.Clear();
        }

        private class dataGridView1
        {
            public static DataTable DataSource { get; internal set; }
        }
    }
}
