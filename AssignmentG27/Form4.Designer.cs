namespace AssignmentG27
{
    partial class Form4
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.reservationBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.searchtextbox = new System.Windows.Forms.TextBox();
            this.searchbtn = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.res_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.res_cusamount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.res_datetime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.res_request = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.res_status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hall_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tab_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sta_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cus_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reservationBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.databaseDataSet2 = new AssignmentG27.databaseDataSet2();
            this.reservationTableAdapter = new AssignmentG27.databaseDataSet2TableAdapters.reservationTableAdapter();
            this.refreshbtn = new System.Windows.Forms.Button();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reservationBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reservationBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SeaGreen;
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1478, 84);
            this.panel1.TabIndex = 20;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::AssignmentG27.Properties.Resources.call_report_icon_3;
            this.pictureBox3.Location = new System.Drawing.Point(378, 6);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(78, 72);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 20;
            this.pictureBox3.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(3, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(401, 69);
            this.label2.TabIndex = 1;
            this.label2.Text = "View Reports ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 46);
            this.label1.TabIndex = 0;
            // 
            // reservationBindingSource
            // 
            this.reservationBindingSource.DataMember = "reservation";
            // 
            // searchtextbox
            // 
            this.searchtextbox.Location = new System.Drawing.Point(330, 100);
            this.searchtextbox.Name = "searchtextbox";
            this.searchtextbox.Size = new System.Drawing.Size(221, 26);
            this.searchtextbox.TabIndex = 24;
            this.searchtextbox.TextChanged += new System.EventHandler(this.searchtextbox_TextChanged);
            // 
            // searchbtn
            // 
            this.searchbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchbtn.Location = new System.Drawing.Point(576, 90);
            this.searchbtn.Name = "searchbtn";
            this.searchbtn.Size = new System.Drawing.Size(217, 47);
            this.searchbtn.TabIndex = 23;
            this.searchbtn.Text = "search";
            this.searchbtn.UseVisualStyleBackColor = true;
            this.searchbtn.Click += new System.EventHandler(this.searchbtn_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.res_id,
            this.res_cusamount,
            this.res_datetime,
            this.res_request,
            this.res_status,
            this.hall_id,
            this.tab_id,
            this.sta_id,
            this.cus_id});
            this.dataGridView1.DataSource = this.reservationBindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(31, 191);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1415, 150);
            this.dataGridView1.TabIndex = 25;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // res_id
            // 
            this.res_id.DataPropertyName = "res_id";
            this.res_id.HeaderText = "res_id";
            this.res_id.MinimumWidth = 8;
            this.res_id.Name = "res_id";
            this.res_id.ReadOnly = true;
            this.res_id.Width = 150;
            // 
            // res_cusamount
            // 
            this.res_cusamount.DataPropertyName = "res_cusamount";
            this.res_cusamount.HeaderText = "res_cusamount";
            this.res_cusamount.MinimumWidth = 8;
            this.res_cusamount.Name = "res_cusamount";
            this.res_cusamount.Width = 150;
            // 
            // res_datetime
            // 
            this.res_datetime.DataPropertyName = "res_datetime";
            this.res_datetime.HeaderText = "res_datetime";
            this.res_datetime.MinimumWidth = 8;
            this.res_datetime.Name = "res_datetime";
            this.res_datetime.Width = 150;
            // 
            // res_request
            // 
            this.res_request.DataPropertyName = "res_request";
            this.res_request.HeaderText = "res_request";
            this.res_request.MinimumWidth = 8;
            this.res_request.Name = "res_request";
            this.res_request.Width = 150;
            // 
            // res_status
            // 
            this.res_status.DataPropertyName = "res_status";
            this.res_status.HeaderText = "res_status";
            this.res_status.MinimumWidth = 8;
            this.res_status.Name = "res_status";
            this.res_status.Width = 150;
            // 
            // hall_id
            // 
            this.hall_id.DataPropertyName = "hall_id";
            this.hall_id.HeaderText = "hall_id";
            this.hall_id.MinimumWidth = 8;
            this.hall_id.Name = "hall_id";
            this.hall_id.Width = 150;
            // 
            // tab_id
            // 
            this.tab_id.DataPropertyName = "tab_id";
            this.tab_id.HeaderText = "tab_id";
            this.tab_id.MinimumWidth = 8;
            this.tab_id.Name = "tab_id";
            this.tab_id.Width = 150;
            // 
            // sta_id
            // 
            this.sta_id.DataPropertyName = "sta_id";
            this.sta_id.HeaderText = "sta_id";
            this.sta_id.MinimumWidth = 8;
            this.sta_id.Name = "sta_id";
            this.sta_id.Width = 150;
            // 
            // cus_id
            // 
            this.cus_id.DataPropertyName = "cus_id";
            this.cus_id.HeaderText = "cus_id";
            this.cus_id.MinimumWidth = 8;
            this.cus_id.Name = "cus_id";
            this.cus_id.Width = 150;
            // 
            // reservationBindingSource1
            // 
            this.reservationBindingSource1.DataMember = "reservation";
            this.reservationBindingSource1.DataSource = this.databaseDataSet2;
            // 
            // databaseDataSet2
            // 
            this.databaseDataSet2.DataSetName = "databaseDataSet2";
            this.databaseDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reservationTableAdapter
            // 
            this.reservationTableAdapter.ClearBeforeFill = true;
            // 
            // refreshbtn
            // 
            this.refreshbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.refreshbtn.Location = new System.Drawing.Point(394, 387);
            this.refreshbtn.Name = "refreshbtn";
            this.refreshbtn.Size = new System.Drawing.Size(126, 41);
            this.refreshbtn.TabIndex = 26;
            this.refreshbtn.Text = "Refresh";
            this.refreshbtn.UseVisualStyleBackColor = true;
            this.refreshbtn.Click += new System.EventHandler(this.refreshbtn_Click);
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(43, 460);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(109, 57);
            this.button1.TabIndex = 27;
            this.button1.Text = "Print";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1478, 701);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.refreshbtn);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.searchtextbox);
            this.Controls.Add(this.searchbtn);
            this.Controls.Add(this.panel1);
            this.Name = "Form4";
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reservationBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reservationBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private databaseDataSet databaseDataSet;
        private System.Windows.Forms.BindingSource reservationBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn residDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rescusamountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn resdatetimeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn resrequestDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn resstatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn hallidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tabidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn staidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cusidDataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox searchtextbox;
        private System.Windows.Forms.Button searchbtn;
        private System.Windows.Forms.DataGridView dataGridView1;
        private databaseDataSet2 databaseDataSet2;
        private System.Windows.Forms.BindingSource reservationBindingSource1;
        private databaseDataSet2TableAdapters.reservationTableAdapter reservationTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn res_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn res_cusamount;
        private System.Windows.Forms.DataGridViewTextBoxColumn res_datetime;
        private System.Windows.Forms.DataGridViewTextBoxColumn res_request;
        private System.Windows.Forms.DataGridViewTextBoxColumn res_status;
        private System.Windows.Forms.DataGridViewTextBoxColumn hall_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn tab_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn sta_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn cus_id;
        private System.Windows.Forms.Button refreshbtn;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Windows.Forms.Button button1;
    }
}