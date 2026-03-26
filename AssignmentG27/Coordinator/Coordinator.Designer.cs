namespace AssignmentG27
{
    partial class Coordinator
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
            this.panelLeft = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.btnEditProfile = new System.Windows.Forms.Button();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnViewRequest = new System.Windows.Forms.Button();
            this.btnManageReservation = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelEditProfile = new System.Windows.Forms.Panel();
            this.btnChangeColour = new System.Windows.Forms.Button();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.txtBusinessEmail = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtReservationCoordinatorID = new System.Windows.Forms.TextBox();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.lblBusinessEmail = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblReservationCoordinatorID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelViewRequest = new System.Windows.Forms.Panel();
            this.lblReply = new System.Windows.Forms.Label();
            this.txtReplyMessage = new System.Windows.Forms.TextBox();
            this.listViewViewRequests = new System.Windows.Forms.ListView();
            this.btnReply = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.panelUpdateStatus = new System.Windows.Forms.Panel();
            this.listViewUpdateStatus = new System.Windows.Forms.ListView();
            this.label7 = new System.Windows.Forms.Label();
            this.btnClickUpdateStatus = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.rbCancelled = new System.Windows.Forms.RadioButton();
            this.rbConfirmed = new System.Windows.Forms.RadioButton();
            this.rbPending = new System.Windows.Forms.RadioButton();
            this.panelManageReservation = new System.Windows.Forms.Panel();
            this.lblRequest = new System.Windows.Forms.Label();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblHallID = new System.Windows.Forms.Label();
            this.llblCustomerID = new System.Windows.Forms.Label();
            this.txtRequest = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.txtHallID = new System.Windows.Forms.TextBox();
            this.txtCustomerID = new System.Windows.Forms.TextBox();
            this.listViewManageReservations = new System.Windows.Forms.ListView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblColourName = new System.Windows.Forms.Label();
            this.panelLeft.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelEditProfile.SuspendLayout();
            this.panelViewRequest.SuspendLayout();
            this.panelUpdateStatus.SuspendLayout();
            this.panelManageReservation.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.panelLeft.Controls.Add(this.lblColourName);
            this.panelLeft.Controls.Add(this.label3);
            this.panelLeft.Controls.Add(this.btnEditProfile);
            this.panelLeft.Controls.Add(this.btnUpdateStatus);
            this.panelLeft.Controls.Add(this.btnViewRequest);
            this.panelLeft.Controls.Add(this.btnManageReservation);
            this.panelLeft.Controls.Add(this.label1);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(198, 490);
            this.panelLeft.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 29);
            this.label3.TabIndex = 6;
            this.label3.Text = "Coordinatoor";
            // 
            // btnEditProfile
            // 
            this.btnEditProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditProfile.Location = new System.Drawing.Point(31, 316);
            this.btnEditProfile.Name = "btnEditProfile";
            this.btnEditProfile.Size = new System.Drawing.Size(132, 53);
            this.btnEditProfile.TabIndex = 5;
            this.btnEditProfile.Text = "Edit Profile";
            this.btnEditProfile.UseVisualStyleBackColor = true;
            this.btnEditProfile.Click += new System.EventHandler(this.btnEditProfile_Click);
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateStatus.Location = new System.Drawing.Point(31, 198);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(132, 53);
            this.btnUpdateStatus.TabIndex = 3;
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = true;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // btnViewRequest
            // 
            this.btnViewRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewRequest.Location = new System.Drawing.Point(31, 257);
            this.btnViewRequest.Name = "btnViewRequest";
            this.btnViewRequest.Size = new System.Drawing.Size(132, 53);
            this.btnViewRequest.TabIndex = 4;
            this.btnViewRequest.Text = "View Request";
            this.btnViewRequest.UseVisualStyleBackColor = true;
            this.btnViewRequest.Click += new System.EventHandler(this.btnViewRequest_Click);
            // 
            // btnManageReservation
            // 
            this.btnManageReservation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageReservation.Location = new System.Drawing.Point(31, 139);
            this.btnManageReservation.Name = "btnManageReservation";
            this.btnManageReservation.Size = new System.Drawing.Size(132, 53);
            this.btnManageReservation.TabIndex = 2;
            this.btnManageReservation.Text = "Manage Reservation";
            this.btnManageReservation.UseVisualStyleBackColor = true;
            this.btnManageReservation.Click += new System.EventHandler(this.btnManageReservation_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Reservation";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.panelEditProfile);
            this.panelMain.Controls.Add(this.panelViewRequest);
            this.panelMain.Controls.Add(this.panelUpdateStatus);
            this.panelMain.Controls.Add(this.panelManageReservation);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(198, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(887, 490);
            this.panelMain.TabIndex = 1;
            // 
            // panelEditProfile
            // 
            this.panelEditProfile.BackColor = System.Drawing.SystemColors.Control;
            this.panelEditProfile.Controls.Add(this.btnChangeColour);
            this.panelEditProfile.Controls.Add(this.btnSaveChanges);
            this.panelEditProfile.Controls.Add(this.txtPhoneNumber);
            this.panelEditProfile.Controls.Add(this.txtBusinessEmail);
            this.panelEditProfile.Controls.Add(this.txtFullName);
            this.panelEditProfile.Controls.Add(this.txtReservationCoordinatorID);
            this.panelEditProfile.Controls.Add(this.lblPhoneNumber);
            this.panelEditProfile.Controls.Add(this.lblBusinessEmail);
            this.panelEditProfile.Controls.Add(this.lblFullName);
            this.panelEditProfile.Controls.Add(this.lblReservationCoordinatorID);
            this.panelEditProfile.Controls.Add(this.label2);
            this.panelEditProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEditProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelEditProfile.Location = new System.Drawing.Point(0, 0);
            this.panelEditProfile.Name = "panelEditProfile";
            this.panelEditProfile.Size = new System.Drawing.Size(887, 490);
            this.panelEditProfile.TabIndex = 4;
            this.panelEditProfile.Visible = false;
            // 
            // btnChangeColour
            // 
            this.btnChangeColour.AutoSize = true;
            this.btnChangeColour.Location = new System.Drawing.Point(560, 429);
            this.btnChangeColour.Name = "btnChangeColour";
            this.btnChangeColour.Size = new System.Drawing.Size(214, 35);
            this.btnChangeColour.TabIndex = 12;
            this.btnChangeColour.Text = "Change Profile Colour";
            this.btnChangeColour.UseVisualStyleBackColor = true;
            this.btnChangeColour.Click += new System.EventHandler(this.btnChangeColour_Click);
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.AutoSize = true;
            this.btnSaveChanges.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveChanges.Location = new System.Drawing.Point(219, 385);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(251, 49);
            this.btnSaveChanges.TabIndex = 11;
            this.btnSaveChanges.Text = "Save Changes";
            this.btnSaveChanges.UseVisualStyleBackColor = true;
            this.btnSaveChanges.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Location = new System.Drawing.Point(367, 316);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(295, 30);
            this.txtPhoneNumber.TabIndex = 10;
            // 
            // txtBusinessEmail
            // 
            this.txtBusinessEmail.Location = new System.Drawing.Point(367, 259);
            this.txtBusinessEmail.Name = "txtBusinessEmail";
            this.txtBusinessEmail.Size = new System.Drawing.Size(295, 30);
            this.txtBusinessEmail.TabIndex = 9;
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(367, 200);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(295, 30);
            this.txtFullName.TabIndex = 7;
            // 
            // txtReservationCoordinatorID
            // 
            this.txtReservationCoordinatorID.Location = new System.Drawing.Point(367, 145);
            this.txtReservationCoordinatorID.Name = "txtReservationCoordinatorID";
            this.txtReservationCoordinatorID.Size = new System.Drawing.Size(295, 30);
            this.txtReservationCoordinatorID.TabIndex = 6;
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Location = new System.Drawing.Point(154, 319);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(154, 25);
            this.lblPhoneNumber.TabIndex = 5;
            this.lblPhoneNumber.Text = "Phone Number :";
            // 
            // lblBusinessEmail
            // 
            this.lblBusinessEmail.AutoSize = true;
            this.lblBusinessEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBusinessEmail.Location = new System.Drawing.Point(154, 259);
            this.lblBusinessEmail.Name = "lblBusinessEmail";
            this.lblBusinessEmail.Size = new System.Drawing.Size(156, 25);
            this.lblBusinessEmail.TabIndex = 4;
            this.lblBusinessEmail.Text = "Business Email :";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.Location = new System.Drawing.Point(197, 200);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(111, 25);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "Full Name :";
            // 
            // lblReservationCoordinatorID
            // 
            this.lblReservationCoordinatorID.AutoSize = true;
            this.lblReservationCoordinatorID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReservationCoordinatorID.Location = new System.Drawing.Point(51, 150);
            this.lblReservationCoordinatorID.Name = "lblReservationCoordinatorID";
            this.lblReservationCoordinatorID.Size = new System.Drawing.Size(257, 25);
            this.lblReservationCoordinatorID.TabIndex = 1;
            this.lblReservationCoordinatorID.Text = "Reservation Coordinator ID :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(124, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(538, 42);
            this.label2.TabIndex = 0;
            this.label2.Text = "Reservation Coordinator Profile";
            // 
            // panelViewRequest
            // 
            this.panelViewRequest.BackColor = System.Drawing.SystemColors.Control;
            this.panelViewRequest.Controls.Add(this.lblReply);
            this.panelViewRequest.Controls.Add(this.txtReplyMessage);
            this.panelViewRequest.Controls.Add(this.listViewViewRequests);
            this.panelViewRequest.Controls.Add(this.btnReply);
            this.panelViewRequest.Controls.Add(this.label8);
            this.panelViewRequest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelViewRequest.Location = new System.Drawing.Point(0, 0);
            this.panelViewRequest.Name = "panelViewRequest";
            this.panelViewRequest.Size = new System.Drawing.Size(887, 490);
            this.panelViewRequest.TabIndex = 3;
            this.panelViewRequest.Visible = false;
            // 
            // lblReply
            // 
            this.lblReply.AutoSize = true;
            this.lblReply.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReply.Location = new System.Drawing.Point(248, 417);
            this.lblReply.Name = "lblReply";
            this.lblReply.Size = new System.Drawing.Size(87, 29);
            this.lblReply.TabIndex = 15;
            this.lblReply.Text = "Reply :";
            // 
            // txtReplyMessage
            // 
            this.txtReplyMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReplyMessage.Location = new System.Drawing.Point(341, 417);
            this.txtReplyMessage.Name = "txtReplyMessage";
            this.txtReplyMessage.Size = new System.Drawing.Size(322, 30);
            this.txtReplyMessage.TabIndex = 14;
            // 
            // listViewViewRequests
            // 
            this.listViewViewRequests.HideSelection = false;
            this.listViewViewRequests.Location = new System.Drawing.Point(30, 107);
            this.listViewViewRequests.Name = "listViewViewRequests";
            this.listViewViewRequests.Size = new System.Drawing.Size(816, 277);
            this.listViewViewRequests.TabIndex = 13;
            this.listViewViewRequests.UseCompatibleStateImageBehavior = false;
            this.listViewViewRequests.View = System.Windows.Forms.View.Details;
            // 
            // btnReply
            // 
            this.btnReply.AutoSize = true;
            this.btnReply.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReply.Location = new System.Drawing.Point(553, 36);
            this.btnReply.Name = "btnReply";
            this.btnReply.Size = new System.Drawing.Size(265, 49);
            this.btnReply.TabIndex = 11;
            this.btnReply.Text = "Reply Request";
            this.btnReply.UseVisualStyleBackColor = true;
            this.btnReply.Click += new System.EventHandler(this.btnReply_Click_1);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(59, 46);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(286, 42);
            this.label8.TabIndex = 7;
            this.label8.Text = "Reservation List";
            // 
            // panelUpdateStatus
            // 
            this.panelUpdateStatus.BackColor = System.Drawing.SystemColors.Control;
            this.panelUpdateStatus.Controls.Add(this.listViewUpdateStatus);
            this.panelUpdateStatus.Controls.Add(this.label7);
            this.panelUpdateStatus.Controls.Add(this.btnClickUpdateStatus);
            this.panelUpdateStatus.Controls.Add(this.label6);
            this.panelUpdateStatus.Controls.Add(this.rbCancelled);
            this.panelUpdateStatus.Controls.Add(this.rbConfirmed);
            this.panelUpdateStatus.Controls.Add(this.rbPending);
            this.panelUpdateStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelUpdateStatus.Location = new System.Drawing.Point(0, 0);
            this.panelUpdateStatus.Name = "panelUpdateStatus";
            this.panelUpdateStatus.Size = new System.Drawing.Size(887, 490);
            this.panelUpdateStatus.TabIndex = 2;
            this.panelUpdateStatus.Visible = false;
            // 
            // listViewUpdateStatus
            // 
            this.listViewUpdateStatus.HideSelection = false;
            this.listViewUpdateStatus.Location = new System.Drawing.Point(52, 102);
            this.listViewUpdateStatus.Name = "listViewUpdateStatus";
            this.listViewUpdateStatus.Size = new System.Drawing.Size(779, 277);
            this.listViewUpdateStatus.TabIndex = 12;
            this.listViewUpdateStatus.UseCompatibleStateImageBehavior = false;
            this.listViewUpdateStatus.View = System.Windows.Forms.View.Details;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(59, 28);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(286, 42);
            this.label7.TabIndex = 11;
            this.label7.Text = "Reservation List";
            // 
            // btnClickUpdateStatus
            // 
            this.btnClickUpdateStatus.AutoSize = true;
            this.btnClickUpdateStatus.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClickUpdateStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClickUpdateStatus.Location = new System.Drawing.Point(567, 31);
            this.btnClickUpdateStatus.Name = "btnClickUpdateStatus";
            this.btnClickUpdateStatus.Size = new System.Drawing.Size(204, 42);
            this.btnClickUpdateStatus.TabIndex = 10;
            this.btnClickUpdateStatus.Text = "Update Status";
            this.btnClickUpdateStatus.UseVisualStyleBackColor = true;
            this.btnClickUpdateStatus.Click += new System.EventHandler(this.button1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(59, 398);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(128, 38);
            this.label6.TabIndex = 9;
            this.label6.Text = "Status :";
            // 
            // rbCancelled
            // 
            this.rbCancelled.AutoSize = true;
            this.rbCancelled.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbCancelled.Location = new System.Drawing.Point(628, 404);
            this.rbCancelled.Name = "rbCancelled";
            this.rbCancelled.Size = new System.Drawing.Size(143, 33);
            this.rbCancelled.TabIndex = 8;
            this.rbCancelled.TabStop = true;
            this.rbCancelled.Text = "Cancelled";
            this.rbCancelled.UseVisualStyleBackColor = true;
            // 
            // rbConfirmed
            // 
            this.rbConfirmed.AutoSize = true;
            this.rbConfirmed.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbConfirmed.Location = new System.Drawing.Point(408, 404);
            this.rbConfirmed.Name = "rbConfirmed";
            this.rbConfirmed.Size = new System.Drawing.Size(146, 33);
            this.rbConfirmed.TabIndex = 7;
            this.rbConfirmed.TabStop = true;
            this.rbConfirmed.Text = "Confirmed";
            this.rbConfirmed.UseVisualStyleBackColor = true;
            // 
            // rbPending
            // 
            this.rbPending.AutoSize = true;
            this.rbPending.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbPending.Location = new System.Drawing.Point(226, 404);
            this.rbPending.Name = "rbPending";
            this.rbPending.Size = new System.Drawing.Size(124, 33);
            this.rbPending.TabIndex = 6;
            this.rbPending.TabStop = true;
            this.rbPending.Text = "Pending";
            this.rbPending.UseVisualStyleBackColor = true;
            // 
            // panelManageReservation
            // 
            this.panelManageReservation.BackColor = System.Drawing.SystemColors.Control;
            this.panelManageReservation.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panelManageReservation.Controls.Add(this.lblRequest);
            this.panelManageReservation.Controls.Add(this.lblCapacity);
            this.panelManageReservation.Controls.Add(this.lblHallID);
            this.panelManageReservation.Controls.Add(this.llblCustomerID);
            this.panelManageReservation.Controls.Add(this.txtRequest);
            this.panelManageReservation.Controls.Add(this.label5);
            this.panelManageReservation.Controls.Add(this.label4);
            this.panelManageReservation.Controls.Add(this.btnDelete);
            this.panelManageReservation.Controls.Add(this.btnEdit);
            this.panelManageReservation.Controls.Add(this.txtCapacity);
            this.panelManageReservation.Controls.Add(this.txtHallID);
            this.panelManageReservation.Controls.Add(this.txtCustomerID);
            this.panelManageReservation.Controls.Add(this.listViewManageReservations);
            this.panelManageReservation.Controls.Add(this.btnAdd);
            this.panelManageReservation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelManageReservation.Location = new System.Drawing.Point(0, 0);
            this.panelManageReservation.Name = "panelManageReservation";
            this.panelManageReservation.Size = new System.Drawing.Size(887, 490);
            this.panelManageReservation.TabIndex = 0;
            this.panelManageReservation.Visible = false;
            // 
            // lblRequest
            // 
            this.lblRequest.AutoSize = true;
            this.lblRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequest.Location = new System.Drawing.Point(403, 425);
            this.lblRequest.Name = "lblRequest";
            this.lblRequest.Size = new System.Drawing.Size(95, 25);
            this.lblRequest.TabIndex = 22;
            this.lblRequest.Text = "Request :";
            // 
            // lblCapacity
            // 
            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCapacity.Location = new System.Drawing.Point(398, 366);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(100, 25);
            this.lblCapacity.TabIndex = 19;
            this.lblCapacity.Text = "Capacity :";
            // 
            // lblHallID
            // 
            this.lblHallID.AutoSize = true;
            this.lblHallID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHallID.Location = new System.Drawing.Point(133, 421);
            this.lblHallID.Name = "lblHallID";
            this.lblHallID.Size = new System.Drawing.Size(80, 25);
            this.lblHallID.TabIndex = 18;
            this.lblHallID.Text = "Hall ID :";
            // 
            // llblCustomerID
            // 
            this.llblCustomerID.AutoSize = true;
            this.llblCustomerID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llblCustomerID.Location = new System.Drawing.Point(81, 370);
            this.llblCustomerID.Name = "llblCustomerID";
            this.llblCustomerID.Size = new System.Drawing.Size(132, 25);
            this.llblCustomerID.TabIndex = 17;
            this.llblCustomerID.Text = "Customer ID :";
            // 
            // txtRequest
            // 
            this.txtRequest.Location = new System.Drawing.Point(512, 429);
            this.txtRequest.Name = "txtRequest";
            this.txtRequest.Size = new System.Drawing.Size(136, 22);
            this.txtRequest.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(24, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(332, 51);
            this.label5.TabIndex = 13;
            this.label5.Text = "Reservation List";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(28, 316);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(317, 25);
            this.label4.TabIndex = 12;
            this.label4.Text = "Please Fill in below to ADD or EDIT";
            // 
            // btnDelete
            // 
            this.btnDelete.AutoSize = true;
            this.btnDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(613, 22);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(121, 48);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.AutoSize = true;
            this.btnEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.Location = new System.Drawing.Point(512, 22);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(83, 48);
            this.btnEdit.TabIndex = 10;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // txtCapacity
            // 
            this.txtCapacity.Location = new System.Drawing.Point(512, 370);
            this.txtCapacity.Name = "txtCapacity";
            this.txtCapacity.Size = new System.Drawing.Size(136, 22);
            this.txtCapacity.TabIndex = 8;
            // 
            // txtHallID
            // 
            this.txtHallID.Location = new System.Drawing.Point(220, 425);
            this.txtHallID.Name = "txtHallID";
            this.txtHallID.Size = new System.Drawing.Size(136, 22);
            this.txtHallID.TabIndex = 6;
            // 
            // txtCustomerID
            // 
            this.txtCustomerID.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtCustomerID.Location = new System.Drawing.Point(219, 370);
            this.txtCustomerID.Name = "txtCustomerID";
            this.txtCustomerID.Size = new System.Drawing.Size(136, 22);
            this.txtCustomerID.TabIndex = 5;
            // 
            // listViewManageReservations
            // 
            this.listViewManageReservations.HideSelection = false;
            this.listViewManageReservations.Location = new System.Drawing.Point(32, 91);
            this.listViewManageReservations.Name = "listViewManageReservations";
            this.listViewManageReservations.Size = new System.Drawing.Size(718, 209);
            this.listViewManageReservations.TabIndex = 4;
            this.listViewManageReservations.UseCompatibleStateImageBehavior = false;
            this.listViewManageReservations.View = System.Windows.Forms.View.Details;
            // 
            // btnAdd
            // 
            this.btnAdd.AutoSize = true;
            this.btnAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(408, 22);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(85, 48);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblColourName
            // 
            this.lblColourName.AutoSize = true;
            this.lblColourName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColourName.Location = new System.Drawing.Point(22, 439);
            this.lblColourName.Name = "lblColourName";
            this.lblColourName.Size = new System.Drawing.Size(78, 25);
            this.lblColourName.TabIndex = 7;
            this.lblColourName.Text = "Orange";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1085, 490);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelLeft);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelEditProfile.ResumeLayout(false);
            this.panelEditProfile.PerformLayout();
            this.panelViewRequest.ResumeLayout(false);
            this.panelViewRequest.PerformLayout();
            this.panelUpdateStatus.ResumeLayout(false);
            this.panelUpdateStatus.PerformLayout();
            this.panelManageReservation.ResumeLayout(false);
            this.panelManageReservation.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEditProfile;
        private System.Windows.Forms.Button btnViewRequest;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnManageReservation;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelViewRequest;
        private System.Windows.Forms.Panel panelManageReservation;
        private System.Windows.Forms.Panel panelEditProfile;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelUpdateStatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ListView listViewManageReservations;
        private System.Windows.Forms.TextBox txtHallID;
        private System.Windows.Forms.TextBox txtCustomerID;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnClickUpdateStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rbCancelled;
        private System.Windows.Forms.RadioButton rbConfirmed;
        private System.Windows.Forms.RadioButton rbPending;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.TextBox txtBusinessEmail;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtReservationCoordinatorID;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.Label lblBusinessEmail;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblReservationCoordinatorID;
        private System.Windows.Forms.Button btnReply;
        private System.Windows.Forms.Button btnSaveChanges;
        private System.Windows.Forms.Button btnChangeColour;
        private System.Windows.Forms.TextBox txtRequest;
        private System.Windows.Forms.Label llblCustomerID;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.Label lblHallID;
        private System.Windows.Forms.Label lblRequest;
        private System.Windows.Forms.ListView listViewUpdateStatus;
        private System.Windows.Forms.ListView listViewViewRequests;
        private System.Windows.Forms.Label lblReply;
        private System.Windows.Forms.TextBox txtReplyMessage;
        private System.Windows.Forms.Label lblColourName;
    }
}

