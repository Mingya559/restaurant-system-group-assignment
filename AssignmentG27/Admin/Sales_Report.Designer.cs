namespace AssignmentG27
{
    partial class Sales_Report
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
            this.back_gbx = new System.Windows.Forms.GroupBox();
            this.sr_view_lsv = new System.Windows.Forms.ListView();
            this.label6 = new System.Windows.Forms.Label();
            this.sr_sort_cmb = new System.Windows.Forms.ComboBox();
            this.fb_search_icon = new System.Windows.Forms.PictureBox();
            this.sr_search_txt = new System.Windows.Forms.TextBox();
            this.back_gbx1 = new System.Windows.Forms.GroupBox();
            this.admin_lbl = new System.Windows.Forms.Label();
            this.sr_lbl = new System.Windows.Forms.Label();
            this.logout_lbl = new System.Windows.Forms.Label();
            this.p_lbl = new System.Windows.Forms.Label();
            this.um_lbl = new System.Windows.Forms.Label();
            this.cf_lbl = new System.Windows.Forms.Label();
            this.back_gbx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fb_search_icon)).BeginInit();
            this.back_gbx1.SuspendLayout();
            this.SuspendLayout();
            // 
            // back_gbx
            // 
            this.back_gbx.BackColor = System.Drawing.Color.Lavender;
            this.back_gbx.Controls.Add(this.sr_view_lsv);
            this.back_gbx.Controls.Add(this.label6);
            this.back_gbx.Controls.Add(this.sr_sort_cmb);
            this.back_gbx.Controls.Add(this.fb_search_icon);
            this.back_gbx.Controls.Add(this.sr_search_txt);
            this.back_gbx.Location = new System.Drawing.Point(120, 6);
            this.back_gbx.Name = "back_gbx";
            this.back_gbx.Size = new System.Drawing.Size(668, 439);
            this.back_gbx.TabIndex = 16;
            this.back_gbx.TabStop = false;
            // 
            // sr_view_lsv
            // 
            this.sr_view_lsv.HideSelection = false;
            this.sr_view_lsv.Location = new System.Drawing.Point(6, 47);
            this.sr_view_lsv.Name = "sr_view_lsv";
            this.sr_view_lsv.Size = new System.Drawing.Size(656, 386);
            this.sr_view_lsv.TabIndex = 22;
            this.sr_view_lsv.UseCompatibleStateImageBehavior = false;
            this.sr_view_lsv.SelectedIndexChanged += new System.EventHandler(this.fb_view_lsv_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(14, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 16);
            this.label6.TabIndex = 20;
            this.label6.Text = "Sort By:";
            // 
            // sr_sort_cmb
            // 
            this.sr_sort_cmb.FormattingEnabled = true;
            this.sr_sort_cmb.Items.AddRange(new object[] {
            "Id (High to Low)",
            "Id (Low to High)",
            "Rating (High to Low)",
            "Rating (Low to High)"});
            this.sr_sort_cmb.Location = new System.Drawing.Point(73, 12);
            this.sr_sort_cmb.Name = "sr_sort_cmb";
            this.sr_sort_cmb.Size = new System.Drawing.Size(96, 24);
            this.sr_sort_cmb.TabIndex = 21;
            this.sr_sort_cmb.SelectedIndexChanged += new System.EventHandler(this.sr_sort_cmb_SelectedIndexChanged);
            // 
            // fb_search_icon
            // 
            this.fb_search_icon.Image = global::AssignmentG27.Properties.Resources.search;
            this.fb_search_icon.Location = new System.Drawing.Point(599, 14);
            this.fb_search_icon.Name = "fb_search_icon";
            this.fb_search_icon.Size = new System.Drawing.Size(29, 27);
            this.fb_search_icon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.fb_search_icon.TabIndex = 19;
            this.fb_search_icon.TabStop = false;
            // 
            // sr_search_txt
            // 
            this.sr_search_txt.AutoCompleteCustomSource.AddRange(new string[] {
            "Enter user name to search ..."});
            this.sr_search_txt.Location = new System.Drawing.Point(396, 14);
            this.sr_search_txt.Name = "sr_search_txt";
            this.sr_search_txt.Size = new System.Drawing.Size(197, 22);
            this.sr_search_txt.TabIndex = 18;
            this.sr_search_txt.Text = "Enter user name to search ...";
            this.sr_search_txt.TextChanged += new System.EventHandler(this.sr_search_txt_TextChanged);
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
            this.back_gbx1.TabIndex = 10;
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
            this.sr_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sr_lbl.ForeColor = System.Drawing.Color.GhostWhite;
            this.sr_lbl.Location = new System.Drawing.Point(6, 115);
            this.sr_lbl.Name = "sr_lbl";
            this.sr_lbl.Size = new System.Drawing.Size(54, 32);
            this.sr_lbl.TabIndex = 1;
            this.sr_lbl.Text = "Sales \r\nReport";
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
            // 
            // um_lbl
            // 
            this.um_lbl.AutoSize = true;
            this.um_lbl.BackColor = System.Drawing.Color.BlueViolet;
            this.um_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.um_lbl.ForeColor = System.Drawing.Color.GhostWhite;
            this.um_lbl.Location = new System.Drawing.Point(6, 67);
            this.um_lbl.Name = "um_lbl";
            this.um_lbl.Size = new System.Drawing.Size(96, 32);
            this.um_lbl.TabIndex = 0;
            this.um_lbl.Text = "User \r\nManagement";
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
            // 
            // Sales_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(798, 449);
            this.Controls.Add(this.back_gbx1);
            this.Controls.Add(this.back_gbx);
            this.Name = "Sales_Report";
            this.Text = "Sales_Report";
            this.Load += new System.EventHandler(this.Form7_Load);
            this.back_gbx.ResumeLayout(false);
            this.back_gbx.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fb_search_icon)).EndInit();
            this.back_gbx1.ResumeLayout(false);
            this.back_gbx1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox back_gbx;
        private System.Windows.Forms.GroupBox back_gbx1;
        private System.Windows.Forms.Label admin_lbl;
        private System.Windows.Forms.Label sr_lbl;
        private System.Windows.Forms.Label logout_lbl;
        private System.Windows.Forms.Label p_lbl;
        private System.Windows.Forms.Label um_lbl;
        private System.Windows.Forms.Label cf_lbl;
        private System.Windows.Forms.ListView sr_view_lsv;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox sr_sort_cmb;
        private System.Windows.Forms.PictureBox fb_search_icon;
        private System.Windows.Forms.TextBox sr_search_txt;
    }
}