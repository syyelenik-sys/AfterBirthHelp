using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Converters
{
    public class RequestsConverter
    {
        public static RequestsDTO ConvertToRequestsDTO(Requests r)
        {
            return new RequestsDTO()
            {
                RequestId = r.RequestId,
                SeekingServiceId = r.SeekingServiceId,
                RequestContent = r.RequestContent,
                RequestStatus=r.RequestStatus,
                Date = r.Date,
                ServiceId = r.ServiceId,
                NumberOfHours = r.NumberOfHours,
            };
        }
        public static List<RequestsDTO> ConvertToRequestsDTO(List<Requests> r)
        {
            return r.Select(x => ConvertToRequestsDTO(x)).ToList();
        }
    }
}
