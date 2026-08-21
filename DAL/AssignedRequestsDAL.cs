using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AssignedRequestsDAL
    {
        VolunteerOrganizationEntities DB = new VolunteerOrganizationEntities();
        public List<AssignedRequests> GetAssignedRequests()
        {
            return DB.AssignedRequests.ToList();
        }
    }
}
