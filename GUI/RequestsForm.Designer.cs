namespace GUI
{
    partial class RequestsForm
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
            this.displaylbl = new System.Windows.Forms.Label();
            this.serviceidbtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.serviceidtxt = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtVolunteerId = new System.Windows.Forms.TextBox();
            this.dgvUpcomingRequests = new System.Windows.Forms.DataGridView();
            this.btnShowUpcomingRequests = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcomingRequests)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.displaylbl);
            this.groupBox1.Controls.Add(this.serviceidbtn);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.serviceidtxt);
            this.groupBox1.Location = new System.Drawing.Point(39, 58);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(238, 275);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Amount of volunteers and accepted requests for service";
            // 
            // displaylbl
            // 
            this.displaylbl.AutoSize = true;
            this.displaylbl.Location = new System.Drawing.Point(84, 190);
            this.displaylbl.Name = "displaylbl";
            this.displaylbl.Size = new System.Drawing.Size(44, 16);
            this.displaylbl.TabIndex = 3;
            this.displaylbl.Text = "label2";
            this.displaylbl.Visible = false;
            // 
            // serviceidbtn
            // 
            this.serviceidbtn.Location = new System.Drawing.Point(74, 137);
            this.serviceidbtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.serviceidbtn.Name = "serviceidbtn";
            this.serviceidbtn.Size = new System.Drawing.Size(67, 26);
            this.serviceidbtn.TabIndex = 4;
            this.serviceidbtn.Text = "Enter";
            this.serviceidbtn.UseVisualStyleBackColor = true;
            this.serviceidbtn.Click += new System.EventHandler(this.serviceidbtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Service id";
            // 
            // serviceidtxt
            // 
            this.serviceidtxt.Location = new System.Drawing.Point(112, 85);
            this.serviceidtxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.serviceidtxt.Name = "serviceidtxt";
            this.serviceidtxt.Size = new System.Drawing.Size(89, 22);
            this.serviceidtxt.TabIndex = 1;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.txtVolunteerId);
            this.groupBox4.Controls.Add(this.dgvUpcomingRequests);
            this.groupBox4.Controls.Add(this.btnShowUpcomingRequests);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Location = new System.Drawing.Point(342, 58);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Size = new System.Drawing.Size(331, 275);
            this.groupBox4.TabIndex = 12;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Show Upcoming Requests";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(77, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Volunteer id";
            // 
            // txtVolunteerId
            // 
            this.txtVolunteerId.Location = new System.Drawing.Point(150, 56);
            this.txtVolunteerId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtVolunteerId.Name = "txtVolunteerId";
            this.txtVolunteerId.Size = new System.Drawing.Size(89, 22);
            this.txtVolunteerId.TabIndex = 6;
            // 
            // dgvUpcomingRequests
            // 
            this.dgvUpcomingRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpcomingRequests.Location = new System.Drawing.Point(0, 137);
            this.dgvUpcomingRequests.Name = "dgvUpcomingRequests";
            this.dgvUpcomingRequests.RowHeadersWidth = 51;
            this.dgvUpcomingRequests.RowTemplate.Height = 24;
            this.dgvUpcomingRequests.Size = new System.Drawing.Size(331, 138);
            this.dgvUpcomingRequests.TabIndex = 5;
            // 
            // btnShowUpcomingRequests
            // 
            this.btnShowUpcomingRequests.Location = new System.Drawing.Point(118, 102);
            this.btnShowUpcomingRequests.Margin = new System.Windows.Forms.Padding(4);
            this.btnShowUpcomingRequests.Name = "btnShowUpcomingRequests";
            this.btnShowUpcomingRequests.Size = new System.Drawing.Size(100, 28);
            this.btnShowUpcomingRequests.TabIndex = 4;
            this.btnShowUpcomingRequests.Text = "Enter";
            this.btnShowUpcomingRequests.UseVisualStyleBackColor = true;
            this.btnShowUpcomingRequests.Click += new System.EventHandler(this.btnShowUpcomingRequests_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 75);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 16);
            this.label5.TabIndex = 2;
            // 
            // RequestsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 360);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "RequestsForm";
            this.Text = "ServiceForm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcomingRequests)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label displaylbl;
        private System.Windows.Forms.Button serviceidbtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox serviceidtxt;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView dgvUpcomingRequests;
        private System.Windows.Forms.Button btnShowUpcomingRequests;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtVolunteerId;
    }
}