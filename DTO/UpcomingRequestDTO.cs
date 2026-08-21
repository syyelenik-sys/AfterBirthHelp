using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class UpcomingRequestDTO
    {
        public string SeekerName { get; set; }
        public string SeekerPhoneNumber { get; set; }
        public string Address { get; set; }
        public string ServiceName { get; set; }
        public string RequestContent { get; set; }
        public DateTime Date { get; set; }
    }
}
