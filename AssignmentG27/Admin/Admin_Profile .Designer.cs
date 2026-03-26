namespace AssignmentG27
{
    partial class Admin_Profile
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
            this.p_update_btn = new System.Windows.Forms.Button();
            this.back_gbx = new System.Windows.Forms.GroupBox();
            this.p_theme_cmb = new System.Windows.Forms.ComboBox();
            this.label = new System.Windows.Forms.Label();
            this.p_cancel_btn = new System.Windows.Forms.Button();
            this.p_email_txt = new System.Windows.Forms.TextBox();
            this.p_password_txt = new System.Windows.Forms.TextBox();
            this.p_contact_txt = new System.Windows.Forms.TextBox();
            this.p_name_txt = new System.Windows.Forms.TextBox();
            this.p_username_txt = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.back_gbx1 = new System.Windows.Forms.GroupBox();
            this.admin_lbl = new System.Windows.Forms.Label();
            this.sr_lbl = new System.Windows.Forms.Label();
            this.logout_lbl = new System.Windows.Forms.Label();
            this.p_lbl = new System.Windows.Forms.Label();
            this.um_lbl = new System.Windows.Forms.Label();
            this.cf_lbl = new System.Windows.Forms.Label();
            this.back_gbx.SuspendLayout();
            this.back_gbx1.SuspendLayout();
            this.SuspendLayout();
            // 
            // p_update_btn
            // 
            this.p_update_btn.Location = new System.Drawing.Point(573, 410);
            this.p_update_btn.Name = "p_update_btn";
            this.p_update_btn.Size = new System.Drawing.Size(75, 23);
            this.p_update_btn.TabIndex = 7;
            this.p_update_btn.Text = "Update";
            this.p_update_btn.UseVisualStyleBackColor = true;
            this.p_update_btn.Click += new System.EventHandler(this.p_update_btn_Click);
            // 
            // back_gbx
            // 
            this.back_gbx.BackColor = System.Drawing.Color.Lavender;
            this.back_gbx.Controls.Add(this.p_theme_cmb);
            this.back_gbx.Controls.Add(this.label);
            this.back_gbx.Controls.Add(this.p_cancel_btn);
            this.back_gbx.Controls.Add(this.p_email_txt);
            this.back_gbx.Controls.Add(this.p_password_txt);
            this.back_gbx.Controls.Add(this.p_contact_txt);
            this.back_gbx.Controls.Add(this.p_name_txt);
            this.back_gbx.Controls.Add(this.p_username_txt);
            this.back_gbx.Controls.Add(this.label12);
            this.back_gbx.Controls.Add(this.label11);
            this.back_gbx.Controls.Add(this.label10);
            this.back_gbx.Controls.Add(this.label9);
            this.back_gbx.Controls.Add(this.label6);
            this.back_gbx.Controls.Add(this.p_update_btn);
            this.back_gbx.Location = new System.Drawing.Point(120, 6);
            this.back_gbx.Name = "back_gbx";
            this.back_gbx.Size = new System.Drawing.Size(668, 439);
            this.back_gbx.TabIndex = 12;
            this.back_gbx.TabStop = false;
            // 
            // p_theme_cmb
            // 
            this.p_theme_cmb.FormattingEnabled = true;
            this.p_theme_cmb.Items.AddRange(new object[] {
            "Standard",
            "Retro Beige & Blue",
            "Blue Violet"});
            this.p_theme_cmb.Location = new System.Drawing.Point(446, 72);
            this.p_theme_cmb.Name = "p_theme_cmb";
            this.p_theme_cmb.Size = new System.Drawing.Size(142, 24);
            this.p_theme_cmb.TabIndex = 30;
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(443, 43);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(50, 16);
            this.label.TabIndex = 29;
            this.label.Text = "Theme";
            // 
            // p_cancel_btn
            // 
            this.p_cancel_btn.Location = new System.Drawing.Point(492, 410);
            this.p_cancel_btn.Name = "p_cancel_btn";
            this.p_cancel_btn.Size = new System.Drawing.Size(75, 23);
            this.p_cancel_btn.TabIndex = 26;
            this.p_cancel_btn.Text = "Cancel";
            this.p_cancel_btn.UseVisualStyleBackColor = true;
            this.p_cancel_btn.Click += new System.EventHandler(this.p_cancel_btn_Click);
            // 
            // p_email_txt
            // 
            this.p_email_txt.Location = new System.Drawing.Point(22, 140);
            this.p_email_txt.Name = "p_email_txt";
            this.p_email_txt.Size = new System.Drawing.Size(305, 22);
            this.p_email_txt.TabIndex = 25;
            // 
            // p_password_txt
            // 
            this.p_password_txt.Location = new System.Drawing.Point(22, 212);
            this.p_password_txt.Name = "p_password_txt";
            this.p_password_txt.PasswordChar = '*';
            this.p_password_txt.Size = new System.Drawing.Size(305, 22);
            this.p_password_txt.TabIndex = 24;
            // 
            // p_contact_txt
            // 
            this.p_contact_txt.Location = new System.Drawing.Point(22, 282);
            this.p_contact_txt.Name = "p_contact_txt";
            this.p_contact_txt.Size = new System.Drawing.Size(305, 22);
            this.p_contact_txt.TabIndex = 23;
            // 
            // p_name_txt
            // 
            this.p_name_txt.Location = new System.Drawing.Point(22, 347);
            this.p_name_txt.Name = "p_name_txt";
            this.p_name_txt.Size = new System.Drawing.Size(305, 22);
            this.p_name_txt.TabIndex = 22;
            // 
            // p_username_txt
            // 
            this.p_username_txt.Location = new System.Drawing.Point(22, 64);
            this.p_username_txt.Name = "p_username_txt";
            this.p_username_txt.Size = new System.Drawing.Size(305, 22);
            this.p_username_txt.TabIndex = 20;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(19, 121);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(44, 16);
            this.label12.TabIndex = 19;
            this.label12.Text = "Email:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(19, 193);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(70, 16);
            this.label11.TabIndex = 18;
            this.label11.Text = "Password:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(19, 328);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(47, 16);
            this.label10.TabIndex = 17;
            this.label10.Text = "Name:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(19, 263);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(117, 16);
            this.label9.TabIndex = 16;
            this.label9.Text = "Caontact Number::";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 16);
            this.label6.TabIndex = 13;
            this.label6.Text = "User Name:";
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
            this.back_gbx1.TabIndex = 31;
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
            this.p_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            // Admin_Profile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.back_gbx1);
            this.Controls.Add(this.back_gbx);
            this.Name = "Admin_Profile";
            this.Text = "Admin_Profile";
            this.Load += new System.EventHandler(this.Admin_Profile_Load);
            this.back_gbx.ResumeLayout(false);
            this.back_gbx.PerformLayout();
            this.back_gbx1.ResumeLayout(false);
            this.back_gbx1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button p_update_btn;
        private System.Windows.Forms.GroupBox back_gbx;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox p_username_txt;
        private System.Windows.Forms.TextBox p_email_txt;
        private System.Windows.Forms.TextBox p_password_txt;
        private System.Windows.Forms.TextBox p_contact_txt;
        private System.Windows.Forms.TextBox p_name_txt;
        private System.Windows.Forms.Button p_cancel_btn;
        private System.Windows.Forms.ComboBox p_theme_cmb;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.GroupBox back_gbx1;
        private System.Windows.Forms.Label admin_lbl;
        private System.Windows.Forms.Label sr_lbl;
        private System.Windows.Forms.Label logout_lbl;
        private System.Windows.Forms.Label p_lbl;
        private System.Windows.Forms.Label um_lbl;
        private System.Windows.Forms.Label cf_lbl;
    }
}