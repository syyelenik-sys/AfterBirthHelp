using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Converters
{
    public class SeekingServiceConverter
    {
        public static SeekingServiceDTO ConvertToSeekingServiceDTO(SeekingServices s)
        {
            return new SeekingServiceDTO()
            {
                SeekingServiceId = s.SeekingServiceId,
                Name = s.Name,
                PhoneNumber = s.PhoneNumber,
                Address = s.Address,
            };
        }
        public static List<SeekingServiceDTO> ConvertToSeekingServiceDTO(List<SeekingServices> s)
        {
            return s.Select(x => ConvertToSeekingServiceDTO(x)).ToList();
        }
    }
}
