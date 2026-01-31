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
    public partial class EmployeeDashboard : Form
    {
      
        private StartWindow StartWindow { get; set; }
        DataAccess DataAccess { get; set; }
        private DataSet DataSet { get; set; }
        public EmployeeDashboard(StartWindow startWindow, DataAccess access)
        {
            InitializeComponent();
            
            StartWindow = startWindow;
            
            StartWindow.Hide();
            DataAccess = access;

            this.Show();

            this.PopulateGridview();
            

            


        }
        public void PopulateGridview()
        {
            DataAccess.SqlExecute("Select * From CustomerInfo");
            DataTable dataTable = DataAccess.PopulateDataTable();

            this.dgvAllInfo.DataSource = dataTable;
            dgvAllInfo.ClearSelection();

        }

            private void Employee_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Restart();
        }

      

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            CartForm cartForm = new CartForm(this,DataAccess);
            

        }

        private void btnAddcustomer_Click(object sender, EventArgs e)
        {

        }

        private void btnDeletecustomer_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvAllInfo.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dgvAllInfo.SelectedRows[0];
                    string userId = selectedRow.Cells["Id"].Value.ToString();
                    string query = "delete from CustomerInfo where Id=@userId";
                    DataAccess.SqlExecute(query, ("@userId", userId));
                    
                   int count= DataAccess.DMLoperation();
                    if (count > 0)
                    {


                        MessageBox.Show("Deleted Successfully", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else
                {
                    MessageBox.Show("Please select a Row first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            PopulateGridview();
        }

        private void btnUpdatecustomer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAllInfo.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dgvAllInfo.SelectedRows[0];
                    EditCustomerInfo editCustomerinfo = new EditCustomerInfo(DataAccess);
                    editCustomerinfo.CustomerId = selectedRow.Cells["Id"].Value.ToString();
                    editCustomerinfo.FirstName = selectedRow.Cells["FirstName"].Value.ToString();
                    editCustomerinfo.LastName = selectedRow.Cells["LastName"].Value.ToString();
                    editCustomerinfo.Phone = selectedRow.Cells["Phone"].Value.ToString();
                    DateTime.TryParse(selectedRow.Cells["DateCreated"].Value.ToString(), out DateTime date);
                    editCustomerinfo.DateTime = date;
                    editCustomerinfo.SetValue();
                    editCustomerinfo.ShowDialog();


                    
                    this.PopulateGridview();
                }
                else
                {
                    MessageBox.Show("Please select a Row first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAllInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }





        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {

                DataTable dataTable = new DataTable();
                string query = $"Select * from CustomerInfo Where Id=@Id";
                DataAccess.SqlExecute(query);
                DataAccess.SqlCommand.Parameters.AddWithValue("@Id",txtBoxSearch.Text);
                dataTable  = DataAccess.PopulateDataTable();
                this.PopulateGridview();
                this.dgvAllInfo.DataSource = dataTable;

            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occured: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtBoxSearch.Clear();
        }

        private void BtnLogOut_Click(object sender, EventArgs e)
        {
            this.StartWindow.Show();
            this.Hide();
           
        }
    }
}
