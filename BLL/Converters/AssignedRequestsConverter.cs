using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace BLL.Converters
{
    public class AssignedRequestsConverter
    {
        public static AssignedRequestsDTO ConvertToAssignedRequestsDTO(AssignedRequests ar)
        {
            return new AssignedRequestsDTO()
            {
                AssignmentId = ar.AssignmentId,
                RequestId = ar.RequestId,
                VolunteerId = ar.VolunteerId,
            };
        }
        public static List<AssignedRequestsDTO> ConvertToAssignedRequestsDTO(List<AssignedRequests> ar)
        {
            return ar.Select(x => ConvertToAssignedRequestsDTO(x)).ToList();
        }
    }
}

