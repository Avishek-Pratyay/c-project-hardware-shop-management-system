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
    public partial class CustomerInfo : MetroForm
    {   
        public CustomerInfo()
        {
            InitializeComponent();
            DataAccess dataAccess = new DataAccess();
            string query = "select * from CustomerInfo";
            dataAccess.SqlExecute(query);
           DataTable dataTable= dataAccess.PopulateDataTable();
            dgvCustomer.DataSource = dataTable;
            dgvCustomer.ClearSelection();
        }
    }
}
