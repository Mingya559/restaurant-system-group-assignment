namespace AssignmentG27
{
    partial class SubmitOrder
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
            this.btnBack = new System.Windows.Forms.Button();
            this.lstCart = new System.Windows.Forms.ListView();
            this.lblT = new System.Windows.Forms.Label();
            this.gbPayment = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblCounter = new System.Windows.Forms.Label();
            this.picCounter = new System.Windows.Forms.PictureBox();
            this.picFPX = new System.Windows.Forms.PictureBox();
            this.picWechat = new System.Windows.Forms.PictureBox();
            this.picTNG = new System.Windows.Forms.PictureBox();
            this.picVisa = new System.Windows.Forms.PictureBox();
            this.picAlipay = new System.Windows.Forms.PictureBox();
            this.picPayPal = new System.Windows.Forms.PictureBox();
            this.lblP = new System.Windows.Forms.Label();
            this.lblDP = new System.Windows.Forms.Label();
            this.lblDA = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblDiscountP = new System.Windows.Forms.Label();
            this.lblDiscountA = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.pnlSO = new System.Windows.Forms.Panel();
            this.gbPayment.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCounter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFPX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picWechat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTNG)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picVisa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAlipay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPayPal)).BeginInit();
            this.pnlSO.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBack
            // 
            this.btnBack.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBack.Location = new System.Drawing.Point(13, 380);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(87, 29);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lstCart
            // 
            this.lstCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstCart.FullRowSelect = true;
            this.lstCart.HideSelection = false;
            this.lstCart.Location = new System.Drawing.Point(13, 14);
            this.lstCart.MultiSelect = false;
            this.lstCart.Name = "lstCart";
            this.lstCart.Size = new System.Drawing.Size(448, 250);
            this.lstCart.TabIndex = 1;
            this.lstCart.UseCompatibleStateImageBehavior = false;
            this.lstCart.View = System.Windows.Forms.View.Details;
            // 
            // lblT
            // 
            this.lblT.AutoSize = true;
            this.lblT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblT.Location = new System.Drawing.Point(347, 338);
            this.lblT.Name = "lblT";
            this.lblT.Size = new System.Drawing.Size(87, 20);
            this.lblT.TabIndex = 2;
            this.lblT.Text = "Total Price:";
            // 
            // gbPayment
            // 
            this.gbPayment.Controls.Add(this.panel1);
            this.gbPayment.Controls.Add(this.picFPX);
            this.gbPayment.Controls.Add(this.picWechat);
            this.gbPayment.Controls.Add(this.picTNG);
            this.gbPayment.Controls.Add(this.picVisa);
            this.gbPayment.Controls.Add(this.picAlipay);
            this.gbPayment.Controls.Add(this.picPayPal);
            this.gbPayment.Location = new System.Drawing.Point(497, 14);
            this.gbPayment.Name = "gbPayment";
            this.gbPayment.Size = new System.Drawing.Size(264, 269);
            this.gbPayment.TabIndex = 7;
            this.gbPayment.TabStop = false;
            this.gbPayment.Text = "Payment Methods";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblCounter);
            this.panel1.Controls.Add(this.picCounter);
            this.panel1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel1.Location = new System.Drawing.Point(25, 190);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(219, 67);
            this.panel1.TabIndex = 10;
            // 
            // lblCounter
            // 
            this.lblCounter.AutoSize = true;
            this.lblCounter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCounter.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCounter.Location = new System.Drawing.Point(74, 21);
            this.lblCounter.Name = "lblCounter";
            this.lblCounter.Size = new System.Drawing.Size(142, 25);
            this.lblCounter.TabIndex = 11;
            this.lblCounter.Text = "Pay at Counter";
            this.lblCounter.Click += new System.EventHandler(this.lblCounter_Click);
            // 
            // picCounter
            // 
            this.picCounter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCounter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCounter.Image = global::AssignmentG27.Properties.Resources.counter;
            this.picCounter.Location = new System.Drawing.Point(3, 3);
            this.picCounter.Name = "picCounter";
            this.picCounter.Size = new System.Drawing.Size(70, 60);
            this.picCounter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCounter.TabIndex = 8;
            this.picCounter.TabStop = false;
            this.picCounter.Click += new System.EventHandler(this.picCounter_Click);
            // 
            // picFPX
            // 
            this.picFPX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFPX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picFPX.Image = global::AssignmentG27.Properties.Resources.FPX;
            this.picFPX.Location = new System.Drawing.Point(187, 112);
            this.picFPX.Name = "picFPX";
            this.picFPX.Size = new System.Drawing.Size(71, 69);
            this.picFPX.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picFPX.TabIndex = 10;
            this.picFPX.TabStop = false;
            this.picFPX.Click += new System.EventHandler(this.picFPX_Click);
            // 
            // picWechat
            // 
            this.picWechat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picWechat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picWechat.Image = global::AssignmentG27.Properties.Resources.wechat;
            this.picWechat.Location = new System.Drawing.Point(16, 112);
            this.picWechat.Name = "picWechat";
            this.picWechat.Size = new System.Drawing.Size(70, 69);
            this.picWechat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picWechat.TabIndex = 7;
            this.picWechat.TabStop = false;
            this.picWechat.Click += new System.EventHandler(this.picWechat_Click);
            // 
            // picTNG
            // 
            this.picTNG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picTNG.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picTNG.Image = global::AssignmentG27.Properties.Resources.tngwallet;
            this.picTNG.Location = new System.Drawing.Point(103, 112);
            this.picTNG.Name = "picTNG";
            this.picTNG.Size = new System.Drawing.Size(71, 69);
            this.picTNG.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picTNG.TabIndex = 6;
            this.picTNG.TabStop = false;
            this.picTNG.Click += new System.EventHandler(this.picTNG_Click);
            // 
            // picVisa
            // 
            this.picVisa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picVisa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picVisa.Image = global::AssignmentG27.Properties.Resources.visa;
            this.picVisa.Location = new System.Drawing.Point(16, 31);
            this.picVisa.Name = "picVisa";
            this.picVisa.Size = new System.Drawing.Size(85, 60);
            this.picVisa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picVisa.TabIndex = 3;
            this.picVisa.TabStop = false;
            this.picVisa.Click += new System.EventHandler(this.picVisa_Click);
            // 
            // picAlipay
            // 
            this.picAlipay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAlipay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picAlipay.Image = global::AssignmentG27.Properties.Resources.alipay;
            this.picAlipay.Location = new System.Drawing.Point(110, 68);
            this.picAlipay.Name = "picAlipay";
            this.picAlipay.Size = new System.Drawing.Size(134, 34);
            this.picAlipay.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picAlipay.TabIndex = 5;
            this.picAlipay.TabStop = false;
            this.picAlipay.Click += new System.EventHandler(this.picAlipay_Click);
            // 
            // picPayPal
            // 
            this.picPayPal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPayPal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picPayPal.Image = global::AssignmentG27.Properties.Resources.paypal;
            this.picPayPal.Location = new System.Drawing.Point(110, 23);
            this.picPayPal.Name = "picPayPal";
            this.picPayPal.Size = new System.Drawing.Size(134, 36);
            this.picPayPal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picPayPal.TabIndex = 4;
            this.picPayPal.TabStop = false;
            this.picPayPal.Click += new System.EventHandler(this.picPayPal_Click);
            // 
            // lblP
            // 
            this.lblP.AutoSize = true;
            this.lblP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblP.Location = new System.Drawing.Point(386, 267);
            this.lblP.Name = "lblP";
            this.lblP.Size = new System.Drawing.Size(48, 20);
            this.lblP.TabIndex = 8;
            this.lblP.Text = "Price:";
            // 
            // lblDP
            // 
            this.lblDP.AutoSize = true;
            this.lblDP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDP.Location = new System.Drawing.Point(272, 290);
            this.lblDP.Name = "lblDP";
            this.lblDP.Size = new System.Drawing.Size(162, 20);
            this.lblDP.TabIndex = 9;
            this.lblDP.Text = "Discount Percentage:";
            // 
            // lblDA
            // 
            this.lblDA.AutoSize = true;
            this.lblDA.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDA.Location = new System.Drawing.Point(298, 314);
            this.lblDA.Name = "lblDA";
            this.lblDA.Size = new System.Drawing.Size(136, 20);
            this.lblDA.TabIndex = 10;
            this.lblDA.Text = "Discount Amount:";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.Location = new System.Drawing.Point(431, 267);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(0, 20);
            this.lblPrice.TabIndex = 11;
            // 
            // lblDiscountP
            // 
            this.lblDiscountP.AutoSize = true;
            this.lblDiscountP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountP.Location = new System.Drawing.Point(431, 290);
            this.lblDiscountP.Name = "lblDiscountP";
            this.lblDiscountP.Size = new System.Drawing.Size(0, 20);
            this.lblDiscountP.TabIndex = 12;
            // 
            // lblDiscountA
            // 
            this.lblDiscountA.AutoSize = true;
            this.lblDiscountA.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountA.Location = new System.Drawing.Point(431, 314);
            this.lblDiscountA.Name = "lblDiscountA";
            this.lblDiscountA.Size = new System.Drawing.Size(0, 20);
            this.lblDiscountA.TabIndex = 13;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(431, 338);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(0, 20);
            this.lblTotal.TabIndex = 14;
            // 
            // pnlSO
            // 
            this.pnlSO.Controls.Add(this.lstCart);
            this.pnlSO.Controls.Add(this.btnBack);
            this.pnlSO.Controls.Add(this.gbPayment);
            this.pnlSO.Controls.Add(this.lblTotal);
            this.pnlSO.Controls.Add(this.lblDP);
            this.pnlSO.Controls.Add(this.lblDiscountA);
            this.pnlSO.Controls.Add(this.lblT);
            this.pnlSO.Controls.Add(this.lblDiscountP);
            this.pnlSO.Controls.Add(this.lblP);
            this.pnlSO.Controls.Add(this.lblPrice);
            this.pnlSO.Controls.Add(this.lblDA);
            this.pnlSO.Location = new System.Drawing.Point(12, 12);
            this.pnlSO.Name = "pnlSO";
            this.pnlSO.Size = new System.Drawing.Size(776, 426);
            this.pnlSO.TabIndex = 15;
            // 
            // SubmitOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnBack;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlSO);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SubmitOrder";
            this.Text = "SubmitOrder";
            this.gbPayment.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCounter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFPX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picWechat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTNG)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picVisa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAlipay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPayPal)).EndInit();
            this.pnlSO.ResumeLayout(false);
            this.pnlSO.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.ListView lstCart;
        private System.Windows.Forms.Label lblT;
        private System.Windows.Forms.PictureBox picVisa;
        private System.Windows.Forms.PictureBox picPayPal;
        private System.Windows.Forms.PictureBox picAlipay;
        private System.Windows.Forms.PictureBox picTNG;
        private System.Windows.Forms.GroupBox gbPayment;
        private System.Windows.Forms.PictureBox picCounter;
        private System.Windows.Forms.PictureBox picWechat;
        private System.Windows.Forms.PictureBox picFPX;
        private System.Windows.Forms.Label lblCounter;
        private System.Windows.Forms.Label lblP;
        private System.Windows.Forms.Label lblDP;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblDA;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblDiscountP;
        private System.Windows.Forms.Label lblDiscountA;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlSO;
    }
}