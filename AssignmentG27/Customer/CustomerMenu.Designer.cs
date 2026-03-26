namespace AssignmentG27
{
    partial class CustomerMenu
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.ctrMenu = new System.Windows.Forms.TabPage();
            this.lblTotal = new System.Windows.Forms.Label();
            this.nPax = new System.Windows.Forms.NumericUpDown();
            this.label18 = new System.Windows.Forms.Label();
            this.lstCart = new System.Windows.Forms.ListView();
            this.lstMenu = new System.Windows.Forms.ListView();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.btnSubmitOrder = new System.Windows.Forms.Button();
            this.picCart = new System.Windows.Forms.PictureBox();
            this.ctrReservation = new System.Windows.Forms.TabPage();
            this.lstReservation = new System.Windows.Forms.ListView();
            this.btnEditReservation = new System.Windows.Forms.Button();
            this.btnMakeReservation = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.ctrOrderHistory = new System.Windows.Forms.TabPage();
            this.lstOrderHistory = new System.Windows.Forms.ListView();
            this.label6 = new System.Windows.Forms.Label();
            this.ctrProfile = new System.Windows.Forms.TabPage();
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblCusContact = new System.Windows.Forms.Label();
            this.lblCusEmail = new System.Windows.Forms.Label();
            this.lblCusUsername = new System.Windows.Forms.Label();
            this.lblCusName = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.gbTheme = new System.Windows.Forms.GroupBox();
            this.cmbColor = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.btnEditProfile = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.lblRestaurant = new System.Windows.Forms.Label();
            this.linkFeedBack = new System.Windows.Forms.LinkLabel();
            this.tabControl.SuspendLayout();
            this.ctrMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nPax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCart)).BeginInit();
            this.ctrReservation.SuspendLayout();
            this.ctrOrderHistory.SuspendLayout();
            this.ctrProfile.SuspendLayout();
            this.pnlProfile.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.gbTheme.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.ctrMenu);
            this.tabControl.Controls.Add(this.ctrReservation);
            this.tabControl.Controls.Add(this.ctrOrderHistory);
            this.tabControl.Controls.Add(this.ctrProfile);
            this.tabControl.Location = new System.Drawing.Point(13, 89);
            this.tabControl.Multiline = true;
            this.tabControl.Name = "tabControl";
            this.tabControl.Padding = new System.Drawing.Point(6, 12);
            this.tabControl.SelectedIndex = 0;
            this.tabControl.ShowToolTips = true;
            this.tabControl.Size = new System.Drawing.Size(1037, 556);
            this.tabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl.TabIndex = 0;
            // 
            // ctrMenu
            // 
            this.ctrMenu.BackColor = System.Drawing.Color.Transparent;
            this.ctrMenu.Controls.Add(this.lblTotal);
            this.ctrMenu.Controls.Add(this.nPax);
            this.ctrMenu.Controls.Add(this.label18);
            this.ctrMenu.Controls.Add(this.lstCart);
            this.ctrMenu.Controls.Add(this.lstMenu);
            this.ctrMenu.Controls.Add(this.btnClear);
            this.ctrMenu.Controls.Add(this.btnDelete);
            this.ctrMenu.Controls.Add(this.label3);
            this.ctrMenu.Controls.Add(this.label2);
            this.ctrMenu.Controls.Add(this.lblQuantity);
            this.ctrMenu.Controls.Add(this.btnSubmitOrder);
            this.ctrMenu.Controls.Add(this.picCart);
            this.ctrMenu.Location = new System.Drawing.Point(4, 40);
            this.ctrMenu.Name = "ctrMenu";
            this.ctrMenu.Size = new System.Drawing.Size(1029, 512);
            this.ctrMenu.TabIndex = 0;
            this.ctrMenu.Text = "Menu";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(923, 402);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(92, 17);
            this.lblTotal.TabIndex = 71;
            this.lblTotal.Text = "Total Price: 0";
            // 
            // nPax
            // 
            this.nPax.Location = new System.Drawing.Point(709, 402);
            this.nPax.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.nPax.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nPax.Name = "nPax";
            this.nPax.Size = new System.Drawing.Size(44, 20);
            this.nPax.TabIndex = 70;
            this.nPax.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(759, 402);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(30, 17);
            this.label18.TabIndex = 69;
            this.label18.Text = "pax";
            // 
            // lstCart
            // 
            this.lstCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstCart.FullRowSelect = true;
            this.lstCart.HideSelection = false;
            this.lstCart.Location = new System.Drawing.Point(709, 33);
            this.lstCart.MultiSelect = false;
            this.lstCart.Name = "lstCart";
            this.lstCart.Size = new System.Drawing.Size(304, 329);
            this.lstCart.TabIndex = 68;
            this.lstCart.UseCompatibleStateImageBehavior = false;
            this.lstCart.View = System.Windows.Forms.View.Details;
            // 
            // lstMenu
            // 
            this.lstMenu.BackColor = System.Drawing.SystemColors.Window;
            this.lstMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstMenu.FullRowSelect = true;
            this.lstMenu.HideSelection = false;
            this.lstMenu.Location = new System.Drawing.Point(15, 33);
            this.lstMenu.MultiSelect = false;
            this.lstMenu.Name = "lstMenu";
            this.lstMenu.Size = new System.Drawing.Size(674, 468);
            this.lstMenu.TabIndex = 67;
            this.lstMenu.UseCompatibleStateImageBehavior = false;
            this.lstMenu.View = System.Windows.Forms.View.Details;
            this.lstMenu.DoubleClick += new System.EventHandler(this.lstMenu_DoubleClick);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(709, 368);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 66;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(938, 368);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 65;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(704, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "Cart";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(492, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Menu （double click menu to view details and add order)";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.Location = new System.Drawing.Point(750, 438);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(23, 25);
            this.lblQuantity.TabIndex = 3;
            this.lblQuantity.Text = "0";
            // 
            // btnSubmitOrder
            // 
            this.btnSubmitOrder.Location = new System.Drawing.Point(881, 463);
            this.btnSubmitOrder.Name = "btnSubmitOrder";
            this.btnSubmitOrder.Size = new System.Drawing.Size(123, 38);
            this.btnSubmitOrder.TabIndex = 2;
            this.btnSubmitOrder.Text = "Submit Order";
            this.btnSubmitOrder.UseVisualStyleBackColor = true;
            this.btnSubmitOrder.Click += new System.EventHandler(this.btnSubmitOrder_Click);
            // 
            // picCart
            // 
            this.picCart.Image = global::AssignmentG27.Properties.Resources.cart;
            this.picCart.Location = new System.Drawing.Point(709, 451);
            this.picCart.Name = "picCart";
            this.picCart.Size = new System.Drawing.Size(55, 50);
            this.picCart.TabIndex = 1;
            this.picCart.TabStop = false;
            // 
            // ctrReservation
            // 
            this.ctrReservation.Controls.Add(this.lstReservation);
            this.ctrReservation.Controls.Add(this.btnEditReservation);
            this.ctrReservation.Controls.Add(this.btnMakeReservation);
            this.ctrReservation.Controls.Add(this.label5);
            this.ctrReservation.Location = new System.Drawing.Point(4, 40);
            this.ctrReservation.Name = "ctrReservation";
            this.ctrReservation.Size = new System.Drawing.Size(1029, 512);
            this.ctrReservation.TabIndex = 1;
            this.ctrReservation.Text = "Reservation";
            this.ctrReservation.UseVisualStyleBackColor = true;
            // 
            // lstReservation
            // 
            this.lstReservation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstReservation.FullRowSelect = true;
            this.lstReservation.HideSelection = false;
            this.lstReservation.Location = new System.Drawing.Point(15, 33);
            this.lstReservation.MultiSelect = false;
            this.lstReservation.Name = "lstReservation";
            this.lstReservation.Size = new System.Drawing.Size(999, 429);
            this.lstReservation.TabIndex = 71;
            this.lstReservation.UseCompatibleStateImageBehavior = false;
            this.lstReservation.View = System.Windows.Forms.View.Details;
            // 
            // btnEditReservation
            // 
            this.btnEditReservation.Location = new System.Drawing.Point(695, 468);
            this.btnEditReservation.Name = "btnEditReservation";
            this.btnEditReservation.Size = new System.Drawing.Size(107, 33);
            this.btnEditReservation.TabIndex = 68;
            this.btnEditReservation.Text = "Edit Reservation";
            this.btnEditReservation.UseVisualStyleBackColor = true;
            this.btnEditReservation.Click += new System.EventHandler(this.btnEditReservation_Click);
            // 
            // btnMakeReservation
            // 
            this.btnMakeReservation.Location = new System.Drawing.Point(226, 468);
            this.btnMakeReservation.Name = "btnMakeReservation";
            this.btnMakeReservation.Size = new System.Drawing.Size(107, 33);
            this.btnMakeReservation.TabIndex = 67;
            this.btnMakeReservation.Text = "Make Reservation";
            this.btnMakeReservation.UseVisualStyleBackColor = true;
            this.btnMakeReservation.Click += new System.EventHandler(this.btnMakeReservation_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(10, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 25);
            this.label5.TabIndex = 66;
            this.label5.Text = "Reservation";
            // 
            // ctrOrderHistory
            // 
            this.ctrOrderHistory.Controls.Add(this.lstOrderHistory);
            this.ctrOrderHistory.Controls.Add(this.label6);
            this.ctrOrderHistory.Location = new System.Drawing.Point(4, 40);
            this.ctrOrderHistory.Name = "ctrOrderHistory";
            this.ctrOrderHistory.Size = new System.Drawing.Size(1029, 512);
            this.ctrOrderHistory.TabIndex = 2;
            this.ctrOrderHistory.Text = "Order History";
            this.ctrOrderHistory.UseVisualStyleBackColor = true;
            // 
            // lstOrderHistory
            // 
            this.lstOrderHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstOrderHistory.FullRowSelect = true;
            this.lstOrderHistory.HideSelection = false;
            this.lstOrderHistory.Location = new System.Drawing.Point(15, 34);
            this.lstOrderHistory.MultiSelect = false;
            this.lstOrderHistory.Name = "lstOrderHistory";
            this.lstOrderHistory.Size = new System.Drawing.Size(994, 469);
            this.lstOrderHistory.TabIndex = 67;
            this.lstOrderHistory.UseCompatibleStateImageBehavior = false;
            this.lstOrderHistory.View = System.Windows.Forms.View.Details;
            this.lstOrderHistory.DoubleClick += new System.EventHandler(this.lstOrderHistory_DoubleClick);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(10, 5);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(486, 25);
            this.label6.TabIndex = 66;
            this.label6.Text = "Order History (double click order history to view details)";
            // 
            // ctrProfile
            // 
            this.ctrProfile.Controls.Add(this.pnlProfile);
            this.ctrProfile.Controls.Add(this.label17);
            this.ctrProfile.Location = new System.Drawing.Point(4, 40);
            this.ctrProfile.Name = "ctrProfile";
            this.ctrProfile.Size = new System.Drawing.Size(1029, 512);
            this.ctrProfile.TabIndex = 3;
            this.ctrProfile.Text = "Profile";
            this.ctrProfile.UseVisualStyleBackColor = true;
            // 
            // pnlProfile
            // 
            this.pnlProfile.Controls.Add(this.tableLayoutPanel1);
            this.pnlProfile.Controls.Add(this.btnChangePassword);
            this.pnlProfile.Controls.Add(this.gbTheme);
            this.pnlProfile.Controls.Add(this.btnEditProfile);
            this.pnlProfile.Location = new System.Drawing.Point(16, 33);
            this.pnlProfile.Name = "pnlProfile";
            this.pnlProfile.Size = new System.Drawing.Size(996, 465);
            this.pnlProfile.TabIndex = 71;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel1.Controls.Add(this.lblCusContact, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblCusEmail, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblCusUsername, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblCusName, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label8, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label9, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label10, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label11, 0, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(17, 23);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(565, 213);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // lblCusContact
            // 
            this.lblCusContact.AutoSize = true;
            this.lblCusContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusContact.Location = new System.Drawing.Point(172, 159);
            this.lblCusContact.Name = "lblCusContact";
            this.lblCusContact.Size = new System.Drawing.Size(141, 25);
            this.lblCusContact.TabIndex = 7;
            this.lblCusContact.Text = "<cus_contact>";
            // 
            // lblCusEmail
            // 
            this.lblCusEmail.AutoSize = true;
            this.lblCusEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusEmail.Location = new System.Drawing.Point(172, 106);
            this.lblCusEmail.Name = "lblCusEmail";
            this.lblCusEmail.Size = new System.Drawing.Size(124, 25);
            this.lblCusEmail.TabIndex = 6;
            this.lblCusEmail.Text = "<cus_email>";
            // 
            // lblCusUsername
            // 
            this.lblCusUsername.AutoSize = true;
            this.lblCusUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusUsername.Location = new System.Drawing.Point(172, 53);
            this.lblCusUsername.Name = "lblCusUsername";
            this.lblCusUsername.Size = new System.Drawing.Size(165, 25);
            this.lblCusUsername.TabIndex = 5;
            this.lblCusUsername.Text = "<cus_username>";
            // 
            // lblCusName
            // 
            this.lblCusName.AutoSize = true;
            this.lblCusName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusName.Location = new System.Drawing.Point(172, 0);
            this.lblCusName.Name = "lblCusName";
            this.lblCusName.Size = new System.Drawing.Size(127, 25);
            this.lblCusName.TabIndex = 4;
            this.lblCusName.Text = "<cus_name>";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 25);
            this.label8.TabIndex = 0;
            this.label8.Text = "Name:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(3, 53);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(108, 25);
            this.label9.TabIndex = 1;
            this.label9.Text = "Username:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(3, 106);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 25);
            this.label10.TabIndex = 2;
            this.label10.Text = "Email:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(3, 159);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(160, 25);
            this.label11.TabIndex = 3;
            this.label11.Text = "Contact Number:";
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Location = new System.Drawing.Point(120, 282);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(107, 33);
            this.btnChangePassword.TabIndex = 70;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = true;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // gbTheme
            // 
            this.gbTheme.Controls.Add(this.cmbColor);
            this.gbTheme.Controls.Add(this.label16);
            this.gbTheme.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTheme.Location = new System.Drawing.Point(588, 23);
            this.gbTheme.Name = "gbTheme";
            this.gbTheme.Size = new System.Drawing.Size(359, 211);
            this.gbTheme.TabIndex = 6;
            this.gbTheme.TabStop = false;
            this.gbTheme.Text = "Theme";
            // 
            // cmbColor
            // 
            this.cmbColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbColor.FormattingEnabled = true;
            this.cmbColor.Items.AddRange(new object[] {
            "Standard",
            "Retro Beige & Blue",
            "Blue Violet"});
            this.cmbColor.Location = new System.Drawing.Point(132, 84);
            this.cmbColor.Name = "cmbColor";
            this.cmbColor.Size = new System.Drawing.Size(168, 28);
            this.cmbColor.TabIndex = 6;
            this.cmbColor.SelectedIndexChanged += new System.EventHandler(this.cmbColor_SelectedIndexChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(61, 86);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(65, 25);
            this.label16.TabIndex = 5;
            this.label16.Text = "Color:";
            // 
            // btnEditProfile
            // 
            this.btnEditProfile.Location = new System.Drawing.Point(378, 282);
            this.btnEditProfile.Name = "btnEditProfile";
            this.btnEditProfile.Size = new System.Drawing.Size(107, 33);
            this.btnEditProfile.TabIndex = 69;
            this.btnEditProfile.Text = "Edit Profile";
            this.btnEditProfile.UseVisualStyleBackColor = true;
            this.btnEditProfile.Click += new System.EventHandler(this.btnEditProfile_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(11, 5);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(130, 25);
            this.label17.TabIndex = 7;
            this.label17.Text = "Profile Details";
            // 
            // lblRestaurant
            // 
            this.lblRestaurant.AutoSize = true;
            this.lblRestaurant.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRestaurant.Location = new System.Drawing.Point(304, 22);
            this.lblRestaurant.Name = "lblRestaurant";
            this.lblRestaurant.Size = new System.Drawing.Size(440, 46);
            this.lblRestaurant.TabIndex = 64;
            this.lblRestaurant.Text = "FoodiePoint Restaurant";
            // 
            // linkFeedBack
            // 
            this.linkFeedBack.AutoSize = true;
            this.linkFeedBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkFeedBack.Location = new System.Drawing.Point(921, 89);
            this.linkFeedBack.Name = "linkFeedBack";
            this.linkFeedBack.Size = new System.Drawing.Size(122, 20);
            this.linkFeedBack.TabIndex = 65;
            this.linkFeedBack.TabStop = true;
            this.linkFeedBack.Text = "Send Feedback";
            this.linkFeedBack.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkFeedBack_LinkClicked);
            // 
            // CustomerMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1061, 655);
            this.Controls.Add(this.linkFeedBack);
            this.Controls.Add(this.lblRestaurant);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerMenu";
            this.Text = "CustomerMenu";
            this.Load += new System.EventHandler(this.CustomerMenu_Load);
            this.tabControl.ResumeLayout(false);
            this.ctrMenu.ResumeLayout(false);
            this.ctrMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nPax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCart)).EndInit();
            this.ctrReservation.ResumeLayout(false);
            this.ctrReservation.PerformLayout();
            this.ctrOrderHistory.ResumeLayout(false);
            this.ctrOrderHistory.PerformLayout();
            this.ctrProfile.ResumeLayout(false);
            this.ctrProfile.PerformLayout();
            this.pnlProfile.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.gbTheme.ResumeLayout(false);
            this.gbTheme.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage ctrMenu;
        private System.Windows.Forms.TabPage ctrReservation;
        private System.Windows.Forms.TabPage ctrOrderHistory;
        private System.Windows.Forms.TabPage ctrProfile;
        private System.Windows.Forms.Label lblRestaurant;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Button btnSubmitOrder;
        private System.Windows.Forms.PictureBox picCart;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnEditReservation;
        private System.Windows.Forms.Button btnMakeReservation;
        private System.Windows.Forms.ListView lstCart;
        private System.Windows.Forms.ListView lstMenu;
        private System.Windows.Forms.ListView lstReservation;
        private System.Windows.Forms.ListView lstOrderHistory;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblCusContact;
        private System.Windows.Forms.Label lblCusEmail;
        private System.Windows.Forms.Label lblCusUsername;
        private System.Windows.Forms.Label lblCusName;
        private System.Windows.Forms.GroupBox gbTheme;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox cmbColor;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button btnEditProfile;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.NumericUpDown nPax;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.LinkLabel linkFeedBack;
        private System.Windows.Forms.Panel pnlProfile;
    }
}