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
    public partial class CartForm : MetroForm

    {   private DataAccess Access {  get; set; }
        private EmployeeDashboard Employee { get; set; }
        public CartForm(EmployeeDashboard employee,DataAccess data )
        {
            InitializeComponent();

            
            Employee = employee;
            Employee.Hide();
            Access = data;
            
            this.PopulateGridview();
            this.Show();



        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCartInfo.SelectedRows.Count > 0)
                {
                    string productId = dgvCartInfo.SelectedRows[0].Cells["id"].Value.ToString();
                    string productName = dgvCartInfo.SelectedRows[0].Cells["ProductName"].Value.ToString();
                    int productPrice = int.Parse(dgvCartInfo.SelectedRows[0].Cells["Price"].Value.ToString());
                    SelectAmount selectAmount = new SelectAmount();
                    selectAmount.MaxQuantity = decimal.Parse(dgvCartInfo.SelectedRows[0].Cells["QuantityInStock"].Value.ToString());
                    if (selectAmount.MaxQuantity <= 0) { MessageBox.Show("Out of Stock", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error); }
                    else
                    {
                        selectAmount.SetValue();

                        if (selectAmount.ShowDialog() == DialogResult.OK)
                        {
                            ListViewItem listViewItem = new ListViewItem(productId);
                            listViewItem.SubItems.Add(productName);
                            listViewItem.SubItems.Add(selectAmount.Quantity.ToString());
                            listViewItem.SubItems.Add(productPrice.ToString());
                            foreach (ListViewItem.ListViewSubItem subItem in listViewItem.SubItems)
                            {
                                subItem.Font = new Font("Arial", 10, FontStyle.Bold);
                            }

                                lvCart.Items.Add(listViewItem);


                        }
                    }

                }
                else
                {
                    MessageBox.Show("An error occurred: No rows Selected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(Exception ex)
            {

                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }
        private void PopulateGridview()
        {
            string query = "Select * from ProductInfo";
            Access.SqlExecute(query);
            DataTable dt =Access.PopulateDataTable();
            dgvCartInfo.DataSource = dt;
            dgvCartInfo.ClearSelection();

        }

        private void CartForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Employee.Show();
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            try
            { CheckCustomerInfo checkCustomerInfo = new CheckCustomerInfo(Access);
                checkCustomerInfo.ShowDialog();
                BillingInformation billingInfo = new BillingInformation();
                foreach (ListViewItem listViewItem in lvCart.Items)
                {
                    if (listViewItem.SubItems.Count >= 4)
                    { if (int.TryParse(listViewItem.SubItems[2].Text, out int amount) && int.TryParse(listViewItem.SubItems[3].Text, out int price))
                        {
                            billingInfo.Amount += amount * price;
                            int quantityBeingPurchased = int.Parse(listViewItem.SubItems[2].Text);
                            string query1 = "update ProductInfo set Stock=Stock-@purchasedQuantity where ProductId=@id";
                            Access.SqlExecute(query1, ("@purchasedQuantity", quantityBeingPurchased), ("@id", listViewItem.SubItems[0].Text));
                            Access.SqlCommand.ExecuteNonQuery();

                           
                           
                        }
                    }
                }
                string query2 = "select * from CustomerInfo where Id=@id";
                
                Access.SqlExecute(query2, ("@id", checkCustomerInfo.CustomerID));
                
                DataTable dataTable = Access.PopulateDataTable();
                
                billingInfo.CustomerID = dataTable.Rows[0]["Id"].ToString();
                billingInfo.CustomerFirstName= dataTable.Rows[0]["FirstName"].ToString();
                billingInfo.CustomerLastName= dataTable.Rows[0]["LastName"].ToString();
                billingInfo.CustomerPhone = dataTable.Rows[0]["Phone"].ToString();
                billingInfo.SetTotalAmount();
                billingInfo.ShowDialog();
                string query = "update CustomerInfo set Ammount=COALESCE(Ammount,0)+@billingInfo where Id=@id";
                Access.SqlExecute(query,("@billingInfo",billingInfo.Amount),("@id",checkCustomerInfo.CustomerID));
                Access.SqlCommand.ExecuteNonQuery();
              
                DialogResult dialogResult = DialogResult.OK;
                if (dialogResult == DialogResult.OK)
                {
                    lvCart.Items.Clear();
                    this.PopulateGridview();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }

        private void BtnUpdateCart_Click(object sender, EventArgs e)
        {
            if(lvCart.SelectedItems.Count > 0)
            {
                UpdateCart updateCart = new UpdateCart();
                updateCart.Amount = int.Parse(lvCart.SelectedItems[0].SubItems[2].Text);
                string productId = lvCart.SelectedItems[0].SubItems[0].Text;
                string query = "select * from ProductInfo where ProductId=@id";
                Access.SqlExecute(query, ("@id", productId));
                DataTable dataTable = Access.PopulateDataTable();
                updateCart.MaxAmount = decimal.Parse(dataTable.Rows[0]["Stock"].ToString());

                updateCart.SetValue();
                DialogResult result= updateCart.ShowDialog();
                if(result == DialogResult.OK)
                {
                    lvCart.SelectedItems[0].SubItems[2].Text=updateCart.Amount.ToString();
                }

            }
                 else
            {
                MessageBox.Show("An error occurred: No rows Selected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if(lvCart.SelectedItems.Count>0)
            {
                lvCart.Items.Remove(lvCart.SelectedItems[0]);
            }
            else
            {
                MessageBox.Show("An error occurred: No rows Selected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGoBack_Click(object sender, EventArgs e)
        {
            Employee.Show();
            this.Close();
            PopulateGridview();
            Employee.PopulateGridview();
        }
    }
}
