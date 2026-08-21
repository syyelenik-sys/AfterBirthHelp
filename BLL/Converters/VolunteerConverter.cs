using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Converters
{
    public class VolunteerConverter
    {
        public static VolunteersDTO ConvertToVolunteersDTO (Volunteers v)
        {
            return new VolunteersDTO()
            {
                VolunteerId = v.VolunteerId,
                Name = v.Name,
                PhoneNumber = v.PhoneNumber,
            };
        }
        public static List<VolunteersDTO> ConvertToVolunteersDTO(List<Volunteers> v)
        {
            return v.Select(x => ConvertToVolunteersDTO(x)).ToList();
        }
    }
}
