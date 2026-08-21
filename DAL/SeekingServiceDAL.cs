using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SeekingServiceDAL
    {
        VolunteerOrganizationEntities DB = new VolunteerOrganizationEntities();
        public List<SeekingServices> GetAllSeekingService()
        {
            return DB.SeekingServices.ToList();
        }
    }
}
