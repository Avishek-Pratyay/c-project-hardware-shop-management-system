namespace ManagementSystem
{
    partial class EmployeeDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnUpdatecustomer = new System.Windows.Forms.Button();
            this.btnDeletecustomer = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.btnStockInformation = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtBoxSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvAllInfo = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PurchasedAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpdatecustomer
            // 
            this.btnUpdatecustomer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnUpdatecustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatecustomer.Location = new System.Drawing.Point(307, 20);
            this.btnUpdatecustomer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdatecustomer.Name = "btnUpdatecustomer";
            this.btnUpdatecustomer.Size = new System.Drawing.Size(173, 31);
            this.btnUpdatecustomer.TabIndex = 0;
            this.btnUpdatecustomer.Text = "Update Information";
            this.btnUpdatecustomer.UseVisualStyleBackColor = true;
            this.btnUpdatecustomer.Click += new System.EventHandler(this.btnUpdatecustomer_Click);
            // 
            // btnDeletecustomer
            // 
            this.btnDeletecustomer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnDeletecustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletecustomer.Location = new System.Drawing.Point(10, 20);
            this.btnDeletecustomer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDeletecustomer.Name = "btnDeletecustomer";
            this.btnDeletecustomer.Size = new System.Drawing.Size(156, 31);
            this.btnDeletecustomer.TabIndex = 0;
            this.btnDeletecustomer.Text = "Delete Customer";
            this.btnDeletecustomer.UseVisualStyleBackColor = true;
            this.btnDeletecustomer.Click += new System.EventHandler(this.btnDeletecustomer_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnLogOut);
            this.panel2.Controls.Add(this.btnStockInformation);
            this.panel2.Controls.Add(this.btnClear);
            this.panel2.Controls.Add(this.btnUpdatecustomer);
            this.panel2.Controls.Add(this.btnSearch);
            this.panel2.Controls.Add(this.btnDeletecustomer);
            this.panel2.Controls.Add(this.txtBoxSearch);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.dgvAllInfo);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1196, 527);
            this.panel2.TabIndex = 1;
            // 
            // btnLogOut
            // 
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogOut.Location = new System.Drawing.Point(982, 20);
            this.btnLogOut.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(123, 30);
            this.btnLogOut.TabIndex = 5;
            this.btnLogOut.Text = "Log Out";
            this.btnLogOut.UseVisualStyleBackColor = true;
            this.btnLogOut.Click += new System.EventHandler(this.BtnLogOut_Click);
            // 
            // btnStockInformation
            // 
            this.btnStockInformation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnStockInformation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockInformation.Location = new System.Drawing.Point(621, 20);
            this.btnStockInformation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStockInformation.Name = "btnStockInformation";
            this.btnStockInformation.Size = new System.Drawing.Size(240, 31);
            this.btnStockInformation.TabIndex = 4;
            this.btnStockInformation.Text = "Stock Information and Cart";
            this.btnStockInformation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStockInformation.UseVisualStyleBackColor = true;
            this.btnStockInformation.Click += new System.EventHandler(this.BtnAddToCart_Click);
            // 
            // btnClear
            // 
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Location = new System.Drawing.Point(719, 172);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 43);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = " Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSearch.Location = new System.Drawing.Point(555, 172);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(116, 41);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtBoxSearch
            // 
            this.txtBoxSearch.Location = new System.Drawing.Point(341, 188);
            this.txtBoxSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Size = new System.Drawing.Size(195, 26);
            this.txtBoxSearch.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 192);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(306, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Write The ID You Want To Search :";
            // 
            // dgvAllInfo
            // 
            this.dgvAllInfo.AllowUserToAddRows = false;
            this.dgvAllInfo.AllowUserToDeleteRows = false;
            this.dgvAllInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAllInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.FirstName,
            this.LastName,
            this.PurchasedAmount,
            this.DateCreated,
            this.Phone});
            this.dgvAllInfo.Location = new System.Drawing.Point(3, 215);
            this.dgvAllInfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAllInfo.Name = "dgvAllInfo";
            this.dgvAllInfo.ReadOnly = true;
            this.dgvAllInfo.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            this.dgvAllInfo.RowTemplate.Height = 24;
            this.dgvAllInfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAllInfo.Size = new System.Drawing.Size(1196, 314);
            this.dgvAllInfo.TabIndex = 0;
            this.dgvAllInfo.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAllInfo_CellContentClick);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Customer ID";
            this.Id.MinimumWidth = 6;
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // FirstName
            // 
            this.FirstName.DataPropertyName = "FirstName";
            this.FirstName.HeaderText = "First Name";
            this.FirstName.MinimumWidth = 6;
            this.FirstName.Name = "FirstName";
            this.FirstName.ReadOnly = true;
            // 
            // LastName
            // 
            this.LastName.DataPropertyName = "LastName";
            this.LastName.HeaderText = "Last Name";
            this.LastName.MinimumWidth = 6;
            this.LastName.Name = "LastName";
            this.LastName.ReadOnly = true;
            // 
            // PurchasedAmount
            // 
            this.PurchasedAmount.DataPropertyName = "Ammount";
            this.PurchasedAmount.HeaderText = "Purchased Amount";
            this.PurchasedAmount.MinimumWidth = 6;
            this.PurchasedAmount.Name = "PurchasedAmount";
            this.PurchasedAmount.ReadOnly = true;
            // 
            // DateCreated
            // 
            this.DateCreated.DataPropertyName = "DateCreated";
            this.DateCreated.HeaderText = "Date Created";
            this.DateCreated.MinimumWidth = 6;
            this.DateCreated.Name = "DateCreated";
            this.DateCreated.ReadOnly = true;
            // 
            // Phone
            // 
            this.Phone.DataPropertyName = "Phone";
            this.Phone.HeaderText = "Phone";
            this.Phone.MinimumWidth = 6;
            this.Phone.Name = "Phone";
            this.Phone.ReadOnly = true;
            // 
            // EmployeeDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1196, 527);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "EmployeeDashboard";
            this.Text = "Employee";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Employee_FormClosed);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnUpdatecustomer;
        private System.Windows.Forms.Button btnDeletecustomer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvAllInfo;
        private System.Windows.Forms.TextBox txtBoxSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnStockInformation;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn FirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn LastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn PurchasedAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateCreated;
        private System.Windows.Forms.DataGridViewTextBoxColumn Phone;
    }
}