namespace AssignmentG27
{
    partial class CusEditReservation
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
            this.lblRes = new System.Windows.Forms.Label();
            this.pnlRes = new System.Windows.Forms.Panel();
            this.lblResID = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtRequest = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.nudPax = new System.Windows.Forms.NumericUpDown();
            this.timeDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlRes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPax)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRes
            // 
            this.lblRes.AutoSize = true;
            this.lblRes.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRes.Location = new System.Drawing.Point(155, 35);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(160, 31);
            this.lblRes.TabIndex = 16;
            this.lblRes.Text = "Reservation";
            // 
            // pnlRes
            // 
            this.pnlRes.Controls.Add(this.lblResID);
            this.pnlRes.Controls.Add(this.label3);
            this.pnlRes.Controls.Add(this.btnConfirm);
            this.pnlRes.Controls.Add(this.btnCancel);
            this.pnlRes.Controls.Add(this.txtRequest);
            this.pnlRes.Controls.Add(this.label1);
            this.pnlRes.Controls.Add(this.nudPax);
            this.pnlRes.Controls.Add(this.timeDate);
            this.pnlRes.Controls.Add(this.label2);
            this.pnlRes.Controls.Add(this.label4);
            this.pnlRes.Location = new System.Drawing.Point(38, 93);
            this.pnlRes.Name = "pnlRes";
            this.pnlRes.Size = new System.Drawing.Size(407, 431);
            this.pnlRes.TabIndex = 15;
            // 
            // lblResID
            // 
            this.lblResID.AutoSize = true;
            this.lblResID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResID.Location = new System.Drawing.Point(205, 30);
            this.lblResID.Name = "lblResID";
            this.lblResID.Size = new System.Drawing.Size(70, 20);
            this.lblResID.TabIndex = 16;
            this.lblResID.Text = "<res_id>";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(58, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 20);
            this.label3.TabIndex = 15;
            this.label3.Text = "Reservation ID:";
            // 
            // btnConfirm
            // 
            this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirm.Location = new System.Drawing.Point(246, 372);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(87, 30);
            this.btnConfirm.TabIndex = 14;
            this.btnConfirm.Text = "Confirm";
            this.btnConfirm.UseVisualStyleBackColor = true;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(66, 372);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(87, 30);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtRequest
            // 
            this.txtRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRequest.Location = new System.Drawing.Point(204, 193);
            this.txtRequest.Name = "txtRequest";
            this.txtRequest.Size = new System.Drawing.Size(170, 140);
            this.txtRequest.TabIndex = 12;
            this.txtRequest.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(36, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Number of Person:";
            // 
            // nudPax
            // 
            this.nudPax.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudPax.Location = new System.Drawing.Point(204, 73);
            this.nudPax.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.nudPax.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPax.Name = "nudPax";
            this.nudPax.Size = new System.Drawing.Size(120, 26);
            this.nudPax.TabIndex = 2;
            this.nudPax.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // timeDate
            // 
            this.timeDate.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.timeDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timeDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.timeDate.Location = new System.Drawing.Point(204, 131);
            this.timeDate.Name = "timeDate";
            this.timeDate.ShowUpDown = true;
            this.timeDate.Size = new System.Drawing.Size(170, 26);
            this.timeDate.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(123, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Date:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(30, 193);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Request (Optional):";
            // 
            // CusEditReservation
            // 
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(483, 559);
            this.Controls.Add(this.lblRes);
            this.Controls.Add(this.pnlRes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CusEditReservation";
            this.Text = "CusEditReservation";
            this.Load += new System.EventHandler(this.CusEditReservation_Load);
            this.pnlRes.ResumeLayout(false);
            this.pnlRes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPax)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRes;
        private System.Windows.Forms.Panel pnlRes;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.RichTextBox txtRequest;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudPax;
        private System.Windows.Forms.DateTimePicker timeDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblResID;
        private System.Windows.Forms.Label label3;
    }
}