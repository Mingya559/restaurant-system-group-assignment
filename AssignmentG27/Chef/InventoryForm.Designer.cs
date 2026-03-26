using System;
using System.Windows.Forms;

namespace AssignmentG27
{
    partial class InventoryForm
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
        /// Required method for Designer support - do not modify the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.TxtIngredientId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.TxtInventoryName = new System.Windows.Forms.TextBox();
            this.labelCategory = new System.Windows.Forms.Label();
            this.CmbCategory = new System.Windows.Forms.ComboBox();
            this.labelQuantity = new System.Windows.Forms.Label();
            this.NumQuantity = new System.Windows.Forms.NumericUpDown();
            this.labelPrice = new System.Windows.Forms.Label();
            this.NumPrice = new System.Windows.Forms.NumericUpDown();
            this.labelStatus = new System.Windows.Forms.Label();
            this.CmbStatus = new System.Windows.Forms.ComboBox();
            this.labelStaff = new System.Windows.Forms.Label();
            this.TxtStaffId = new System.Windows.Forms.TextBox();
            this.BtnUploadImage = new System.Windows.Forms.Button();
            this.labelImagePath = new System.Windows.Forms.Label();
            this.BtnAdd = new System.Windows.Forms.Button();
            this.BtnEdit = new System.Windows.Forms.Button();
            this.BtnDelete = new System.Windows.Forms.Button();
            this.BtnSearch = new System.Windows.Forms.Button();
            this.InventoryGridView = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventoryGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.TxtIngredientId);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.labelName);
            this.panel1.Controls.Add(this.TxtInventoryName);
            this.panel1.Controls.Add(this.labelCategory);
            this.panel1.Controls.Add(this.CmbCategory);
            this.panel1.Controls.Add(this.labelQuantity);
            this.panel1.Controls.Add(this.NumQuantity);
            this.panel1.Controls.Add(this.labelPrice);
            this.panel1.Controls.Add(this.NumPrice);
            this.panel1.Controls.Add(this.labelStatus);
            this.panel1.Controls.Add(this.CmbStatus);
            this.panel1.Controls.Add(this.labelStaff);
            this.panel1.Controls.Add(this.TxtStaffId);
            this.panel1.Controls.Add(this.BtnUploadImage);
            this.panel1.Controls.Add(this.labelImagePath);
            this.panel1.Controls.Add(this.BtnAdd);
            this.panel1.Controls.Add(this.BtnEdit);
            this.panel1.Controls.Add(this.BtnDelete);
            this.panel1.Controls.Add(this.BtnSearch);
            this.panel1.Controls.Add(this.InventoryGridView);
            this.panel1.Location = new System.Drawing.Point(43, 21);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(942, 579);
            this.panel1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(30, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 29);
            this.label2.TabIndex = 20;
            this.label2.Text = "Inventory Id:";
            // 
            // TxtIngredientId
            // 
            this.TxtIngredientId.Location = new System.Drawing.Point(30, 108);
            this.TxtIngredientId.Name = "TxtIngredientId";
            this.TxtIngredientId.Size = new System.Drawing.Size(200, 26);
            this.TxtIngredientId.TabIndex = 21;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(303, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(300, 51);
            this.label1.TabIndex = 0;
            this.label1.Text = "📦 Inventory Management";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.labelName.Location = new System.Drawing.Point(30, 132);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(199, 29);
            this.labelName.TabIndex = 1;
            this.labelName.Text = "Inventory Name:";
            // 
            // TxtInventoryName
            // 
            this.TxtInventoryName.Location = new System.Drawing.Point(30, 164);
            this.TxtInventoryName.Name = "TxtInventoryName";
            this.TxtInventoryName.Size = new System.Drawing.Size(200, 26);
            this.TxtInventoryName.TabIndex = 2;
            // 
            // labelCategory
            // 
            this.labelCategory.AutoSize = true;
            this.labelCategory.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.labelCategory.Location = new System.Drawing.Point(30, 188);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Size = new System.Drawing.Size(123, 29);
            this.labelCategory.TabIndex = 3;
            this.labelCategory.Text = "Category:";
            // 
            // CmbCategory
            // 
            this.CmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbCategory.Items.AddRange(new object[] {
            "Dairy",
            "Spices",
            "Vegetables",
            "Meat",
            "Beverages"});
            this.CmbCategory.Location = new System.Drawing.Point(30, 219);
            this.CmbCategory.Name = "CmbCategory";
            this.CmbCategory.Size = new System.Drawing.Size(200, 28);
            this.CmbCategory.TabIndex = 4;
            // 
            // labelQuantity
            // 
            this.labelQuantity.AutoSize = true;
            this.labelQuantity.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.labelQuantity.Location = new System.Drawing.Point(30, 247);
            this.labelQuantity.Name = "labelQuantity";
            this.labelQuantity.Size = new System.Drawing.Size(117, 29);
            this.labelQuantity.TabIndex = 5;
            this.labelQuantity.Text = "Quantity:";
            // 
            // NumQuantity
            // 
            this.NumQuantity.Location = new System.Drawing.Point(30, 280);
            this.NumQuantity.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.NumQuantity.Name = "NumQuantity";
            this.NumQuantity.Size = new System.Drawing.Size(200, 26);
            this.NumQuantity.TabIndex = 6;
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.labelPrice.Location = new System.Drawing.Point(30, 307);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(78, 29);
            this.labelPrice.TabIndex = 7;
            this.labelPrice.Text = "Price:";
            // 
            // NumPrice
            // 
            this.NumPrice.DecimalPlaces = 2;
            this.NumPrice.Location = new System.Drawing.Point(30, 341);
            this.NumPrice.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.NumPrice.Name = "NumPrice";
            this.NumPrice.Size = new System.Drawing.Size(200, 26);
            this.NumPrice.TabIndex = 8;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.labelStatus.Location = new System.Drawing.Point(27, 369);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(93, 29);
            this.labelStatus.TabIndex = 9;
            this.labelStatus.Text = "Status:";
            // 
            // CmbStatus
            // 
            this.CmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbStatus.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "Out of Stock"});
            this.CmbStatus.Location = new System.Drawing.Point(30, 402);
            this.CmbStatus.Name = "CmbStatus";
            this.CmbStatus.Size = new System.Drawing.Size(200, 28);
            this.CmbStatus.TabIndex = 10;
            // 
            // labelStaff
            // 
            this.labelStaff.AutoSize = true;
            this.labelStaff.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.labelStaff.Location = new System.Drawing.Point(25, 434);
            this.labelStaff.Name = "labelStaff";
            this.labelStaff.Size = new System.Drawing.Size(102, 29);
            this.labelStaff.TabIndex = 11;
            this.labelStaff.Text = "Staff Id:";
            // 
            // TxtStaffId
            // 
            this.TxtStaffId.Location = new System.Drawing.Point(30, 469);
            this.TxtStaffId.Name = "TxtStaffId";
            this.TxtStaffId.Size = new System.Drawing.Size(200, 26);
            this.TxtStaffId.TabIndex = 12;
            // 
            // BtnUploadImage
            // 
            this.BtnUploadImage.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold);
            this.BtnUploadImage.Location = new System.Drawing.Point(29, 496);
            this.BtnUploadImage.Name = "BtnUploadImage";
            this.BtnUploadImage.Size = new System.Drawing.Size(117, 36);
            this.BtnUploadImage.TabIndex = 13;
            this.BtnUploadImage.Text = "Upload Image";
            this.BtnUploadImage.UseVisualStyleBackColor = true;
            this.BtnUploadImage.Click += new System.EventHandler(this.BtnUploadImage_Click);
            // 
            // labelImagePath
            // 
            this.labelImagePath.AutoSize = true;
            this.labelImagePath.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.labelImagePath.Location = new System.Drawing.Point(30, 535);
            this.labelImagePath.Name = "labelImagePath";
            this.labelImagePath.Size = new System.Drawing.Size(236, 29);
            this.labelImagePath.TabIndex = 14;
            this.labelImagePath.Text = "No image uploaded";
            // 
            // BtnAdd
            // 
            this.BtnAdd.BackColor = System.Drawing.Color.SeaGreen;
            this.BtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAdd.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.BtnAdd.ForeColor = System.Drawing.Color.White;
            this.BtnAdd.Location = new System.Drawing.Point(382, 501);
            this.BtnAdd.Name = "BtnAdd";
            this.BtnAdd.Size = new System.Drawing.Size(90, 50);
            this.BtnAdd.TabIndex = 15;
            this.BtnAdd.Text = "Add";
            this.BtnAdd.UseVisualStyleBackColor = false;
            this.BtnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // BtnEdit
            // 
            this.BtnEdit.BackColor = System.Drawing.Color.RoyalBlue;
            this.BtnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEdit.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.BtnEdit.ForeColor = System.Drawing.Color.White;
            this.BtnEdit.Location = new System.Drawing.Point(497, 501);
            this.BtnEdit.Name = "BtnEdit";
            this.BtnEdit.Size = new System.Drawing.Size(90, 50);
            this.BtnEdit.TabIndex = 16;
            this.BtnEdit.Text = "Edit";
            this.BtnEdit.UseVisualStyleBackColor = false;
            this.BtnEdit.Click += new System.EventHandler(this.BtnEdit_Click);
            // 
            // BtnDelete
            // 
            this.BtnDelete.BackColor = System.Drawing.Color.IndianRed;
            this.BtnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDelete.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.BtnDelete.ForeColor = System.Drawing.Color.White;
            this.BtnDelete.Location = new System.Drawing.Point(618, 501);
            this.BtnDelete.Name = "BtnDelete";
            this.BtnDelete.Size = new System.Drawing.Size(90, 50);
            this.BtnDelete.TabIndex = 17;
            this.BtnDelete.Text = "Delete";
            this.BtnDelete.UseVisualStyleBackColor = false;
            this.BtnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // BtnSearch
            // 
            this.BtnSearch.BackColor = System.Drawing.Color.DarkOrange;
            this.BtnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSearch.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.BtnSearch.ForeColor = System.Drawing.Color.White;
            this.BtnSearch.Location = new System.Drawing.Point(744, 499);
            this.BtnSearch.Name = "BtnSearch";
            this.BtnSearch.Size = new System.Drawing.Size(90, 50);
            this.BtnSearch.TabIndex = 18;
            this.BtnSearch.Text = "Search";
            this.BtnSearch.UseVisualStyleBackColor = false;
            this.BtnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // InventoryGridView
            // 
            this.InventoryGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.InventoryGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.InventoryGridView.Location = new System.Drawing.Point(317, 93);
            this.InventoryGridView.Name = "InventoryGridView";
            this.InventoryGridView.ReadOnly = true;
            this.InventoryGridView.RowHeadersWidth = 62;
            this.InventoryGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.InventoryGridView.Size = new System.Drawing.Size(586, 372);
            this.InventoryGridView.TabIndex = 19;
            // 
            // InventoryForm
            // 
            this.ClientSize = new System.Drawing.Size(1033, 629);
            this.Controls.Add(this.panel1);
            this.Name = "InventoryForm";
            this.Text = "Inventory Management";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventoryGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox TxtInventoryName;
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.ComboBox CmbCategory;
        private System.Windows.Forms.Label labelQuantity;
        private System.Windows.Forms.NumericUpDown NumQuantity;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.NumericUpDown NumPrice;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox CmbStatus;
        private System.Windows.Forms.Label labelStaff;
        private System.Windows.Forms.TextBox TxtStaffId;
        private System.Windows.Forms.Button BtnUploadImage;
        private System.Windows.Forms.Label labelImagePath;
        private System.Windows.Forms.Button BtnAdd;
        private System.Windows.Forms.Button BtnEdit;
        private System.Windows.Forms.Button BtnDelete;
        private System.Windows.Forms.Button BtnSearch;
        private System.Windows.Forms.DataGridView InventoryGridView;
        private Label label2;
        private TextBox TxtIngredientId;
    }
}
