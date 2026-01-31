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
    public partial class StartWindow : Form
    {
        private DataAccess Access { get; set; }
        private DataSet DataSet { get; set; }
       OwnerDashBoardForm OwnerDashBoardForm { get; set; }
        EmployeeDashboard Employee { get; set; }
        public StartWindow()
        {
            InitializeComponent();
            Access= new DataAccess();
            
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
           
          PerformLogin();
            
            
        }

        private void StartWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; 
            
           
                PerformLogin();

                
               
                
            }
        }
        private void Clear()
        {
            txtId.Clear();
            txtPassword.Clear();
        }
        private void PerformLogin()
        {
            try
            {
                string query = $"Select * from AllUserInfo Where Id='{txtId.Text}' and Password='{txtPassword.Text}'";
                Access.SqlExecute(query);





                this.DataSet = Access.PopulateDataset();
                if (this.DataSet.Tables[0].Rows.Count > 0 && DataSet.Tables[0].Rows[0]["Password"].ToString().Trim()==txtPassword.Text.Trim())
                {


                    if (this.DataSet.Tables[0].Rows[0]["Role"].ToString().Trim() == "Owner")
                    {
                        OwnerDashBoardForm = new OwnerDashBoardForm(this, Access);
                        UserInformation.UserId = txtId.Text;
                    }
                    else if (this.DataSet.Tables[0].Rows[0]["Role"].ToString().Trim() == "Employee")
                    {
                        Employee = new EmployeeDashboard(this, Access);
                        UserInformation.UserId = txtId.Text;
                    }


                }
                else
                {
                    MessageBox.Show("Inavlid ID or Password", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.Clear();
        }
    }
}
