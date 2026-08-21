using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class RequestsForm : Form
    {
        RequestsBLL requestsBLL = new RequestsBLL();
        public RequestsForm()
        {
            InitializeComponent();
        }

        private void serviceidbtn_Click(object sender, EventArgs e)
        {
            int id = int.Parse(serviceidtxt.Text);
            var results = requestsBLL.GetVolunteersAndAcceptedRequests(id);
            displaylbl.Text = $"Number of volunteers for service: {results.volunteers}, number of accepted requests for service:{results.acceptedRequests}";
            displaylbl.Visible = true;
        }

        private void btnShowUpcomingRequests_Click(object sender, EventArgs e)
        {
            try
            {
                int volunteerId = Convert.ToInt32(txtVolunteerId.Text);

                var upcomingRequests = requestsBLL.GetUpcomingRequests(volunteerId);

                dgvUpcomingRequests.DataSource = upcomingRequests;
                dgvUpcomingRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvUpcomingRequests.Columns["SeekerName"].HeaderText = "שם נכה";
                dgvUpcomingRequests.Columns["SeekerPhoneNumber"].HeaderText = "טלפון";
                dgvUpcomingRequests.Columns["Address"].HeaderText = "כתובת";
                dgvUpcomingRequests.Columns["ServiceName"].HeaderText = "שירות";
                dgvUpcomingRequests.Columns["RequestContent"].HeaderText = "תוכן בקשה";
                dgvUpcomingRequests.Columns["Date"].HeaderText = "תאריך";
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בעת טעינת הבקשות: " + ex.Message);
            }
        }
    }
}
