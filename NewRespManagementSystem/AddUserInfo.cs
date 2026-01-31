using MetroFramework.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagementSystem
{
    public partial class AddUserInfo : MetroForm
    {
        public string UserFirstName { get; private set; }
        public string UserLastName { get; private set; }
        public string Password { get; private set; }
        DateTime UserDateTime { get; set; }
        DataAccess Access { get; set; }
       
        public string Id { get; private set; }
        OwnerDashBoardForm OwnerDashBoardForm { get; set; }

       

        public AddUserInfo(DataAccess dataAccess )
        {
            InitializeComponent();
            Access = dataAccess;
            txtId.Text = this.AutoGenerateID();
            txtPassword.Text=this.AutoGeneratePassword();

            

        }

        public string AutoGenerateID()
        {
            string query = "select TOP 1 Id from AllUserInfo order by Id DESC";
            Access.SqlExecute(query);
            string id= Access.SqlCommand.ExecuteScalar() as String;
            string[] idSplit = id.Split('-');
            int x = int.Parse(idSplit[1]);
            x++;
            return idSplit[0] + "-" + x;

        }
        public string AutoGeneratePassword()
        {
            try
            {
                string validString = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                Random random = new Random();
                Password = string.Empty;

                do
                {
                    for (int i = 0; i < 4; i++)
                    {
                        int index = random.Next(validString.Length);
                        Password += validString[index];
                    }
                } while (!PasswordIsValid(Password));


            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return Password;

        }
        private bool PasswordIsValid(string password)
        {
            string query = $"select Password from AllUserInfo where Password= @password";

            Access.SqlExecute(query,("@password",password));


            if (Access.SqlCommand.ExecuteScalar() as string == null) { return true; }
            else
                return false;

        }

      

        private void BtnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {



                try
                {
                    if (dtpJoiningDate.Checked)
                    {



                        string query = "INSERT INTO AllUserInfo (Id, Password, FirstName, LastName, Role, JoiningDate, Salary) " +
                            "VALUES (@Id, @Password, @FirstName, @LastName, @Role, @JoiningDate, @Salary)";

                        Access.SqlExecute(query,("@Id",txtId.Text),("@Password",txtPassword.Text),("@Firstname",txtFirstName.Text),("@LastName",txtLastName.Text),("@Salary",txtSalary.Text),("@Role",txtRole.Text),("@JoiningDate",dtpJoiningDate.Value.Date));


                        

                        int count = Access.DMLoperation();


                        if (count > 0)
                        {
                            MessageBox.Show("Successfully Added", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DialogResult=DialogResult.OK;


                        }
                        else
                        {
                            MessageBox.Show("Invalid", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Question);
                        }
                    }
                    else
                    {

                        MessageBox.Show("Invalid Date Selected", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error{ex}", "Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

                }

            }
            else
            {
                return;
            }
        }
    }
}
