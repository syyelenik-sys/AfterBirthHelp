using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class RequestsDTO
    {
        public int RequestId { get; set; }
        public int SeekingServiceId { get; set; }
        public string RequestContent { get; set; }
        public string RequestStatus { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public int ServiceId { get; set; }
        public Nullable<int> NumberOfHours { get; set; }

    }
}
