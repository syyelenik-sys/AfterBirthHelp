namespace GUI
{
    partial class ServiceForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtServiceId = new System.Windows.Forms.TextBox();
            this.dtpMonth = new System.Windows.Forms.DateTimePicker();
            this.btnCheckHours = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblsufficienthours = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblUniqueCount = new System.Windows.Forms.Label();
            this.btnCheckUniqueServices = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtVolunteerId = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Service Id:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Date:";
            // 
            // txtServiceId
            // 
            this.txtServiceId.Location = new System.Drawing.Point(93, 56);
            this.txtServiceId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtServiceId.Name = "txtServiceId";
            this.txtServiceId.Size = new System.Drawing.Size(89, 22);
            this.txtServiceId.TabIndex = 3;
            // 
            // dtpMonth
            // 
            this.dtpMonth.Location = new System.Drawing.Point(66, 102);
            this.dtpMonth.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpMonth.Name = "dtpMonth";
            this.dtpMonth.Size = new System.Drawing.Size(178, 22);
            this.dtpMonth.TabIndex = 4;
            // 
            // btnCheckHours
            // 
            this.btnCheckHours.Location = new System.Drawing.Point(66, 149);
            this.btnCheckHours.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCheckHours.Name = "btnCheckHours";
            this.btnCheckHours.Size = new System.Drawing.Size(129, 34);
            this.btnCheckHours.TabIndex = 5;
            this.btnCheckHours.Text = "Enter";
            this.btnCheckHours.UseVisualStyleBackColor = true;
            this.btnCheckHours.Click += new System.EventHandler(this.btnCheckHours_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblsufficienthours);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnCheckHours);
            this.groupBox1.Controls.Add(this.txtServiceId);
            this.groupBox1.Controls.Add(this.dtpMonth);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(53, 42);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(265, 263);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Check If Service Has Sufficient Hours";
            // 
            // lblsufficienthours
            // 
            this.lblsufficienthours.AutoSize = true;
            this.lblsufficienthours.Location = new System.Drawing.Point(105, 213);
            this.lblsufficienthours.Name = "lblsufficienthours";
            this.lblsufficienthours.Size = new System.Drawing.Size(44, 16);
            this.lblsufficienthours.TabIndex = 6;
            this.lblsufficienthours.Text = "label3";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.txtVolunteerId);
            this.groupBox3.Controls.Add(this.lblUniqueCount);
            this.groupBox3.Controls.Add(this.btnCheckUniqueServices);
            this.groupBox3.Location = new System.Drawing.Point(404, 42);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Size = new System.Drawing.Size(232, 289);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Unique Service Count For Volunteer";
            // 
            // lblUniqueCount
            // 
            this.lblUniqueCount.AutoSize = true;
            this.lblUniqueCount.Location = new System.Drawing.Point(85, 213);
            this.lblUniqueCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUniqueCount.Name = "lblUniqueCount";
            this.lblUniqueCount.Size = new System.Drawing.Size(44, 16);
            this.lblUniqueCount.TabIndex = 5;
            this.lblUniqueCount.Text = "label4";
            this.lblUniqueCount.Visible = false;
            // 
            // btnCheckUniqueServices
            // 
            this.btnCheckUniqueServices.Location = new System.Drawing.Point(59, 145);
            this.btnCheckUniqueServices.Margin = new System.Windows.Forms.Padding(4);
            this.btnCheckUniqueServices.Name = "btnCheckUniqueServices";
            this.btnCheckUniqueServices.Size = new System.Drawing.Size(100, 28);
            this.btnCheckUniqueServices.TabIndex = 4;
            this.btnCheckUniqueServices.Text = "Enter";
            this.btnCheckUniqueServices.UseVisualStyleBackColor = true;
            this.btnCheckUniqueServices.Click += new System.EventHandler(this.btnCheckUniqueServices_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 62);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Volunteer id";
            // 
            // txtVolunteerId
            // 
            this.txtVolunteerId.Location = new System.Drawing.Point(93, 62);
            this.txtVolunteerId.Margin = new System.Windows.Forms.Padding(4);
            this.txtVolunteerId.Name = "txtVolunteerId";
            this.txtVolunteerId.Size = new System.Drawing.Size(132, 22);
            this.txtVolunteerId.TabIndex = 7;
            // 
            // ServiceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 360);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ServiceForm";
            this.Text = "ServiceForm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtServiceId;
        private System.Windows.Forms.DateTimePicker dtpMonth;
        private System.Windows.Forms.Button btnCheckHours;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblsufficienthours;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblUniqueCount;
        private System.Windows.Forms.Button btnCheckUniqueServices;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtVolunteerId;
    }
}