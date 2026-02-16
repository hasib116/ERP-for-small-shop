using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBA
{
    internal class DataAccess
    {
        private SqlConnection sqlcon;
        public SqlConnection Sqlcon
        {
            get { return this.sqlcon; }
            set { this.sqlcon = value; }
        }

        private SqlCommand sqlcom;
        public SqlCommand Sqlcom
        {
            get { return this.sqlcom; }
            set { this.sqlcom = value; }
        }

        private SqlDataAdapter sda;
        public SqlDataAdapter Sda
        {
            get { return this.sda; }
            set { this.sda = value; }
        }

        private DataSet ds;
        public DataSet Ds
        {
            get { return this.ds; }
            set { this.ds = value; }
        }

        public DataAccess()
        {
            this.sqlcon = new SqlConnection(
                "Server=LAPTOP-DT2EB5IO\\SQLEXPRESS;" +
                "Database=Usr;" +
                "User Id=hasib;" +
                "Password=haque;"
            );
            this.Sqlcon.Open(); 
        }

        private void QueryText(string query)
        {
            this.Sqlcom = new SqlCommand(query, this.Sqlcon);
        }

        public DataSet ExecuteQuery(string sql)
        {
            try
            {
                this.QueryText(sql);
                this.Sda = new SqlDataAdapter(this.Sqlcom);
                this.Ds = new DataSet();
                this.Sda.Fill(this.Ds);
                return this.Ds;
            }
            catch (Exception exc)
            {
                return null;
            }
        }

        private void OpenConnection()
        {
            if (this.Sqlcon.State == ConnectionState.Closed || this.Sqlcon.State == ConnectionState.Broken)
            {
                this.Sqlcon.Open();
            }
        }

        private void CloseConnection()
        {
            if (this.Sqlcon.State == ConnectionState.Open)
            {
                this.Sqlcon.Close();
            }
        }

        public DataTable ExecuteQueryTable(string sql, SqlParameter[] param)
        {
            try
            {
                OpenConnection();
                sqlcom = new SqlCommand(sql, sqlcon);
                if (param != null)
                    sqlcom.Parameters.AddRange(param);
                sda = new SqlDataAdapter(sqlcom);
                ds = new DataSet();
                sda.Fill(ds);
                return ds.Tables.Count > 0 ? ds.Tables[0] : null;
            }
            finally
            {
                CloseConnection();
            }
        }

        public DataTable ExecuteQueryTable(string sql)
        {
            this.QueryText(sql);
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return this.Ds.Tables.Count > 0 ? this.Ds.Tables[0] : null; 
        }

        public int ExecuteUpdateQuery(string sql)
        {
            this.QueryText(sql);
            int u = this.Sqlcom.ExecuteNonQuery();
            return u;
        }

        internal DataSet ExecuteQuery()
        {
            throw new NotImplementedException();
        }

        internal int ExecuteUpdate(string sql)
        {
            throw new NotImplementedException();
        }

        internal void ExecuteDML(string insertSql, SqlParameter[] insertParams)
        {
            throw new NotImplementedException();
        }
    }
}