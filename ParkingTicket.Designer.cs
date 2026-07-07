namespace Parking_Ticket_Simulator
{
    partial class ParkingTicket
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.makeTextbox = new System.Windows.Forms.Label();
            this.colorTextbox = new System.Windows.Forms.TextBox();
            this.licenseTextbox = new System.Windows.Forms.TextBox();
            this.modelTextbox = new System.Windows.Forms.TextBox();
            this.officerNametextbox = new System.Windows.Forms.TextBox();
            this.officerBadgetextbox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.minutesPurchasedtextbox = new System.Windows.Forms.TextBox();
            this.minutesParkedtextbox = new System.Windows.Forms.TextBox();
            this.finetextbox = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.modelTextbox);
            this.groupBox1.Controls.Add(this.licenseTextbox);
            this.groupBox1.Controls.Add(this.colorTextbox);
            this.groupBox1.Controls.Add(this.makeTextbox);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 38);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(339, 124);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Issued For This Car";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.officerBadgetextbox);
            this.groupBox2.Controls.Add(this.officerNametextbox);
            this.groupBox2.Location = new System.Drawing.Point(12, 168);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(339, 128);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Issuing Officer";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.finetextbox);
            this.groupBox3.Controls.Add(this.minutesParkedtextbox);
            this.groupBox3.Controls.Add(this.minutesPurchasedtextbox);
            this.groupBox3.Location = new System.Drawing.Point(12, 302);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(339, 114);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Violation INfo";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Make:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Model";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Color";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "License:";
            // 
            // makeTextbox
            // 
            this.makeTextbox.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.makeTextbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.makeTextbox.Location = new System.Drawing.Point(53, 25);
            this.makeTextbox.Name = "makeTextbox";
            this.makeTextbox.Size = new System.Drawing.Size(100, 14);
            this.makeTextbox.TabIndex = 5;
            // 
            // colorTextbox
            // 
            this.colorTextbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.colorTextbox.Location = new System.Drawing.Point(53, 72);
            this.colorTextbox.Name = "colorTextbox";
            this.colorTextbox.Size = new System.Drawing.Size(100, 20);
            this.colorTextbox.TabIndex = 7;
            // 
            // licenseTextbox
            // 
            this.licenseTextbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.licenseTextbox.Location = new System.Drawing.Point(53, 98);
            this.licenseTextbox.Name = "licenseTextbox";
            this.licenseTextbox.Size = new System.Drawing.Size(100, 20);
            this.licenseTextbox.TabIndex = 8;
            // 
            // modelTextbox
            // 
            this.modelTextbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.modelTextbox.Location = new System.Drawing.Point(53, 46);
            this.modelTextbox.Name = "modelTextbox";
            this.modelTextbox.Size = new System.Drawing.Size(100, 20);
            this.modelTextbox.TabIndex = 9;
            // 
            // officerNametextbox
            // 
            this.officerNametextbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.officerNametextbox.Location = new System.Drawing.Point(93, 32);
            this.officerNametextbox.Name = "officerNametextbox";
            this.officerNametextbox.Size = new System.Drawing.Size(100, 20);
            this.officerNametextbox.TabIndex = 9;
            // 
            // officerBadgetextbox
            // 
            this.officerBadgetextbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.officerBadgetextbox.Location = new System.Drawing.Point(93, 83);
            this.officerBadgetextbox.Name = "officerBadgetextbox";
            this.officerBadgetextbox.Size = new System.Drawing.Size(100, 20);
            this.officerBadgetextbox.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(49, 39);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Name:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 85);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Badge Number";
            // 
            // minutesPurchasedtextbox
            // 
            this.minutesPurchasedtextbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.minutesPurchasedtextbox.Location = new System.Drawing.Point(175, 19);
            this.minutesPurchasedtextbox.Name = "minutesPurchasedtextbox";
            this.minutesPurchasedtextbox.Size = new System.Drawing.Size(100, 20);
            this.minutesPurchasedtextbox.TabIndex = 9;
            // 
            // minutesParkedtextbox
            // 
            this.minutesParkedtextbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.minutesParkedtextbox.Location = new System.Drawing.Point(175, 45);
            this.minutesParkedtextbox.Name = "minutesParkedtextbox";
            this.minutesParkedtextbox.Size = new System.Drawing.Size(100, 20);
            this.minutesParkedtextbox.TabIndex = 10;
            // 
            // finetextbox
            // 
            this.finetextbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.finetextbox.Location = new System.Drawing.Point(175, 71);
            this.finetextbox.Name = "finetextbox";
            this.finetextbox.Size = new System.Drawing.Size(100, 20);
            this.finetextbox.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(18, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "Minutes Purchased";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(19, 52);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 13);
            this.label9.TabIndex = 13;
            this.label9.Text = "Minutes Parked";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(24, 78);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(30, 13);
            this.label10.TabIndex = 14;
            this.label10.Text = "Fine:";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(130, 422);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ParkingTicket
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(363, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "ParkingTicket";
            this.Text = "ParkingTicket";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox modelTextbox;
        private System.Windows.Forms.TextBox licenseTextbox;
        private System.Windows.Forms.TextBox colorTextbox;
        private System.Windows.Forms.Label makeTextbox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox officerBadgetextbox;
        private System.Windows.Forms.TextBox officerNametextbox;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox finetextbox;
        private System.Windows.Forms.TextBox minutesParkedtextbox;
        private System.Windows.Forms.TextBox minutesPurchasedtextbox;
        private System.Windows.Forms.Button btnClose;
    }
}