namespace AssignmentG27
{
    partial class User_Management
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(User_Management));
            this.um_edit_btn = new System.Windows.Forms.Button();
            this.back_gbx = new System.Windows.Forms.GroupBox();
            this.um_view_lsv = new System.Windows.Forms.ListView();
            this.um_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.um_username = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.um_acctype = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label6 = new System.Windows.Forms.Label();
            this.um_sort_cmb = new System.Windows.Forms.ComboBox();
            this.um_add_btn = new System.Windows.Forms.Button();
            this.um_search_icon = new System.Windows.Forms.PictureBox();
            this.um_search_txt = new System.Windows.Forms.TextBox();
            this.um_acctype_cmb = new System.Windows.Forms.ComboBox();
            this.back_gbx1 = new System.Windows.Forms.GroupBox();
            this.admin_lbl = new System.Windows.Forms.Label();
            this.sr_lbl = new System.Windows.Forms.Label();
            this.logout_lbl = new System.Windows.Forms.Label();
            this.p_lbl = new System.Windows.Forms.Label();
            this.um_lbl = new System.Windows.Forms.Label();
            this.cf_lbl = new System.Windows.Forms.Label();
            this.back_gbx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.um_search_icon)).BeginInit();
            this.back_gbx1.SuspendLayout();
            this.SuspendLayout();
            // 
            // um_edit_btn
            // 
            this.um_edit_btn.BackColor = System.Drawing.Color.GhostWhite;
            this.um_edit_btn.ForeColor = System.Drawing.Color.Black;
            this.um_edit_btn.Location = new System.Drawing.Point(573, 410);
            this.um_edit_btn.Name = "um_edit_btn";
            this.um_edit_btn.Size = new System.Drawing.Size(75, 23);
            this.um_edit_btn.TabIndex = 7;
            this.um_edit_btn.Text = "Edit";
            this.um_edit_btn.UseVisualStyleBackColor = false;
            // 
            // back_gbx
            // 
            this.back_gbx.BackColor = System.Drawing.Color.Lavender;
            this.back_gbx.Controls.Add(this.um_view_lsv);
            this.back_gbx.Controls.Add(this.label6);
            this.back_gbx.Controls.Add(this.um_sort_cmb);
            this.back_gbx.Controls.Add(this.um_add_btn);
            this.back_gbx.Controls.Add(this.um_search_icon);
            this.back_gbx.Controls.Add(this.um_search_txt);
            this.back_gbx.Controls.Add(this.um_acctype_cmb);
            this.back_gbx.Controls.Add(this.um_edit_btn);
            this.back_gbx.Location = new System.Drawing.Point(120, 6);
            this.back_gbx.Name = "back_gbx";
            this.back_gbx.Size = new System.Drawing.Size(674, 439);
            this.back_gbx.TabIndex = 8;
            this.back_gbx.TabStop = false;
            // 
            // um_view_lsv
            // 
            this.um_view_lsv.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.um_id,
            this.um_username,
            this.um_acctype});
            this.um_view_lsv.FullRowSelect = true;
            this.um_view_lsv.HideSelection = false;
            this.um_view_lsv.Location = new System.Drawing.Point(7, 50);
            this.um_view_lsv.Name = "um_view_lsv";
            this.um_view_lsv.Size = new System.Drawing.Size(661, 344);
            this.um_view_lsv.TabIndex = 15;
            this.um_view_lsv.UseCompatibleStateImageBehavior = false;
            this.um_view_lsv.View = System.Windows.Forms.View.List;
            this.um_view_lsv.SelectedIndexChanged += new System.EventHandler(this.um_view_lsv_SelectedIndexChanged);
            // 
            // um_id
            // 
            this.um_id.Tag = "Id";
            // 
            // um_username
            // 
            this.um_username.Tag = "User Name";
            // 
            // um_acctype
            // 
            this.um_acctype.Tag = "Account Type";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Lavender;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(245, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 16);
            this.label6.TabIndex = 7;
            this.label6.Text = "Sort By:";
            // 
            // um_sort_cmb
            // 
            this.um_sort_cmb.BackColor = System.Drawing.Color.GhostWhite;
            this.um_sort_cmb.FormattingEnabled = true;
            this.um_sort_cmb.Items.AddRange(new object[] {
            "Id (Low to High)",
            "Id (High to Low)",
            "Name (A to Z)",
            "Name (Z to A)"});
            this.um_sort_cmb.Location = new System.Drawing.Point(304, 17);
            this.um_sort_cmb.Name = "um_sort_cmb";
            this.um_sort_cmb.Size = new System.Drawing.Size(96, 24);
            this.um_sort_cmb.TabIndex = 14;
            this.um_sort_cmb.SelectedIndexChanged += new System.EventHandler(this.um_sort_cmb_SelectedIndexChanged);
            // 
            // um_add_btn
            // 
            this.um_add_btn.BackColor = System.Drawing.Color.GhostWhite;
            this.um_add_btn.ForeColor = System.Drawing.Color.Black;
            this.um_add_btn.Location = new System.Drawing.Point(492, 410);
            this.um_add_btn.Name = "um_add_btn";
            this.um_add_btn.Size = new System.Drawing.Size(75, 23);
            this.um_add_btn.TabIndex = 13;
            this.um_add_btn.Text = "Add";
            this.um_add_btn.UseVisualStyleBackColor = false;
            // 
            // um_search_icon
            // 
            this.um_search_icon.BackColor = System.Drawing.Color.Lavender;
            this.um_search_icon.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("um_search_icon.BackgroundImage")));
            this.um_search_icon.Image = ((System.Drawing.Image)(resources.GetObject("um_search_icon.Image")));
            this.um_search_icon.Location = new System.Drawing.Point(620, 12);
            this.um_search_icon.Name = "um_search_icon";
            this.um_search_icon.Size = new System.Drawing.Size(28, 29);
            this.um_search_icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.um_search_icon.TabIndex = 11;
            this.um_search_icon.TabStop = false;
            // 
            // um_search_txt
            // 
            this.um_search_txt.AutoCompleteCustomSource.AddRange(new string[] {
            "Enter user name to search ..."});
            this.um_search_txt.BackColor = System.Drawing.Color.GhostWhite;
            this.um_search_txt.Location = new System.Drawing.Point(417, 17);
            this.um_search_txt.Name = "um_search_txt";
            this.um_search_txt.Size = new System.Drawing.Size(197, 22);
            this.um_search_txt.TabIndex = 10;
            this.um_search_txt.TextChanged += new System.EventHandler(this.um_search_txt_TextChanged);
            // 
            // um_acctype_cmb
            // 
            this.um_acctype_cmb.BackColor = System.Drawing.Color.GhostWhite;
            this.um_acctype_cmb.FormattingEnabled = true;
            this.um_acctype_cmb.Items.AddRange(new object[] {
            "Manager",
            "Chef",
            "Reservation Coordinator",
            "Customer"});
            this.um_acctype_cmb.Location = new System.Drawing.Point(7, 17);
            this.um_acctype_cmb.Name = "um_acctype_cmb";
            this.um_acctype_cmb.Size = new System.Drawing.Size(230, 24);
            this.um_acctype_cmb.TabIndex = 8;
            this.um_acctype_cmb.SelectedIndexChanged += new System.EventHandler(this.um_acctype_cmb_SelectedIndexChanged);
            // 
            // back_gbx1
            // 
            this.back_gbx1.BackColor = System.Drawing.Color.BlueViolet;
            this.back_gbx1.Controls.Add(this.admin_lbl);
            this.back_gbx1.Controls.Add(this.sr_lbl);
            this.back_gbx1.Controls.Add(this.logout_lbl);
            this.back_gbx1.Controls.Add(this.p_lbl);
            this.back_gbx1.Controls.Add(this.um_lbl);
            this.back_gbx1.Controls.Add(this.cf_lbl);
            this.back_gbx1.Location = new System.Drawing.Point(4, 6);
            this.back_gbx1.Name = "back_gbx1";
            this.back_gbx1.Size = new System.Drawing.Size(110, 439);
            this.back_gbx1.TabIndex = 16;
            this.back_gbx1.TabStop = false;
            // 
            // admin_lbl
            // 
            this.admin_lbl.AutoSize = true;
            this.admin_lbl.BackColor = System.Drawing.Color.GhostWhite;
            this.admin_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.admin_lbl.ForeColor = System.Drawing.Color.BlueViolet;
            this.admin_lbl.Location = new System.Drawing.Point(8, 12);
            this.admin_lbl.Name = "admin_lbl";
            this.admin_lbl.Size = new System.Drawing.Size(86, 29);
            this.admin_lbl.TabIndex = 5;
            this.admin_lbl.Text = "Admin";
            // 
            // sr_lbl
            // 
            this.sr_lbl.AutoSize = true;
            this.sr_lbl.BackColor = System.Drawing.Color.BlueViolet;
            this.sr_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sr_lbl.ForeColor = System.Drawing.Color.GhostWhite;
            this.sr_lbl.Location = new System.Drawing.Point(6, 115);
            this.sr_lbl.Name = "sr_lbl";
            this.sr_lbl.Size = new System.Drawing.Size(54, 32);
            this.sr_lbl.TabIndex = 1;
            this.sr_lbl.Text = "Sales \r\nReport";
            this.sr_lbl.Click += new System.EventHandler(this.sr_lbl_Click);
            // 
            // logout_lbl
            // 
            this.logout_lbl.AutoSize = true;
            this.logout_lbl.BackColor = System.Drawing.Color.BlueViolet;
            this.logout_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logout_lbl.ForeColor = System.Drawing.Color.GhostWhite;
            this.logout_lbl.Location = new System.Drawing.Point(6, 406);
            this.logout_lbl.Name = "logout_lbl";
            this.logout_lbl.Size = new System.Drawing.Size(54, 16);
            this.logout_lbl.TabIndex = 4;
            this.logout_lbl.Text = "Logout";
            this.logout_lbl.Click += new System.EventHandler(this.logout_lbl_Click);
            // 
            // p_lbl
            // 
            this.p_lbl.AutoSize = true;
            this.p_lbl.BackColor = System.Drawing.Color.BlueViolet;
            this.p_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_lbl.ForeColor = System.Drawing.Color.GhostWhite;
            this.p_lbl.Location = new System.Drawing.Point(6, 225);
            this.p_lbl.Name = "p_lbl";
            this.p_lbl.Size = new System.Drawing.Size(52, 16);
            this.p_lbl.TabIndex = 3;
            this.p_lbl.Text = "Profile";
            this.p_lbl.Click += new System.EventHandler(this.p_lbl_Click);
            // 
            // um_lbl
            // 
            this.um_lbl.AutoSize = true;
            this.um_lbl.BackColor = System.Drawing.Color.BlueViolet;
            this.um_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.um_lbl.ForeColor = System.Drawing.Color.GhostWhite;
            this.um_lbl.Location = new System.Drawing.Point(6, 67);
            this.um_lbl.Name = "um_lbl";
            this.um_lbl.Size = new System.Drawing.Size(96, 32);
            this.um_lbl.TabIndex = 0;
            this.um_lbl.Text = "User \r\nManagement";
            this.um_lbl.Click += new System.EventHandler(this.um_lbl_Click);
            // 
            // cf_lbl
            // 
            this.cf_lbl.AutoSize = true;
            this.cf_lbl.BackColor = System.Drawing.Color.BlueViolet;
            this.cf_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cf_lbl.ForeColor = System.Drawing.Color.GhostWhite;
            this.cf_lbl.Location = new System.Drawing.Point(6, 170);
            this.cf_lbl.Name = "cf_lbl";
            this.cf_lbl.Size = new System.Drawing.Size(77, 32);
            this.cf_lbl.TabIndex = 2;
            this.cf_lbl.Text = "Customer \r\nFeedback";
            this.cf_lbl.Click += new System.EventHandler(this.cf_lbl_Click);
            // 
            // User_Management
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.back_gbx1);
            this.Controls.Add(this.back_gbx);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "User_Management";
            this.Text = "User_Management";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.back_gbx.ResumeLayout(false);
            this.back_gbx.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.um_search_icon)).EndInit();
            this.back_gbx1.ResumeLayout(false);
            this.back_gbx1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button um_edit_btn;
        private System.Windows.Forms.GroupBox back_gbx;
        private System.Windows.Forms.ComboBox um_acctype_cmb;
        private System.Windows.Forms.PictureBox um_search_icon;
        private System.Windows.Forms.TextBox um_search_txt;
        private System.Windows.Forms.Button um_add_btn;
        private System.Windows.Forms.ComboBox um_sort_cmb;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ListView um_view_lsv;
        private System.Windows.Forms.GroupBox back_gbx1;
        private System.Windows.Forms.Label admin_lbl;
        private System.Windows.Forms.Label sr_lbl;
        private System.Windows.Forms.Label logout_lbl;
        private System.Windows.Forms.Label p_lbl;
        private System.Windows.Forms.Label um_lbl;
        private System.Windows.Forms.Label cf_lbl;
        private System.Windows.Forms.ColumnHeader um_id;
        private System.Windows.Forms.ColumnHeader um_username;
        private System.Windows.Forms.ColumnHeader um_acctype;
    }
}