using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class ServiceBLL
    {
        private ServiceDAL serviceDAL = new ServiceDAL();
        public bool CheckIfServiceHasSufficientHours(int serviceId, int month, int year)
        {
            return serviceDAL.CheckIfServiceHasSufficientHours(serviceId, month, year);
        }

        public int GetExclusiveServiceCount(int volunteerId)
        {
            return serviceDAL.GetUniqueServiceCountForVolunteer(volunteerId);
        }
    }
}
