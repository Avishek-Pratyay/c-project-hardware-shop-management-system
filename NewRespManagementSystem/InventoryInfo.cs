using MetroFramework.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagementSystem
{
    public partial class InventoryInfo :MetroForm
    {   OwnerDashBoardForm OwnerDashBoardForm { get; set; }
        DataAccess Access { get; set; }
        private DataTable DataTable { get; set; }

        public InventoryInfo(OwnerDashBoardForm ownerDashBoardForm)
        {
            InitializeComponent();
            Access = new DataAccess();
            OwnerDashBoardForm=ownerDashBoardForm;
            this.Show();
            this.PopulateGridview();

        }
        private void PopulateGridview()
        {
            try {
                string query = "select * from ProductInfo";
                Access.SqlExecute(query);
                DataTable = Access.PopulateDataTable();
                this.dgvInventoryInfo.DataSource = DataTable;
                dgvInventoryInfo.ClearSelection();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
         

        private void InventoryInfo_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void BtnShowInfo_Click(object sender, EventArgs e)
        {
            this.PopulateGridview();

        }

        private void BtnAddInventory_Click(object sender, EventArgs e)
        {
            try
            { 
                AddInventoryInfo addInventoryInfo = new AddInventoryInfo();
                if (addInventoryInfo.ShowDialog() == DialogResult.Yes)
                {
                    string productId=addInventoryInfo.ProductId;
                    string productName = addInventoryInfo.ProductName;
                    int quantity = addInventoryInfo.ProductQuantity;
                    DateTime date = addInventoryInfo.UserDateTime.Date;
                    int price = addInventoryInfo.ProductPrices;
                    string query = "insert into Productinfo (Productid,ProductName,Stock,ProductPrice,Date) values (@id,@name,@quantity,@price,@date)";
                    Access.SqlExecute(query, ("@id", productId), ("@name", productName), ("@quantity", quantity), ("@price", price), ("@date", date));
                    
                    Access.DMLoperation();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.PopulateGridview();
        }

        private void BtnUpdateInventory_Click(object sender, EventArgs e)
        {
            try
            {

                if (dgvInventoryInfo.SelectedRows.Count > 0)
                { DialogResult result = MessageBox.Show("Are you sure you want to continue?", "Question", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (result == DialogResult.OK)
                    {
                        UpdateInventory updateInventory = new UpdateInventory();
                        DataGridViewRow selectedRow = dgvInventoryInfo.SelectedRows[0];
                        updateInventory.ProductId = selectedRow.Cells["ProductId"].Value.ToString();
                        updateInventory.ProductName = selectedRow.Cells["ProductName"].Value.ToString();
                        updateInventory.Quantity = int.Parse(selectedRow.Cells["QuantityInStock"].Value.ToString());
                        updateInventory.Price = Convert.ToInt32(selectedRow.Cells["Price"].Value);
                        DateTime gridDate = (DateTime)selectedRow.Cells["DateAdded"].Value;
                        string date = gridDate.ToString("yyyy-MM-dd");


                        if (DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime userDateTime))
                            updateInventory.UserDateTime = userDateTime;
                        else
                        {
                            MessageBox.Show($"An error occurred:Invalid DateTime{userDateTime}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        updateInventory.SetValue();


                        DialogResult dialogResult = updateInventory.ShowDialog();
                        if (dialogResult == DialogResult.OK)
                        {
                            string query = "update ProductInfo set ProductName=@name,Stock=@quantity,ProductPrice=@price,Date=@date Where ProductId=@id";
                            Access.SqlExecute(query);
                            Access.SqlCommand.Parameters.AddWithValue("@id", selectedRow.Cells["ProductId"].Value.ToString());
                            Access.SqlCommand.Parameters.AddWithValue("@name", updateInventory.ProductName);
                            Access.SqlCommand.Parameters.AddWithValue("@quantity",updateInventory.Quantity);
                            Access.SqlCommand.Parameters.AddWithValue("@price", updateInventory.Price);
                            Access.SqlCommand.Parameters.AddWithValue("@date", updateInventory.UserDateTime.Date);
                            Access.DMLoperation();
                        }
                    }
                    else
                    {
                        return;
                    }



                }
                else
                {
                    MessageBox.Show("No rows selected","Error",MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                }
            } catch(Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.PopulateGridview();
        }

        private void BtnDeleteInventory_Click(object sender, EventArgs e)
        {
            try
            {if(dgvInventoryInfo.SelectedRows.Count > 0)
                {if (MessageBox.Show("Are you sure you want to delete?", "Question", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        string productId = dgvInventoryInfo.SelectedRows[0].Cells["ProductId"].Value.ToString();
                        string query = "DELETE FROM ProductInfo WHERE ProductId =@id";
                        
                        Access.SqlExecute(query,("@id",productId));
                        


                        Access.SqlCommand.ExecuteNonQuery();
                        MessageBox.Show("Successully Deleted", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                else { return; }
                }
                else
                {
                    MessageBox.Show("Please select a Row first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.PopulateGridview();
        }
    }
}
