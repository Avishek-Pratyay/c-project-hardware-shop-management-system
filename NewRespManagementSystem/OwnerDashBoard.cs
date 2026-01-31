using System;
using System.Data;
using System.Windows.Forms;

namespace ManagementSystem
{
    public partial class OwnerDashBoardForm : Form
    {
        private DataSet DataSet { get; set; }
        StartWindow StartWindow { get; set; }
       DataAccess DataAccess { get; set; }
        private AddUserInfo AddUserInfo { get; set; }
         EditUserInfo EditUserInfo { get; set; }
       private string UserId { set; get; }
      private  string UserPassword { set; get; }
      private string UserFirstName { set; get; }
       private string UserLastName { set; get; }
       private DateTime UserDateTime { set; get; }
       private string UserSalary { set; get; }


        public OwnerDashBoardForm(StartWindow startWindow, DataAccess dataAccess)
        {
            InitializeComponent();
            StartWindow = startWindow;
            DataAccess = dataAccess;
            StartWindow.Visible = false;
            this.Visible = true;
           


        }
        

        private void OwnerDashBoardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                Application.Restart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void PopulateDataGrid()
        {
            DataAccess.SqlExecute("Select * From AllUserInfo");
            DataTable dataTable = DataAccess.PopulateDataTable();

            this.dgvAllInfo.DataSource = dataTable;
            dgvAllInfo.ClearSelection();

        }
       

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string query = $"select * from AllUserInfo where ID ={txtSearchBox.Text}";
                DataAccess.SqlExecute(query);

                this.DataSet = DataAccess.PopulateDataset();
                this.PopulateDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            


        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            this.txtSearchBox.Clear();
        }

        private void OwnerDashBoardForm_Load(object sender, EventArgs e)
        {
            
            try
            {
                this.PopulateDataGrid();
                dgvAllInfo.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void BtnAddUser_Click(object sender, EventArgs e)
        {
            AddUserInfo addUserInfo = new AddUserInfo(DataAccess);
            addUserInfo.ShowDialog();
            PopulateDataGrid();

            

        }

        private void DgvAllInfo_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAllInfo.SelectedRows.Count>0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete?", "Caution", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        DataGridViewRow selectedRow = dgvAllInfo.SelectedRows[0];
                        string userId = selectedRow.Cells["Id"].Value.ToString();
                        string query = "delete from AllUserInfo where Id=@userId";
                        DataAccess.SqlExecute(query);
                        DataAccess.SqlCommand.Parameters.AddWithValue("@userId", userId);
                        int count = DataAccess.DMLoperation();


                        if (count > 0)
                        {
                            MessageBox.Show("Successfully Added", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult = DialogResult.OK;


                        }
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                else
                {
                    return;
                }
            }
            else
            {
                MessageBox.Show("Please select a Row first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.PopulateDataGrid();
        }

        private void BtnUpdateInfo_Click(object sender, EventArgs e)
        {
            
            if(dgvAllInfo.SelectedRows.Count>0)
            {
                try
 {
                    if (dgvAllInfo.SelectedRows[0].Cells["Id"].Value.ToString() != null)
                    {
                        UserId = dgvAllInfo.SelectedRows[0].Cells["Id"].Value.ToString();
                       UserPassword = dgvAllInfo.SelectedRows[0].Cells["Password"].Value.ToString();
                        UserFirstName = dgvAllInfo.SelectedRows[0].Cells["FirstName"].Value.ToString();
                         UserLastName= dgvAllInfo.SelectedRows[0].Cells["LastName"].Value.ToString();
                        DateTime.TryParse(dgvAllInfo.SelectedRows[0].Cells["JoiningDate"].Value.ToString(), out DateTime userDateTime);
                        UserDateTime = userDateTime;
                        UserSalary = dgvAllInfo.SelectedRows[0].Cells["Salary"].Value.ToString();
                        EditUserInfo EditUserInfo = new EditUserInfo(this,UserId,UserPassword,UserFirstName,UserLastName,UserDateTime,UserSalary);
                    }

                  
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                PopulateDataGrid();
            }
            else
            {
                MessageBox.Show("Please select a Row first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnShowInventory_Click(object sender, EventArgs e)
        {
            InventoryInfo inventoryInfo = new InventoryInfo(this);
                this.Hide();
        }

        private void BtnShowCustomerInfo_Click(object sender, EventArgs e)
        {
            CustomerInfo customerInfo = new CustomerInfo();
            customerInfo.ShowDialog();

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            this.StartWindow.Show();
            this.Hide();
            

            
        }
    }
}
