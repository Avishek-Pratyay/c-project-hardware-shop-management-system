namespace ManagementSystem
{
    partial class InventoryInfo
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.metroPanel3 = new MetroFramework.Controls.MetroPanel();
            this.dgvInventoryInfo = new MetroFramework.Controls.MetroGrid();
            this.metroPanel2 = new MetroFramework.Controls.MetroPanel();
            this.btnUpdateInventory = new MetroFramework.Controls.MetroButton();
            this.btnDeleteInventory = new MetroFramework.Controls.MetroButton();
            this.btnAddInventory = new MetroFramework.Controls.MetroButton();
            this.ProductId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuantityInStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateAdded = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metroPanel1.SuspendLayout();
            this.metroPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryInfo)).BeginInit();
            this.metroPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // metroPanel1
            // 
            this.metroPanel1.Controls.Add(this.metroPanel3);
            this.metroPanel1.Controls.Add(this.metroPanel2);
            this.metroPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 12;
            this.metroPanel1.Location = new System.Drawing.Point(27, 74);
            this.metroPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(1013, 455);
            this.metroPanel1.TabIndex = 0;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 13;
            // 
            // metroPanel3
            // 
            this.metroPanel3.Controls.Add(this.dgvInventoryInfo);
            this.metroPanel3.HorizontalScrollbarBarColor = true;
            this.metroPanel3.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel3.HorizontalScrollbarSize = 12;
            this.metroPanel3.Location = new System.Drawing.Point(221, 0);
            this.metroPanel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroPanel3.Name = "metroPanel3";
            this.metroPanel3.Size = new System.Drawing.Size(788, 455);
            this.metroPanel3.TabIndex = 3;
            this.metroPanel3.VerticalScrollbarBarColor = true;
            this.metroPanel3.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel3.VerticalScrollbarSize = 13;
            // 
            // dgvInventoryInfo
            // 
            this.dgvInventoryInfo.AllowUserToAddRows = false;
            this.dgvInventoryInfo.AllowUserToDeleteRows = false;
            this.dgvInventoryInfo.AllowUserToResizeRows = false;
            this.dgvInventoryInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventoryInfo.BackgroundColor = System.Drawing.Color.RosyBrown;
            this.dgvInventoryInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvInventoryInfo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvInventoryInfo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvInventoryInfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvInventoryInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventoryInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ProductId,
            this.ProductName,
            this.QuantityInStock,
            this.Price,
            this.DateAdded});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Red;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvInventoryInfo.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvInventoryInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInventoryInfo.EnableHeadersVisualStyles = false;
            this.dgvInventoryInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvInventoryInfo.GridColor = System.Drawing.Color.White;
            this.dgvInventoryInfo.Location = new System.Drawing.Point(0, 0);
            this.dgvInventoryInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvInventoryInfo.Name = "dgvInventoryInfo";
            this.dgvInventoryInfo.ReadOnly = true;
            this.dgvInventoryInfo.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(211)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvInventoryInfo.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvInventoryInfo.RowHeadersWidth = 51;
            this.dgvInventoryInfo.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvInventoryInfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventoryInfo.Size = new System.Drawing.Size(788, 455);
            this.dgvInventoryInfo.TabIndex = 2;
            this.dgvInventoryInfo.UseCustomBackColor = true;
            this.dgvInventoryInfo.UseCustomForeColor = true;
            this.dgvInventoryInfo.UseStyleColors = true;
            // 
            // metroPanel2
            // 
            this.metroPanel2.Controls.Add(this.btnUpdateInventory);
            this.metroPanel2.Controls.Add(this.btnDeleteInventory);
            this.metroPanel2.Controls.Add(this.btnAddInventory);
            this.metroPanel2.HorizontalScrollbarBarColor = true;
            this.metroPanel2.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel2.HorizontalScrollbarSize = 12;
            this.metroPanel2.Location = new System.Drawing.Point(0, 0);
            this.metroPanel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroPanel2.Name = "metroPanel2";
            this.metroPanel2.Size = new System.Drawing.Size(213, 455);
            this.metroPanel2.TabIndex = 2;
            this.metroPanel2.VerticalScrollbarBarColor = true;
            this.metroPanel2.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel2.VerticalScrollbarSize = 13;
            // 
            // btnUpdateInventory
            // 
            this.btnUpdateInventory.AutoSize = true;
            this.btnUpdateInventory.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnUpdateInventory.Location = new System.Drawing.Point(4, 174);
            this.btnUpdateInventory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUpdateInventory.Name = "btnUpdateInventory";
            this.btnUpdateInventory.Size = new System.Drawing.Size(205, 32);
            this.btnUpdateInventory.Style = MetroFramework.MetroColorStyle.Silver;
            this.btnUpdateInventory.TabIndex = 8;
            this.btnUpdateInventory.Text = "Update Inventory\r\n";
            this.btnUpdateInventory.Theme = MetroFramework.MetroThemeStyle.Light;
            this.btnUpdateInventory.UseCustomBackColor = true;
            this.btnUpdateInventory.UseSelectable = true;
            this.btnUpdateInventory.Click += new System.EventHandler(this.BtnUpdateInventory_Click);
            // 
            // btnDeleteInventory
            // 
            this.btnDeleteInventory.AutoSize = true;
            this.btnDeleteInventory.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnDeleteInventory.Location = new System.Drawing.Point(4, 101);
            this.btnDeleteInventory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeleteInventory.Name = "btnDeleteInventory";
            this.btnDeleteInventory.Size = new System.Drawing.Size(205, 32);
            this.btnDeleteInventory.Style = MetroFramework.MetroColorStyle.Lime;
            this.btnDeleteInventory.TabIndex = 7;
            this.btnDeleteInventory.Text = "Delete Inventory\r\n";
            this.btnDeleteInventory.Theme = MetroFramework.MetroThemeStyle.Light;
            this.btnDeleteInventory.UseCustomBackColor = true;
            this.btnDeleteInventory.UseSelectable = true;
            this.btnDeleteInventory.Click += new System.EventHandler(this.BtnDeleteInventory_Click);
            // 
            // btnAddInventory
            // 
            this.btnAddInventory.AutoSize = true;
            this.btnAddInventory.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnAddInventory.Location = new System.Drawing.Point(4, 30);
            this.btnAddInventory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddInventory.Name = "btnAddInventory";
            this.btnAddInventory.Size = new System.Drawing.Size(205, 32);
            this.btnAddInventory.Style = MetroFramework.MetroColorStyle.Lime;
            this.btnAddInventory.TabIndex = 2;
            this.btnAddInventory.Text = "Add Inventory\r\n";
            this.btnAddInventory.Theme = MetroFramework.MetroThemeStyle.Light;
            this.btnAddInventory.UseCustomBackColor = true;
            this.btnAddInventory.UseSelectable = true;
            this.btnAddInventory.Click += new System.EventHandler(this.BtnAddInventory_Click);
            // 
            // ProductId
            // 
            this.ProductId.DataPropertyName = "ProductId";
            this.ProductId.HeaderText = "Product Id";
            this.ProductId.MinimumWidth = 6;
            this.ProductId.Name = "ProductId";
            this.ProductId.ReadOnly = true;
            // 
            // ProductName
            // 
            this.ProductName.DataPropertyName = "ProductName";
            this.ProductName.HeaderText = "Product Name";
            this.ProductName.MinimumWidth = 6;
            this.ProductName.Name = "ProductName";
            this.ProductName.ReadOnly = true;
            // 
            // QuantityInStock
            // 
            this.QuantityInStock.DataPropertyName = "Stock";
            this.QuantityInStock.HeaderText = "Number in Stock";
            this.QuantityInStock.MinimumWidth = 6;
            this.QuantityInStock.Name = "QuantityInStock";
            this.QuantityInStock.ReadOnly = true;
            // 
            // Price
            // 
            this.Price.DataPropertyName = "ProductPrice";
            this.Price.HeaderText = "Product Price";
            this.Price.MinimumWidth = 6;
            this.Price.Name = "Price";
            this.Price.ReadOnly = true;
            // 
            // DateAdded
            // 
            this.DateAdded.DataPropertyName = "Date";
            this.DateAdded.HeaderText = "Date Added";
            this.DateAdded.MinimumWidth = 6;
            this.DateAdded.Name = "DateAdded";
            this.DateAdded.ReadOnly = true;
            // 
            // InventoryInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.metroPanel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Movable = false;
            this.Name = "InventoryInfo";
            this.Padding = new System.Windows.Forms.Padding(27, 74, 27, 25);
            this.Resizable = false;
            this.ShadowType = MetroFramework.Forms.MetroFormShadowType.AeroShadow;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "InventoryInfo";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.InventoryInfo_FormClosed);
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryInfo)).EndInit();
            this.metroPanel2.ResumeLayout(false);
            this.metroPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroPanel metroPanel3;
        private MetroFramework.Controls.MetroPanel metroPanel2;
        private MetroFramework.Controls.MetroButton btnAddInventory;
        private MetroFramework.Controls.MetroButton btnUpdateInventory;
        private MetroFramework.Controls.MetroButton btnDeleteInventory;
        private MetroFramework.Controls.MetroGrid dgvInventoryInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuantityInStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateAdded;
    }
}