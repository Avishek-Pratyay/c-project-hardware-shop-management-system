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
    public partial class SelectAmount : MetroForm
    {  public int Quantity { get; set; }
        private decimal maxQuantity;
        public decimal MaxQuantity { 
            get { return maxQuantity; }
            set { if (value <= 0)
                {

                    throw new ArgumentException("Stock Out");
                }
            else
                { maxQuantity = value; }
            }
                
        }
        public SelectAmount()
        {
            InitializeComponent();
            
        
          }
        public void SetValue()
        {
            numericUpDown.Maximum = MaxQuantity;
            numericUpDown.Minimum = 1;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Quantity = int.Parse(numericUpDown.Value.ToString());
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                return;
            }
        }
    }
}
