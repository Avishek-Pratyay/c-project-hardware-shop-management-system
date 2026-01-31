namespace ManagementSystem
{
    partial class Employee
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.stock = new System.Windows.Forms.Button();
            this.logout = new System.Windows.Forms.Button();
            this.updatecustomer = new System.Windows.Forms.Button();
            this.deletecustomer = new System.Windows.Forms.Button();
            this.addcustomer = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.clear = new System.Windows.Forms.Button();
            this.search = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvAllInfo = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.stock);
            this.panel1.Controls.Add(this.logout);
            this.panel1.Controls.Add(this.updatecustomer);
            this.panel1.Controls.Add(this.deletecustomer);
            this.panel1.Controls.Add(this.addcustomer);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(239, 500);
            this.panel1.TabIndex = 0;
            // 
            // stock
            // 
            this.stock.Location = new System.Drawing.Point(47, 358);
            this.stock.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.stock.Name = "stock";
            this.stock.Size = new System.Drawing.Size(144, 43);
            this.stock.TabIndex = 2;
            this.stock.Text = "Stock";
            this.stock.UseVisualStyleBackColor = true;
            this.stock.Click += new System.EventHandler(this.stock_Click_1);
            // 
            // logout
            // 
            this.logout.Location = new System.Drawing.Point(56, 454);
            this.logout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.logout.Name = "logout";
            this.logout.Size = new System.Drawing.Size(75, 23);
            this.logout.TabIndex = 1;
            this.logout.Text = "Log Out";
            this.logout.UseVisualStyleBackColor = true;
            this.logout.Click += new System.EventHandler(this.logout_Click);
            // 
            // updatecustomer
            // 
            this.updatecustomer.Location = new System.Drawing.Point(47, 274);
            this.updatecustomer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.updatecustomer.Name = "updatecustomer";
            this.updatecustomer.Size = new System.Drawing.Size(144, 38);
            this.updatecustomer.TabIndex = 0;
            this.updatecustomer.Text = "Update Information";
            this.updatecustomer.UseVisualStyleBackColor = true;
            this.updatecustomer.Click += new System.EventHandler(this.updatecustomer_Click);
            // 
            // deletecustomer
            // 
            this.deletecustomer.Location = new System.Drawing.Point(47, 174);
            this.deletecustomer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.deletecustomer.Name = "deletecustomer";
            this.deletecustomer.Size = new System.Drawing.Size(144, 38);
            this.deletecustomer.TabIndex = 0;
            this.deletecustomer.Text = "Delete Customer";
            this.deletecustomer.UseVisualStyleBackColor = true;
            this.deletecustomer.Click += new System.EventHandler(this.deletecustomer_Click);
            // 
            // addcustomer
            // 
            this.addcustomer.Location = new System.Drawing.Point(47, 63);
            this.addcustomer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.addcustomer.Name = "addcustomer";
            this.addcustomer.Size = new System.Drawing.Size(144, 34);
            this.addcustomer.TabIndex = 0;
            this.addcustomer.Text = "Add Customer";
            this.addcustomer.UseVisualStyleBackColor = true;
            this.addcustomer.Click += new System.EventHandler(this.addcustomer_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.btnAddToCart);
            this.panel2.Controls.Add(this.clear);
            this.panel2.Controls.Add(this.search);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.dgvAllInfo);
            this.panel2.Location = new System.Drawing.Point(257, 12);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1092, 502);
            this.panel2.TabIndex = 1;
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Location = new System.Drawing.Point(244, 75);
            this.btnAddToCart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(100, 28);
            this.btnAddToCart.TabIndex = 4;
            this.btnAddToCart.Text = "Add to Cart";
            this.btnAddToCart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddToCart.UseVisualStyleBackColor = true;
            this.btnAddToCart.Click += new System.EventHandler(this.BtnAddToCart_Click);
            // 
            // clear
            // 
            this.clear.Location = new System.Drawing.Point(661, 190);
            this.clear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.clear.Name = "clear";
            this.clear.Size = new System.Drawing.Size(75, 23);
            this.clear.TabIndex = 3;
            this.clear.Text = " Clear";
            this.clear.UseVisualStyleBackColor = true;
            this.clear.Click += new System.EventHandler(this.clear_Click);
            // 
            // search
            // 
            this.search.Location = new System.Drawing.Point(555, 188);
            this.search.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(75, 23);
            this.search.TabIndex = 3;
            this.search.Text = "Search";
            this.search.UseVisualStyleBackColor = true;
            this.search.Click += new System.EventHandler(this.search_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(341, 188);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(195, 22);
            this.txtSearch.TabIndex = 2;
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
            this.dgvAllInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAllInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllInfo.Location = new System.Drawing.Point(3, 215);
            this.dgvAllInfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAllInfo.Name = "dgvAllInfo";
            this.dgvAllInfo.ReadOnly = true;
            this.dgvAllInfo.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            this.dgvAllInfo.RowTemplate.Height = 24;
            this.dgvAllInfo.Size = new System.Drawing.Size(1085, 286);
            this.dgvAllInfo.TabIndex = 0;
            // 
            // Employee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1361, 527);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Employee";
            this.Text = "Employee";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Employee_FormClosed);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button updatecustomer;
        private System.Windows.Forms.Button deletecustomer;
        private System.Windows.Forms.Button addcustomer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvAllInfo;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button clear;
        private System.Windows.Forms.Button search;
        private System.Windows.Forms.Button logout;
        private System.Windows.Forms.Button stock;
        private System.Windows.Forms.Button btnAddToCart;
    }
}