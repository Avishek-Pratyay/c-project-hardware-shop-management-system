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
    public partial class EditUserInfo :MetroForm
    {       DataAccess DataAccess { get; set; }
            OwnerDashBoardForm OwnerDashBoardForm { get; set; }
        private string UserId { set; get; }
        private string UserPassword { set; get; }
       private string UserFirstName { set; get; }
        private string UserLastName { set; get; }
       private DateTime UserDateTime { set; get; }
        private string UserSalary { set; get; }

        public EditUserInfo(OwnerDashBoardForm ownerDashBoardForm,string userId,string userPassword,string userFirstName,string userLastName,DateTime userDateTime,string userSalary)
                 {
            InitializeComponent();
            DataAccess = new DataAccess();




            this.Show();
            OwnerDashBoardForm = ownerDashBoardForm;
            txtFirstName.Text = userFirstName;
            txtLastName.Text = userLastName;
            txtId.Text = userId;
            txtPassword.Text = userPassword;
            txtRole.Text = "Employee";
            txtSalary.Text = userSalary;
            dtpJoiningDate.Value = userDateTime.Date;

        }



 
       

        private void BtnSaveInfo_Click(object sender, EventArgs e)
        {

            UserId= txtId.Text;
            UserFirstName = txtFirstName.Text; 
            UserLastName=txtLastName.Text;
            UserDateTime = dtpJoiningDate.Value.Date;
            UserSalary = txtSalary.Text; 
            
             
            
             
           

            try
            {
                string query = "UPDATE AllUserInfo SET FirstName = @firstName, LastName = @lastName, Salary = @salary, JoiningDate = @joiningDate WHERE Id = @Id";

                DataAccess.SqlExecute(query);
                DataAccess.SqlCommand.Parameters.AddWithValue("@Id", UserId);
                DataAccess.SqlCommand.Parameters.AddWithValue("@firstName", UserFirstName);
                DataAccess.SqlCommand.Parameters.AddWithValue("@lastName", UserLastName);
                DataAccess.SqlCommand.Parameters.AddWithValue("@joiningDate", UserDateTime);
                DataAccess.SqlCommand.Parameters.AddWithValue("@salary", UserSalary);
                DataAccess.DMLoperation();
                MessageBox.Show("Successfully Updated", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void EditUserInfo_FormClosed(object sender, FormClosedEventArgs e)
        {
            OwnerDashBoardForm.Show();
        }

        private void EditUserInfo_Load(object sender, EventArgs e)
        {
            

        }

        private void txtId_Click(object sender, EventArgs e)
        {

        }
    }
}
