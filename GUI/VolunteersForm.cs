using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class VolunteersForm : Form
    {
        VolunteerBLL volunteerBLL = new VolunteerBLL();
        public VolunteersForm()
        {
            InitializeComponent();
        }

        private void serviceidbtn_Click(object sender, EventArgs e)
        {
            int id = int.Parse(serviceidtxt.Text);
            var result=volunteerBLL.GetVolunteerWithMostRemainingHoursForService(id);
            topvolunteerlbl.Text = $"Volunteer with the most hours left for this service: {result.name},{result.phone}";
        }

        private void volunteeridbtn_Click_1(object sender, EventArgs e)
        {
            int id = int.Parse(txtVolunteerId.Text);
            int hours = volunteerBLL.GetRemainingMonthlyHoursForVolunteer(id);
            lblRemainingHours.Text = $"Remaining hours: {hours}";
            lblRemainingHours.Visible = true;
        }

        private void btnCountVolunteerHoursThisMonth_Click_1(object sender, EventArgs e)
        {
            int volunteerId = Convert.ToInt32(txtVolunteerId.Text);

            VolunteerBLL logic = new VolunteerBLL();
            var result = logic.GetVolunteerMonthlyHours(volunteerId);

            int totalHours = result.totalHours;
            double avgHours = result.avgHours;
            lblVolunteerSummary.Text =
                $"סה\"כ שעות שתרם החודש: {totalHours}\n" +
                $"ממוצע כללי לשירותים החודש: {Math.Round(avgHours, 2)}";
        }

    }
}
