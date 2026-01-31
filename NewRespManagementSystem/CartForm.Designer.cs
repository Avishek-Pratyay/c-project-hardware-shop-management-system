namespace ManagementSystem
{
    partial class CartForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.metroPanel2 = new MetroFramework.Controls.MetroPanel();
            this.lvCart = new MetroFramework.Controls.MetroListView();
            this.cartProductId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cartProductName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.amount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cartPrice = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.metroPanel3 = new MetroFramework.Controls.MetroPanel();
            this.btnGoBack = new MetroFramework.Controls.MetroButton();
            this.btnDelete = new MetroFramework.Controls.MetroButton();
            this.btnCheckout = new MetroFramework.Controls.MetroButton();
            this.btnUpdateCart = new MetroFramework.Controls.MetroButton();
            this.btnAddToCart = new MetroFramework.Controls.MetroButton();
            this.dgvCartInfo = new MetroFramework.Controls.MetroGrid();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuantityInStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metroPanel1.SuspendLayout();
            this.metroPanel2.SuspendLayout();
            this.metroPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // metroPanel1
            // 
            this.metroPanel1.Controls.Add(this.metroPanel2);
            this.metroPanel1.Controls.Add(this.metroPanel3);
            this.metroPanel1.Controls.Add(this.dgvCartInfo);
            this.metroPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 12;
            this.metroPanel1.Location = new System.Drawing.Point(27, 74);
            this.metroPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(1408, 763);
            this.metroPanel1.TabIndex = 0;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 13;
            // 
            // metroPanel2
            // 
            this.metroPanel2.Controls.Add(this.lvCart);
            this.metroPanel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroPanel2.HorizontalScrollbarBarColor = true;
            this.metroPanel2.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel2.HorizontalScrollbarSize = 12;
            this.metroPanel2.Location = new System.Drawing.Point(0, 0);
            this.metroPanel2.Margin = new System.Windows.Forms.Padding(4);
            this.metroPanel2.Name = "metroPanel2";
            this.metroPanel2.Size = new System.Drawing.Size(475, 664);
            this.metroPanel2.TabIndex = 2;
            this.metroPanel2.VerticalScrollbarBarColor = true;
            this.metroPanel2.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel2.VerticalScrollbarSize = 13;
            // 
            // lvCart
            // 
            this.lvCart.Alignment = System.Windows.Forms.ListViewAlignment.SnapToGrid;
            this.lvCart.BackColor = System.Drawing.SystemColors.Info;
            this.lvCart.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cartProductId,
            this.cartProductName,
            this.amount,
            this.cartPrice});
            this.lvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvCart.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lvCart.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lvCart.FullRowSelect = true;
            this.lvCart.GridLines = true;
            this.lvCart.Location = new System.Drawing.Point(0, 0);
            this.lvCart.Margin = new System.Windows.Forms.Padding(4);
            this.lvCart.MultiSelect = false;
            this.lvCart.Name = "lvCart";
            this.lvCart.OwnerDraw = true;
            this.lvCart.Size = new System.Drawing.Size(475, 664);
            this.lvCart.Style = MetroFramework.MetroColorStyle.Lime;
            this.lvCart.TabIndex = 3;
            this.lvCart.Theme = MetroFramework.MetroThemeStyle.Light;
            this.lvCart.UseCompatibleStateImageBehavior = false;
            this.lvCart.UseCustomBackColor = true;
            this.lvCart.UseCustomForeColor = true;
            this.lvCart.UseSelectable = true;
            this.lvCart.UseStyleColors = true;
            this.lvCart.View = System.Windows.Forms.View.Details;
            // 
            // cartProductId
            // 
            this.cartProductId.Text = "Product ID";
            this.cartProductId.Width = 100;
            // 
            // cartProductName
            // 
            this.cartProductName.Text = "Product Name";
            this.cartProductName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.cartProductName.Width = 100;
            // 
            // amount
            // 
            this.amount.Text = "Amount";
            this.amount.Width = 80;
            // 
            // cartPrice
            // 
            this.cartPrice.Text = "Price";
            this.cartPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.cartPrice.Width = 72;
            // 
            // metroPanel3
            // 
            this.metroPanel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.metroPanel3.Controls.Add(this.btnGoBack);
            this.metroPanel3.Controls.Add(this.btnDelete);
            this.metroPanel3.Controls.Add(this.btnCheckout);
            this.metroPanel3.Controls.Add(this.btnUpdateCart);
            this.metroPanel3.Controls.Add(this.btnAddToCart);
            this.metroPanel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.metroPanel3.HorizontalScrollbarBarColor = true;
            this.metroPanel3.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel3.HorizontalScrollbarSize = 12;
            this.metroPanel3.Location = new System.Drawing.Point(0, 664);
            this.metroPanel3.Margin = new System.Windows.Forms.Padding(4);
            this.metroPanel3.Name = "metroPanel3";
            this.metroPanel3.Size = new System.Drawing.Size(1408, 99);
            this.metroPanel3.TabIndex = 4;
            this.metroPanel3.VerticalScrollbarBarColor = true;
            this.metroPanel3.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel3.VerticalScrollbarSize = 13;
            // 
            // btnGoBack
            // 
            this.btnGoBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnGoBack.DisplayFocus = true;
            this.btnGoBack.FontSize = MetroFramework.MetroButtonSize.Tall;
            this.btnGoBack.Highlight = true;
            this.btnGoBack.Location = new System.Drawing.Point(280, 35);
            this.btnGoBack.Margin = new System.Windows.Forms.Padding(4);
            this.btnGoBack.Name = "btnGoBack";
            this.btnGoBack.Size = new System.Drawing.Size(101, 23);
            this.btnGoBack.TabIndex = 6;
            this.btnGoBack.Text = "Go Back";
            this.btnGoBack.UseCustomBackColor = true;
            this.btnGoBack.UseCustomForeColor = true;
            this.btnGoBack.UseSelectable = true;
            this.btnGoBack.Click += new System.EventHandler(this.BtnGoBack_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.DisplayFocus = true;
            this.btnDelete.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnDelete.Highlight = true;
            this.btnDelete.Location = new System.Drawing.Point(857, 43);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(155, 28);
            this.btnDelete.Style = MetroFramework.MetroColorStyle.Green;
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Delete Cart Item";
            this.btnDelete.UseSelectable = true;
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // btnCheckout
            // 
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnCheckout.DisplayFocus = true;
            this.btnCheckout.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnCheckout.ForeColor = System.Drawing.Color.IndianRed;
            this.btnCheckout.Highlight = true;
            this.btnCheckout.Location = new System.Drawing.Point(17, 43);
            this.btnCheckout.Margin = new System.Windows.Forms.Padding(4);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(177, 28);
            this.btnCheckout.Style = MetroFramework.MetroColorStyle.Lime;
            this.btnCheckout.TabIndex = 2;
            this.btnCheckout.Text = "Confirm Checkout";
            this.btnCheckout.UseCustomBackColor = true;
            this.btnCheckout.UseCustomForeColor = true;
            this.btnCheckout.UseSelectable = true;
            this.btnCheckout.UseStyleColors = true;
            this.btnCheckout.Click += new System.EventHandler(this.BtnCheckout_Click);
            // 
            // btnUpdateCart
            // 
            this.btnUpdateCart.BackColor = System.Drawing.Color.White;
            this.btnUpdateCart.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnUpdateCart.Highlight = true;
            this.btnUpdateCart.Location = new System.Drawing.Point(644, 43);
            this.btnUpdateCart.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdateCart.Name = "btnUpdateCart";
            this.btnUpdateCart.Size = new System.Drawing.Size(128, 28);
            this.btnUpdateCart.Style = MetroFramework.MetroColorStyle.Lime;
            this.btnUpdateCart.TabIndex = 4;
            this.btnUpdateCart.Text = "Update Cart";
            this.btnUpdateCart.UseCustomBackColor = true;
            this.btnUpdateCart.UseCustomForeColor = true;
            this.btnUpdateCart.UseSelectable = true;
            this.btnUpdateCart.UseStyleColors = true;
            this.btnUpdateCart.Click += new System.EventHandler(this.BtnUpdateCart_Click);
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.BackColor = System.Drawing.Color.SeaShell;
            this.btnAddToCart.DisplayFocus = true;
            this.btnAddToCart.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnAddToCart.ForeColor = System.Drawing.Color.Salmon;
            this.btnAddToCart.Highlight = true;
            this.btnAddToCart.Location = new System.Drawing.Point(1088, 43);
            this.btnAddToCart.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(136, 28);
            this.btnAddToCart.Style = MetroFramework.MetroColorStyle.Lime;
            this.btnAddToCart.TabIndex = 3;
            this.btnAddToCart.Text = "Add To Cart";
            this.btnAddToCart.UseCustomBackColor = true;
            this.btnAddToCart.UseCustomForeColor = true;
            this.btnAddToCart.UseSelectable = true;
            this.btnAddToCart.UseStyleColors = true;
            this.btnAddToCart.Click += new System.EventHandler(this.BtnAddToCart_Click);
            // 
            // dgvCartInfo
            // 
            this.dgvCartInfo.AllowUserToAddRows = false;
            this.dgvCartInfo.AllowUserToDeleteRows = false;
            this.dgvCartInfo.AllowUserToResizeRows = false;
            this.dgvCartInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCartInfo.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvCartInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCartInfo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvCartInfo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(188)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(219)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCartInfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCartInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCartInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.ProductName,
            this.QuantityInStock,
            this.Price});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(219)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCartInfo.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCartInfo.EnableHeadersVisualStyles = false;
            this.dgvCartInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvCartInfo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvCartInfo.Location = new System.Drawing.Point(473, 0);
            this.dgvCartInfo.Margin = new System.Windows.Forms.Padding(4);
            this.dgvCartInfo.MultiSelect = false;
            this.dgvCartInfo.Name = "dgvCartInfo";
            this.dgvCartInfo.ReadOnly = true;
            this.dgvCartInfo.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(188)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(219)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCartInfo.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCartInfo.RowHeadersWidth = 51;
            this.dgvCartInfo.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.LightSkyBlue;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Gray;
            this.dgvCartInfo.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvCartInfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCartInfo.Size = new System.Drawing.Size(860, 576);
            this.dgvCartInfo.Style = MetroFramework.MetroColorStyle.Lime;
            this.dgvCartInfo.TabIndex = 3;
            this.dgvCartInfo.UseCustomBackColor = true;
            this.dgvCartInfo.UseCustomForeColor = true;
            // 
            // id
            // 
            this.id.DataPropertyName = "ProductId";
            this.id.HeaderText = "Product ID";
            this.id.MinimumWidth = 6;
            this.id.Name = "id";
            this.id.ReadOnly = true;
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
            this.QuantityInStock.HeaderText = "Stock";
            this.QuantityInStock.MinimumWidth = 6;
            this.QuantityInStock.Name = "QuantityInStock";
            this.QuantityInStock.ReadOnly = true;
            // 
            // Price
            // 
            this.Price.DataPropertyName = "ProductPrice";
            this.Price.HeaderText = "Price";
            this.Price.MinimumWidth = 6;
            this.Price.Name = "Price";
            this.Price.ReadOnly = true;
            // 
            // CartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1462, 862);
            this.Controls.Add(this.metroPanel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "CartForm";
            this.Padding = new System.Windows.Forms.Padding(27, 74, 27, 25);
            this.Style = MetroFramework.MetroColorStyle.Lime;
            this.Text = "Cart Operation";
            this.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CartForm_FormClosed);
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel2.ResumeLayout(false);
            this.metroPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroGrid dgvCartInfo;
        private MetroFramework.Controls.MetroPanel metroPanel2;
        private MetroFramework.Controls.MetroButton btnCheckout;
        private MetroFramework.Controls.MetroListView lvCart;
        private MetroFramework.Controls.MetroPanel metroPanel3;
        private MetroFramework.Controls.MetroButton btnAddToCart;
        private System.Windows.Forms.ColumnHeader cartProductId;
        private System.Windows.Forms.ColumnHeader cartProductName;
        private System.Windows.Forms.ColumnHeader amount;
        private System.Windows.Forms.ColumnHeader cartPrice;
        private MetroFramework.Controls.MetroButton btnUpdateCart;
        private MetroFramework.Controls.MetroButton btnDelete;
        private MetroFramework.Controls.MetroButton btnGoBack;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuantityInStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
    }
}