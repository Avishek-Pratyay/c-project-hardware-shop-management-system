namespace ManagementSystem
{
    partial class AddInventoryInfo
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
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.btnSave = new MetroFramework.Controls.MetroButton();
            this.dtpDate = new MetroFramework.Controls.MetroDateTime();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.txtPrice = new MetroFramework.Controls.MetroTextBox();
            this.txtBoxQuantiy = new MetroFramework.Controls.MetroTextBox();
            this.txtBoxProductName = new MetroFramework.Controls.MetroTextBox();
            this.txtBoxProductId = new MetroFramework.Controls.MetroTextBox();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // metroPanel1
            // 
            this.metroPanel1.AutoSize = true;
            this.metroPanel1.Controls.Add(this.btnSave);
            this.metroPanel1.Controls.Add(this.dtpDate);
            this.metroPanel1.Controls.Add(this.metroLabel5);
            this.metroPanel1.Controls.Add(this.txtPrice);
            this.metroPanel1.Controls.Add(this.txtBoxQuantiy);
            this.metroPanel1.Controls.Add(this.txtBoxProductName);
            this.metroPanel1.Controls.Add(this.txtBoxProductId);
            this.metroPanel1.Controls.Add(this.metroLabel4);
            this.metroPanel1.Controls.Add(this.metroLabel3);
            this.metroPanel1.Controls.Add(this.metroLabel2);
            this.metroPanel1.Controls.Add(this.metroLabel1);
            this.metroPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 12;
            this.metroPanel1.Location = new System.Drawing.Point(27, 74);
            this.metroPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(1053, 455);
            this.metroPanel1.Style = MetroFramework.MetroColorStyle.Green;
            this.metroPanel1.TabIndex = 0;
            this.metroPanel1.UseCustomBackColor = true;
            this.metroPanel1.UseCustomForeColor = true;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 13;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Beige;
            this.btnSave.DisplayFocus = true;
            this.btnSave.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnSave.FontWeight = MetroFramework.MetroButtonWeight.Regular;
            this.btnSave.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSave.Highlight = true;
            this.btnSave.Location = new System.Drawing.Point(769, 170);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(139, 28);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save Info";
            this.btnSave.UseCustomBackColor = true;
            this.btnSave.UseCustomForeColor = true;
            this.btnSave.UseSelectable = true;
            this.btnSave.UseStyleColors = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "yyyy-MM-DD";
            this.dtpDate.Location = new System.Drawing.Point(487, 324);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDate.MinimumSize = new System.Drawing.Size(0, 30);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(265, 30);
            this.dtpDate.TabIndex = 11;
            // 
            // metroLabel5
            // 
            this.metroLabel5.AutoSize = true;
            this.metroLabel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.metroLabel5.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel5.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel5.Location = new System.Drawing.Point(228, 329);
            this.metroLabel5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(117, 25);
            this.metroLabel5.TabIndex = 10;
            this.metroLabel5.Text = "Date Added :";
            this.metroLabel5.UseCustomBackColor = true;
            this.metroLabel5.UseCustomForeColor = true;
            this.metroLabel5.UseStyleColors = true;
            // 
            // txtPrice
            // 
            this.txtPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            // 
            // 
            // 
            this.txtPrice.CustomButton.Image = null;
            this.txtPrice.CustomButton.Location = new System.Drawing.Point(136, 2);
            this.txtPrice.CustomButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPrice.CustomButton.Name = "";
            this.txtPrice.CustomButton.Size = new System.Drawing.Size(31, 28);
            this.txtPrice.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtPrice.CustomButton.TabIndex = 1;
            this.txtPrice.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtPrice.CustomButton.UseSelectable = true;
            this.txtPrice.CustomButton.Visible = false;
            this.txtPrice.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtPrice.Lines = new string[0];
            this.txtPrice.Location = new System.Drawing.Point(487, 261);
            this.txtPrice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPrice.MaxLength = 32767;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.PasswordChar = '\0';
            this.txtPrice.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtPrice.SelectedText = "";
            this.txtPrice.SelectionLength = 0;
            this.txtPrice.SelectionStart = 0;
            this.txtPrice.ShortcutsEnabled = true;
            this.txtPrice.Size = new System.Drawing.Size(128, 28);
            this.txtPrice.Style = MetroFramework.MetroColorStyle.Orange;
            this.txtPrice.TabIndex = 9;
            this.txtPrice.UseCustomBackColor = true;
            this.txtPrice.UseCustomForeColor = true;
            this.txtPrice.UseSelectable = true;
            this.txtPrice.UseStyleColors = true;
            this.txtPrice.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtPrice.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtBoxQuantiy
            // 
            this.txtBoxQuantiy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            // 
            // 
            // 
            this.txtBoxQuantiy.CustomButton.Image = null;
            this.txtBoxQuantiy.CustomButton.Location = new System.Drawing.Point(136, 2);
            this.txtBoxQuantiy.CustomButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBoxQuantiy.CustomButton.Name = "";
            this.txtBoxQuantiy.CustomButton.Size = new System.Drawing.Size(31, 28);
            this.txtBoxQuantiy.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBoxQuantiy.CustomButton.TabIndex = 1;
            this.txtBoxQuantiy.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBoxQuantiy.CustomButton.UseSelectable = true;
            this.txtBoxQuantiy.CustomButton.Visible = false;
            this.txtBoxQuantiy.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtBoxQuantiy.Lines = new string[0];
            this.txtBoxQuantiy.Location = new System.Drawing.Point(487, 196);
            this.txtBoxQuantiy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBoxQuantiy.MaxLength = 32767;
            this.txtBoxQuantiy.Name = "txtBoxQuantiy";
            this.txtBoxQuantiy.PasswordChar = '\0';
            this.txtBoxQuantiy.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBoxQuantiy.SelectedText = "";
            this.txtBoxQuantiy.SelectionLength = 0;
            this.txtBoxQuantiy.SelectionStart = 0;
            this.txtBoxQuantiy.ShortcutsEnabled = true;
            this.txtBoxQuantiy.Size = new System.Drawing.Size(128, 28);
            this.txtBoxQuantiy.Style = MetroFramework.MetroColorStyle.Orange;
            this.txtBoxQuantiy.TabIndex = 8;
            this.txtBoxQuantiy.UseCustomBackColor = true;
            this.txtBoxQuantiy.UseCustomForeColor = true;
            this.txtBoxQuantiy.UseSelectable = true;
            this.txtBoxQuantiy.UseStyleColors = true;
            this.txtBoxQuantiy.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBoxQuantiy.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtBoxProductName
            // 
            this.txtBoxProductName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            // 
            // 
            // 
            this.txtBoxProductName.CustomButton.Image = null;
            this.txtBoxProductName.CustomButton.Location = new System.Drawing.Point(136, 2);
            this.txtBoxProductName.CustomButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBoxProductName.CustomButton.Name = "";
            this.txtBoxProductName.CustomButton.Size = new System.Drawing.Size(31, 28);
            this.txtBoxProductName.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBoxProductName.CustomButton.TabIndex = 1;
            this.txtBoxProductName.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBoxProductName.CustomButton.UseSelectable = true;
            this.txtBoxProductName.CustomButton.Visible = false;
            this.txtBoxProductName.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtBoxProductName.Lines = new string[0];
            this.txtBoxProductName.Location = new System.Drawing.Point(487, 128);
            this.txtBoxProductName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBoxProductName.MaxLength = 32767;
            this.txtBoxProductName.Name = "txtBoxProductName";
            this.txtBoxProductName.PasswordChar = '\0';
            this.txtBoxProductName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBoxProductName.SelectedText = "";
            this.txtBoxProductName.SelectionLength = 0;
            this.txtBoxProductName.SelectionStart = 0;
            this.txtBoxProductName.ShortcutsEnabled = true;
            this.txtBoxProductName.Size = new System.Drawing.Size(128, 28);
            this.txtBoxProductName.Style = MetroFramework.MetroColorStyle.Orange;
            this.txtBoxProductName.TabIndex = 7;
            this.txtBoxProductName.UseCustomBackColor = true;
            this.txtBoxProductName.UseCustomForeColor = true;
            this.txtBoxProductName.UseSelectable = true;
            this.txtBoxProductName.UseStyleColors = true;
            this.txtBoxProductName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBoxProductName.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtBoxProductId
            // 
            this.txtBoxProductId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            // 
            // 
            // 
            this.txtBoxProductId.CustomButton.Image = null;
            this.txtBoxProductId.CustomButton.Location = new System.Drawing.Point(136, 2);
            this.txtBoxProductId.CustomButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBoxProductId.CustomButton.Name = "";
            this.txtBoxProductId.CustomButton.Size = new System.Drawing.Size(31, 28);
            this.txtBoxProductId.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBoxProductId.CustomButton.TabIndex = 1;
            this.txtBoxProductId.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBoxProductId.CustomButton.UseSelectable = true;
            this.txtBoxProductId.CustomButton.Visible = false;
            this.txtBoxProductId.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            this.txtBoxProductId.Lines = new string[] {
        "metroTextBox1"};
            this.txtBoxProductId.Location = new System.Drawing.Point(487, 60);
            this.txtBoxProductId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBoxProductId.MaxLength = 32767;
            this.txtBoxProductId.Name = "txtBoxProductId";
            this.txtBoxProductId.PasswordChar = '\0';
            this.txtBoxProductId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBoxProductId.SelectedText = "";
            this.txtBoxProductId.SelectionLength = 0;
            this.txtBoxProductId.SelectionStart = 0;
            this.txtBoxProductId.ShortcutsEnabled = true;
            this.txtBoxProductId.Size = new System.Drawing.Size(128, 28);
            this.txtBoxProductId.Style = MetroFramework.MetroColorStyle.Orange;
            this.txtBoxProductId.TabIndex = 6;
            this.txtBoxProductId.Text = "metroTextBox1";
            this.txtBoxProductId.UseCustomBackColor = true;
            this.txtBoxProductId.UseCustomForeColor = true;
            this.txtBoxProductId.UseSelectable = true;
            this.txtBoxProductId.UseStyleColors = true;
            this.txtBoxProductId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBoxProductId.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // metroLabel4
            // 
            this.metroLabel4.AutoSize = true;
            this.metroLabel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.metroLabel4.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel4.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel4.Location = new System.Drawing.Point(228, 261);
            this.metroLabel4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(125, 25);
            this.metroLabel4.TabIndex = 5;
            this.metroLabel4.Text = "Product Price :";
            this.metroLabel4.UseCustomBackColor = true;
            this.metroLabel4.UseCustomForeColor = true;
            this.metroLabel4.UseStyleColors = true;
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.metroLabel3.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel3.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel3.Location = new System.Drawing.Point(228, 193);
            this.metroLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(94, 25);
            this.metroLabel3.TabIndex = 4;
            this.metroLabel3.Text = "Quantity  :";
            this.metroLabel3.UseCustomBackColor = true;
            this.metroLabel3.UseCustomForeColor = true;
            this.metroLabel3.UseStyleColors = true;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.metroLabel2.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel2.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel2.ForeColor = System.Drawing.Color.Black;
            this.metroLabel2.Location = new System.Drawing.Point(228, 126);
            this.metroLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(135, 25);
            this.metroLabel2.Style = MetroFramework.MetroColorStyle.Orange;
            this.metroLabel2.TabIndex = 3;
            this.metroLabel2.Text = "Product Name :";
            this.metroLabel2.UseCustomBackColor = true;
            this.metroLabel2.UseCustomForeColor = true;
            this.metroLabel2.UseStyleColors = true;
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.Location = new System.Drawing.Point(228, 58);
            this.metroLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(104, 25);
            this.metroLabel1.Style = MetroFramework.MetroColorStyle.Lime;
            this.metroLabel1.TabIndex = 2;
            this.metroLabel1.Text = "Product Id :";
            this.metroLabel1.Theme = MetroFramework.MetroThemeStyle.Dark;
            this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseCustomForeColor = true;
            this.metroLabel1.UseStyleColors = true;
            // 
            // AddInventoryInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 554);
            this.Controls.Add(this.metroPanel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "AddInventoryInfo";
            this.Padding = new System.Windows.Forms.Padding(27, 74, 27, 25);
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "Add Inventory Info";
            this.TransparencyKey = System.Drawing.Color.LavenderBlush;
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroTextBox txtBoxProductId;
        private MetroFramework.Controls.MetroTextBox txtBoxQuantiy;
        private MetroFramework.Controls.MetroTextBox txtBoxProductName;
        private MetroFramework.Controls.MetroDateTime dtpDate;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private MetroFramework.Controls.MetroTextBox txtPrice;
        private MetroFramework.Controls.MetroButton btnSave;
    }
}