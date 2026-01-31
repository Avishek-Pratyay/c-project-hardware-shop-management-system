using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystem
{
    public class DataAccess
    {
       public SqlConnection SqlConnection {  get; set; }
      public  SqlCommand SqlCommand { get; set; }
        public SqlDataAdapter SqlDataAdapter { get; set; }
        
        
        public DataAccess()
        {
            SqlConnection = new SqlConnection("Data Source=DESKTOP-EARPA1R\\SQLEXPRESS;Initial Catalog=ManangementSystem;Integrated Security=True;Encrypt=False");
            SqlConnection.Open();
        }
        public void SqlExecute(string query)
        {
            SqlCommand = new SqlCommand(query,this.SqlConnection);
        }
        public void SqlExecute(string query,params(string name,object value)[] parameters)
        {
            SqlCommand = new SqlCommand(query, this.SqlConnection);
            foreach(var(name,value)in  parameters)
            {
                SqlCommand.Parameters.AddWithValue(name, value);
            }
        }
        public DataSet PopulateDataset()
        {
            SqlDataAdapter = new SqlDataAdapter(SqlCommand);
          DataSet  DataSet = new DataSet();
             SqlDataAdapter.Fill(DataSet);
            return DataSet;
        }
        public int DMLoperation()
        {
           
            return SqlCommand.ExecuteNonQuery();
        }
        public DataTable PopulateDataTable()
        {
            DataTable table = new DataTable();
            SqlDataAdapter=new SqlDataAdapter(SqlCommand);
            SqlDataAdapter.Fill(table);
            return table;
        }

    }
}
