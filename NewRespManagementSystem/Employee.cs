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
    public partial class Employee : Form
    {
      
        private StartWindow StartWindow { get; set; }
        DataAccess DataAccess { get; set; }
        private DataSet DataSet { get; set; }
        public Employee(StartWindow startWindow)
        {
            InitializeComponent();
            this.Show();
            StartWindow = startWindow;
            StartWindow.Visible = false;
            
            DataAccess = new DataAccess();
            DataAccess.SqlExecute("Select * From CustomerInfo");
            this.DataSet = DataAccess.PopulateDataset();
            this.PopulateGridview();



        }
        private void PopulateGridview()
        {
            this.dgvAllInfo.DataSource = this.DataSet.Tables[0];
            this.dgvAllInfo.Columns["Id"].HeaderText = "CustomerId";
            this.dgvAllInfo.Columns["FirstName"].HeaderText = "FirstName";
            this.dgvAllInfo.Columns["LastName"].HeaderText = "LastName";
            this.dgvAllInfo.Columns["Phone"].HeaderText = "Phone";
        }

            private void Employee_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PopulateGridview1()
        {
            this.dgvAllInfo.DataSource = this.DataSet.Tables[0];
            this.dgvAllInfo.Columns["ProductId"].HeaderText = "ProductId";
            this.dgvAllInfo.Columns["ProductName"].HeaderText = "ProductName";
            this.dgvAllInfo.Columns["ProductPrice"].HeaderText = "ProductPrice";
            this.dgvAllInfo.Columns["Stock"].HeaderText = "Stock";
        }
       

        private void stock_Click_1(object sender, EventArgs e)
        {
            DataAccess.SqlExecute("Select * From ProductInfo");
            this.DataSet = DataAccess.PopulateDataset();
           
            PopulateGridview1();
        }


        private void clear_Click(object sender, EventArgs e)
        {
            this.txtSearch.Clear();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void deletecustomer_Click(object sender, EventArgs e)
        {

        }

        private void addcustomer_Click(object sender, EventArgs e)
        {

        }

        private void updatecustomer_Click(object sender, EventArgs e)
        {

        }

        private void search_Click(object sender, EventArgs e)
        {
             try
            {
                string query = "select * from CustomerInfo where Id = @id";
                string querry = "select * from ProductInfo where Id = @id";
                DataAccess.SqlExecute(query, ("@id",txtSearch.Text)) ;

                this.DataSet = DataAccess.PopulateDataset();
                this.PopulateGridview();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            CartForm cartForm = new CartForm(this);

        }
    }
}
