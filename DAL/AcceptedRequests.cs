using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AcceptedRequests
    {
        public string volunteerName { get; set; }
        public string seekingServiceName { get; set; }
        public DateTime requestDate { get; set; }
        public string RequestContent { get; set; }
    }
}
