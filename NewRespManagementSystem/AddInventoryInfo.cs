using MetroFramework.Forms;
using System;
using System.Windows.Forms;

namespace ManagementSystem
{
    public partial class AddInventoryInfo : MetroForm
    {
        public string ProductName { get; set; }
        public int ProductQuantity { get; set; }
        public int ProductPrices { get; set; }
        public DateTime UserDateTime { get; set; }
        DataAccess DataAccess { get; set; }
        public String ProductId { get; set; }
        public AddInventoryInfo()
        {
            InitializeComponent();
            DataAccess = new DataAccess();
            txtBoxProductId.Text = this.AutoIdGenerator();

        }
        private string AutoIdGenerator()
        {
            string query = "select TOP 1 ProductId from ProductInfo order by ProductId DESC";
            DataAccess.SqlExecute(query);
            string id = DataAccess.SqlCommand.ExecuteScalar() as String;
            string[] idSplit = id.Split('-');
            int temp = int.Parse(idSplit[1]);
            temp++;
            return idSplit[0] + "-" + temp.ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {

            DialogResult = MessageBox.Show("Are you sure?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                ProductId = txtBoxProductId.Text;
                ProductName = txtBoxProductName.Text;
                ProductPrices = int.Parse(txtPrice.Text);
                ProductQuantity = int.Parse(txtBoxQuantiy.Text);
                UserDateTime = dtpDate.Value.Date;
                MessageBox.Show("Successfully Saved", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                return;
            }
        }
    }
}
