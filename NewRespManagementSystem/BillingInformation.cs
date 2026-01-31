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
    public partial class BillingInformation : MetroForm
    {   
        public int Amount { set; get; }
        public int Purchased { set; get; }
        public string CustomerID { set; get; }
        public string CustomerFirstName { set; get; }
        public string CustomerLastName { set; get; }
        public string CustomerPhone { set; get; }
        private string UserId { set; get; }

        public BillingInformation()
        {
            InitializeComponent();
            UserId = UserInformation.UserId;
        }
        public void SetTotalAmount()
        {
            txtTotalAmount.Text=Amount.ToString();
            txtBillingId.Text = UserId;
            txtFirstName.Text = CustomerFirstName;
            txtLastName.Text = CustomerLastName;
            txtPhone.Text = CustomerPhone;
            txtCustomerId.Text = CustomerID;
            MessageBox.Show("Successfully Purchased","Succcess",MessageBoxButtons.OK,MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
