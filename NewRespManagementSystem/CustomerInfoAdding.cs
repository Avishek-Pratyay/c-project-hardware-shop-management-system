using MetroFramework.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagementSystem
{
    public partial class CustomerInfoAdding : MetroForm
    {DataAccess DataAccess { get;set;}
        public string CustomerId { set; get; }
        public CustomerInfoAdding(DataAccess dataAccess,string phone)
        {
            InitializeComponent();
            DataAccess= dataAccess;
            string id = CustomerIdGenerator();
            txtId.Text = id;
            
            txtPhone.Text = phone;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                
                string firstName = txtFirstName.Text;
                string lastName = txtLastName.Text;
                string id = txtId.Text;
                string phone= txtPhone.Text;
                CustomerId=txtId.Text;
                DateTime dateTime = new DateTime();
                DateTime.TryParse(dtpCreatedDate.Value.ToString(), out dateTime);
                string query = "INSERT INTO CustomerInfo (Id, FirstName,LastName,DateCreated,Phone) VALUES (@id, @firstName,@lastName,@date,@phone)";
                DataAccess.SqlExecute(query, ("@id", id), ("@firstName", firstName), ("@lastName", lastName), ("@date", dateTime),("@phone",phone));
                DataAccess.DMLoperation();
                MessageBox.Show("Successfully Added","Information",MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }
        private string CustomerIdGenerator()
        {
            string query = "select top 1 Id from CustomerInfo Order by Id DESC";
            DataAccess.SqlExecute(query);
            DataTable dt = DataAccess.PopulateDataTable();
            if (dt.Rows.Count > 0)
            {


                string idFull = dt.Rows[0]["Id"].ToString();
                string[] idNumber = idFull.Split('-');
                int.TryParse(idNumber[1], out int x);
                x++;
                return idNumber[0] + "-" + x.ToString();
            }
            else
            {
                return "c-10";
            }
        }
    }
}
