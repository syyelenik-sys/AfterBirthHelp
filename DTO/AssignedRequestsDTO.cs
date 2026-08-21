using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class AssignedRequestsDTO
    {
        public int AssignmentId { get; set; }
        public Nullable<int> RequestId { get; set; }
        public Nullable<int> VolunteerId { get; set; }
    }
}
