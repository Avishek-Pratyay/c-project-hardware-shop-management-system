using MetroFramework.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagementSystem
{
    public partial class UpdateInventory : MetroForm
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        private int quantity;
public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Value must be non-negative", nameof(Quantity));
                }
                else
                quantity = value;
            }
        }
        private int price;
        public int Price
        {
            get { return price; }
            set { if(value < 0)
                    throw new ArgumentException("Value must be non-negative",nameof(Price));
            else
                    price = value;
                    }
        }
        public DateTime UserDateTime { get; set; }
        
        public UpdateInventory()
        {
            InitializeComponent();
            

        }
        public void SetValue()
        {
            txtBoxProductId.Text = ProductId;
            txtBoxProductName.Text = ProductName;
            txtBoxQuantity.Text = Quantity.ToString();
            txtPrice.Text = Price.ToString();
            dtpDate.Value = UserDateTime;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to continue?", "Question", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                try
                {
                    ProductId = txtBoxProductId.Text;
                    ProductName = txtBoxProductName.Text;
                    Quantity = int.Parse(txtBoxQuantity.Text);
                    Price = int.Parse(txtPrice.Text);
                    UserDateTime = dtpDate.Value.Date;
                    this.DialogResult = DialogResult.OK;
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            { return; }
        }
    }
}
