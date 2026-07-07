namespace Parking_Ticket_Simulator
{
    partial class Form1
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
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.makeBox = new System.Windows.Forms.TextBox();
            this.modelBox = new System.Windows.Forms.TextBox();
            this.colorBox = new System.Windows.Forms.TextBox();
            this.licenseBox = new System.Windows.Forms.TextBox();
            this.officerBadgeBox = new System.Windows.Forms.TextBox();
            this.officerNameBox = new System.Windows.Forms.TextBox();
            this.minutesParkedBox = new System.Windows.Forms.TextBox();
            this.minutesPurchasedBox = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.licenseBox);
            this.groupBox1.Controls.Add(this.colorBox);
            this.groupBox1.Controls.Add(this.modelBox);
            this.groupBox1.Controls.Add(this.makeBox);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(367, 173);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Car Info";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.officerNameBox);
            this.groupBox2.Controls.Add(this.officerBadgeBox);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(404, 22);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(384, 163);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Police Officer Info";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.minutesPurchasedBox);
            this.groupBox3.Controls.Add(this.minutesParkedBox);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Location = new System.Drawing.Point(12, 230);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(776, 172);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Parking Info";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(199, 415);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(419, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Check This Car For a Parking Violation";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Make";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Model:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Color:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "License:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Name:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 97);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Badge Number:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(17, 52);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Minutes Purchased";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(17, 94);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 13);
            this.label8.TabIndex = 2;
            this.label8.Text = "Minutes Parked:";
            // 
            // makeBox
            // 
            this.makeBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.makeBox.Location = new System.Drawing.Point(91, 18);
            this.makeBox.Name = "makeBox";
            this.makeBox.Size = new System.Drawing.Size(100, 20);
            this.makeBox.TabIndex = 4;
            // 
            // modelBox
            // 
            this.modelBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.modelBox.Location = new System.Drawing.Point(91, 51);
            this.modelBox.Name = "modelBox";
            this.modelBox.Size = new System.Drawing.Size(100, 20);
            this.modelBox.TabIndex = 5;
            // 
            // colorBox
            // 
            this.colorBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.colorBox.Location = new System.Drawing.Point(91, 93);
            this.colorBox.Name = "colorBox";
            this.colorBox.Size = new System.Drawing.Size(100, 20);
            this.colorBox.TabIndex = 6;
            // 
            // licenseBox
            // 
            this.licenseBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.licenseBox.Location = new System.Drawing.Point(91, 128);
            this.licenseBox.Name = "licenseBox";
            this.licenseBox.Size = new System.Drawing.Size(100, 20);
            this.licenseBox.TabIndex = 7;
            // 
            // officerBadgeBox
            // 
            this.officerBadgeBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.officerBadgeBox.Location = new System.Drawing.Point(114, 95);
            this.officerBadgeBox.Name = "officerBadgeBox";
            this.officerBadgeBox.Size = new System.Drawing.Size(100, 20);
            this.officerBadgeBox.TabIndex = 5;
            // 
            // officerNameBox
            // 
            this.officerNameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.officerNameBox.Location = new System.Drawing.Point(114, 26);
            this.officerNameBox.Name = "officerNameBox";
            this.officerNameBox.Size = new System.Drawing.Size(100, 20);
            this.officerNameBox.TabIndex = 6;
            // 
            // minutesParkedBox
            // 
            this.minutesParkedBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.minutesParkedBox.Location = new System.Drawing.Point(187, 92);
            this.minutesParkedBox.Name = "minutesParkedBox";
            this.minutesParkedBox.Size = new System.Drawing.Size(100, 20);
            this.minutesParkedBox.TabIndex = 5;
            // 
            // minutesPurchasedBox
            // 
            this.minutesPurchasedBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.minutesPurchasedBox.Location = new System.Drawing.Point(187, 50);
            this.minutesPurchasedBox.Name = "minutesPurchasedBox";
            this.minutesPurchasedBox.Size = new System.Drawing.Size(100, 20);
            this.minutesPurchasedBox.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Parking Ticket Simulator";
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
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox licenseBox;
        private System.Windows.Forms.TextBox colorBox;
        private System.Windows.Forms.TextBox modelBox;
        private System.Windows.Forms.TextBox makeBox;
        private System.Windows.Forms.TextBox officerNameBox;
        private System.Windows.Forms.TextBox officerBadgeBox;
        private System.Windows.Forms.TextBox minutesPurchasedBox;
        private System.Windows.Forms.TextBox minutesParkedBox;
    }
}

