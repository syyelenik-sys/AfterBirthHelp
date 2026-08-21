using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL.Converters
{
    public static class UpcomingRequestConverter
    {
        public static UpcomingRequestDTO ConvertToDTO(UpcomingRequests r)
        {
            return new UpcomingRequestDTO
            {
                SeekerName = r.SeekerName,
                SeekerPhoneNumber = r.SeekerPhoneNumber,
                Address = r.Address,
                ServiceName = r.ServiceName,
                RequestContent = r.RequestContent,
                Date = r.Date
            };
        }

        public static List<UpcomingRequestDTO> ConvertToDTOList(List<UpcomingRequests> list)
        {
            return list.Select(ConvertToDTO).ToList();
        }
    }
}
