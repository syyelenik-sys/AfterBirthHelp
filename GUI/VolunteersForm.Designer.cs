namespace GUI
{
    partial class VolunteersForm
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
            this.lblRemainingHours = new System.Windows.Forms.Label();
            this.volunteeridbtn = new System.Windows.Forms.Button();
            this.serviceidtxt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.serviceidbtn = new System.Windows.Forms.Button();
            this.topvolunteerlbl = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtVolunteerId = new System.Windows.Forms.TextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btnCountVolunteerHoursThisMonth = new System.Windows.Forms.Button();
            this.lblVolunteerSummary = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRemainingHours
            // 
            this.lblRemainingHours.AutoSize = true;
            this.lblRemainingHours.Location = new System.Drawing.Point(92, 92);
            this.lblRemainingHours.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRemainingHours.Name = "lblRemainingHours";
            this.lblRemainingHours.Size = new System.Drawing.Size(44, 16);
            this.lblRemainingHours.TabIndex = 2;
            this.lblRemainingHours.Text = "label2";
            this.lblRemainingHours.Visible = false;
            // 
            // volunteeridbtn
            // 
            this.volunteeridbtn.Location = new System.Drawing.Point(66, 39);
            this.volunteeridbtn.Margin = new System.Windows.Forms.Padding(4);
            this.volunteeridbtn.Name = "volunteeridbtn";
            this.volunteeridbtn.Size = new System.Drawing.Size(100, 28);
            this.volunteeridbtn.TabIndex = 3;
            this.volunteeridbtn.Text = "Enter";
            this.volunteeridbtn.UseVisualStyleBackColor = true;
            this.volunteeridbtn.Click += new System.EventHandler(this.volunteeridbtn_Click_1);
            // 
            // serviceidtxt
            // 
            this.serviceidtxt.Location = new System.Drawing.Point(1005, 46);
            this.serviceidtxt.Margin = new System.Windows.Forms.Padding(4);
            this.serviceidtxt.Name = "serviceidtxt";
            this.serviceidtxt.Size = new System.Drawing.Size(132, 22);
            this.serviceidtxt.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(897, 49);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Service id";
            // 
            // serviceidbtn
            // 
            this.serviceidbtn.Location = new System.Drawing.Point(76, 37);
            this.serviceidbtn.Margin = new System.Windows.Forms.Padding(4);
            this.serviceidbtn.Name = "serviceidbtn";
            this.serviceidbtn.Size = new System.Drawing.Size(100, 28);
            this.serviceidbtn.TabIndex = 6;
            this.serviceidbtn.Text = "Enter";
            this.serviceidbtn.UseVisualStyleBackColor = true;
            this.serviceidbtn.Click += new System.EventHandler(this.serviceidbtn_Click);
            // 
            // topvolunteerlbl
            // 
            this.topvolunteerlbl.AutoSize = true;
            this.topvolunteerlbl.Location = new System.Drawing.Point(107, 97);
            this.topvolunteerlbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.topvolunteerlbl.Name = "topvolunteerlbl";
            this.topvolunteerlbl.Size = new System.Drawing.Size(44, 16);
            this.topvolunteerlbl.TabIndex = 7;
            this.topvolunteerlbl.Text = "label3";
            this.topvolunteerlbl.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.topvolunteerlbl);
            this.groupBox1.Controls.Add(this.serviceidbtn);
            this.groupBox1.Location = new System.Drawing.Point(900, 120);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(246, 289);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Volunteer with the most remaining hours for service";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.volunteeridbtn);
            this.groupBox2.Controls.Add(this.lblRemainingHours);
            this.groupBox2.Location = new System.Drawing.Point(263, 120);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(228, 294);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Volunteer\'s remaining monthly hours";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(422, 55);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Volunteer id";
            // 
            // txtVolunteerId
            // 
            this.txtVolunteerId.Location = new System.Drawing.Point(520, 49);
            this.txtVolunteerId.Margin = new System.Windows.Forms.Padding(4);
            this.txtVolunteerId.Name = "txtVolunteerId";
            this.txtVolunteerId.Size = new System.Drawing.Size(132, 22);
            this.txtVolunteerId.TabIndex = 3;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btnCountVolunteerHoursThisMonth);
            this.groupBox5.Controls.Add(this.lblVolunteerSummary);
            this.groupBox5.Location = new System.Drawing.Point(511, 120);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox5.Size = new System.Drawing.Size(228, 294);
            this.groupBox5.TabIndex = 12;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Count Volunteer Hours This Month";
            // 
            // btnCountVolunteerHoursThisMonth
            // 
            this.btnCountVolunteerHoursThisMonth.Location = new System.Drawing.Point(66, 39);
            this.btnCountVolunteerHoursThisMonth.Margin = new System.Windows.Forms.Padding(4);
            this.btnCountVolunteerHoursThisMonth.Name = "btnCountVolunteerHoursThisMonth";
            this.btnCountVolunteerHoursThisMonth.Size = new System.Drawing.Size(100, 28);
            this.btnCountVolunteerHoursThisMonth.TabIndex = 3;
            this.btnCountVolunteerHoursThisMonth.Text = "Enter";
            this.btnCountVolunteerHoursThisMonth.UseVisualStyleBackColor = true;
            this.btnCountVolunteerHoursThisMonth.Click += new System.EventHandler(this.btnCountVolunteerHoursThisMonth_Click_1);
            // 
            // lblVolunteerSummary
            // 
            this.lblVolunteerSummary.AutoSize = true;
            this.lblVolunteerSummary.Location = new System.Drawing.Point(92, 92);
            this.lblVolunteerSummary.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVolunteerSummary.Name = "lblVolunteerSummary";
            this.lblVolunteerSummary.Size = new System.Drawing.Size(44, 16);
            this.lblVolunteerSummary.TabIndex = 2;
            this.lblVolunteerSummary.Text = "label2";
            this.lblVolunteerSummary.Visible = false;
            // 
            // VolunteersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1359, 554);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.serviceidtxt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtVolunteerId);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "VolunteersForm";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblRemainingHours;
        private System.Windows.Forms.Button volunteeridbtn;
        private System.Windows.Forms.TextBox serviceidtxt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button serviceidbtn;
        private System.Windows.Forms.Label topvolunteerlbl;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtVolunteerId;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnCountVolunteerHoursThisMonth;
        private System.Windows.Forms.Label lblVolunteerSummary;
    }
}

