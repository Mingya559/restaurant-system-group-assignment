using System;

namespace AssignmentG27
{
    partial class OrdersForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.OrdersGridView = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.CmbStatus = new System.Windows.Forms.ComboBox();
            this.BtnUpdateStatus = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.OrdersGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(217, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(244, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "📦 Orders Management";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OrdersGridView
            // 
            this.OrdersGridView.ReadOnly = true;
            this.OrdersGridView.BackgroundColor = System.Drawing.Color.White;
            this.OrdersGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.OrdersGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.OrdersGridView.Location = new System.Drawing.Point(25, 70);
            this.OrdersGridView.Name = "OrdersGridView";
            this.OrdersGridView.Size = new System.Drawing.Size(650, 250);
            this.OrdersGridView.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 340);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 19);
            this.label2.TabIndex = 2;
            this.label2.Text = "Update Order Status:";
            // 
            // CmbStatus
            // 
            this.CmbStatus.BackColor = System.Drawing.Color.LightBlue;
            this.CmbStatus.FormattingEnabled = true;
            this.CmbStatus.Items.AddRange(new object[] {
            "Pending",
            "In Progress",
            "Completed"});
            this.CmbStatus.Location = new System.Drawing.Point(220, 340);
            this.CmbStatus.Name = "CmbStatus";
            this.CmbStatus.Size = new System.Drawing.Size(200, 21);
            this.CmbStatus.TabIndex = 3;
            // 
            // BtnUpdateStatus
            // 
            this.BtnUpdateStatus.BackColor = System.Drawing.Color.LightBlue;
            this.BtnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnUpdateStatus.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnUpdateStatus.Location = new System.Drawing.Point(220, 390);
            this.BtnUpdateStatus.Name = "BtnUpdateStatus";
            this.BtnUpdateStatus.Size = new System.Drawing.Size(200, 50);
            this.BtnUpdateStatus.TabIndex = 4;
            this.BtnUpdateStatus.Text = "Update Status";
            this.BtnUpdateStatus.UseVisualStyleBackColor = false;
            this.BtnUpdateStatus.Click += new System.EventHandler(this.BtnUpdateStatus_Click);
            // 
            // OrdersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(684, 461);
            this.Controls.Add(this.BtnUpdateStatus);
            this.Controls.Add(this.CmbStatus);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.OrdersGridView);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "OrdersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Orders Management";
            this.Load += new System.EventHandler(this.OrdersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.OrdersGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView OrdersGridView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CmbStatus;
        private System.Windows.Forms.Button BtnUpdateStatus;
    }
}