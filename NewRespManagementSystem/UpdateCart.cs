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
    public partial class UpdateCart : MetroForm

    {   public int Amount { set; get; }
        public decimal MaxAmount { set; get; }
        public UpdateCart()
        {
            InitializeComponent();
        }
        public void SetValue()
        {   numericUpAndDown.Maximum = MaxAmount;
            numericUpAndDown.Minimum = 1;
            numericUpAndDown.Value = Amount;
           
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            Amount = (int)numericUpAndDown.Value;
            DialogResult = DialogResult.OK;
        }
    }
}
