using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagementSystem
{
    public partial class EditCustomerInfo : Form
    {
        DataAccess DataAccess{ get; set; }
        
        EmployeeDashboard EmployeeDashboard{ get; set; }
        public string CustomerId { set; get; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
        public string Phone { set; get; }
        public DateTime DateTime { set; get; }
        
        public EditCustomerInfo(DataAccess  dataAccess)
        {
            InitializeComponent();

            DataAccess = dataAccess;

            
            
        }
        public void SetValue()
        {
            this.txtId.Text = CustomerId;
            this.txtFirstName.Text = FirstName;
            this.txtLastName.Text = LastName;
            this.txtPhone.Text = Phone;
            this.dtpCreatedDate.Value = DateTime;

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.CustomerId = txtId.Text;
            this.FirstName = txtFirstName.Text;
            this.LastName = txtLastName.Text;
            this.Phone =txtPhone.Text;
            this.DateTime = dtpCreatedDate.Value;

            try
            {
                string query = "UPDATE CustomerInfo SET FirstName = @firstName, LastName = @lastName, Phone = @phone, DateCreated = @EnterDate WHERE Id = @Id";

                DataAccess.SqlExecute(query);
                DataAccess.SqlCommand.Parameters.AddWithValue("@Id", CustomerId);
                DataAccess.SqlCommand.Parameters.AddWithValue("@firstName", FirstName);
                DataAccess.SqlCommand.Parameters.AddWithValue("@lastName", LastName);
                DataAccess.SqlCommand.Parameters.AddWithValue("@EnterDate", DateTime);
                DataAccess.SqlCommand.Parameters.AddWithValue("@phone", Phone);
            int count=DataAccess.DMLoperation();
                if (count > 0)
                { MessageBox.Show("Updated Successfully", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information); }

                DialogResult = DialogResult.OK;
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
