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
    public partial class ServiceForm : Form
    {
        public ServiceForm()
        {
            InitializeComponent();
        }

        private void btnCheckHours_Click(object sender, EventArgs e)
        {
            int serviceId = Convert.ToInt32(txtServiceId.Text);
            int month = dtpMonth.Value.Month;
            int year = dtpMonth.Value.Year;

            ServiceBLL logic = new ServiceBLL();
            bool isSufficient = logic.CheckIfServiceHasSufficientHours(serviceId, month, year);

            if (isSufficient)
                lblsufficienthours.Text="Service has sufficient hours.";
            else
                lblsufficienthours.Text = "Service does not have sufficient hours.";
        }

        private void btnCheckUniqueServices_Click(object sender, EventArgs e)
        {
            int volunteerId = Convert.ToInt32(txtVolunteerId.Text);

            ServiceBLL logic = new ServiceBLL();
            int count = logic.GetExclusiveServiceCount(volunteerId);

            lblUniqueCount.Text = $"The volunteer has {count} unique services that only he provides.";        
        }
    }
}
