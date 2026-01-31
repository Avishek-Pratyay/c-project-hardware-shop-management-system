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
    public partial class CheckCustomerInfo : MetroForm
    {   DataAccess DataAccess { get; set; }
        public string CustomerID { get; set; }
        public CheckCustomerInfo(DataAccess dataAccess)
        {
            InitializeComponent();
            DataAccess = dataAccess;
        }

        private void BtnEnterPhone_Click(object sender, EventArgs e)
        {
            try {
                if(CheckIfCustomerInfoExists(txtphoneNumber.Text))
                { 
                    MessageBox.Show("Customer already exists adding to existing data", "Infomation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    int length = txtphoneNumber.Text.Length;
                    if (txtphoneNumber.Text == string.Empty||length!=11)
                    { MessageBox.Show("Invalid Phone Number", "Information", MessageBoxButtons.RetryCancel, MessageBoxIcon.Information); }
                    else
                    {
                        MessageBox.Show("Customer does not exist please create a new Customer", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CustomerInfoAdding customerInfoAdding = new CustomerInfoAdding(DataAccess,txtphoneNumber.Text);
                        
                        customerInfoAdding.ShowDialog();
                        this.CustomerID = customerInfoAdding.CustomerId;
                        DialogResult = DialogResult.OK;
                    }

                }
                

            } catch(Exception ex)
            {

                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool CheckIfCustomerInfoExists(string phone)
        {
            
            int.TryParse(phone, out int result);
            string query = "Select *from CustomerInfo where Phone=@result";
            DataAccess.SqlExecute(query,("@result",result));
            DataTable dataTable = DataAccess.PopulateDataTable();
            
            if(dataTable.Rows.Count > 0 )
            {
               CustomerID= dataTable.Rows[0]["Id"].ToString().Trim();
                return true;
            }
            else
            {
                return false;
            }


        }
    }
}
