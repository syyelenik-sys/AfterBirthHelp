using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DAL;
using DTO;

namespace BLL
{
    public class VolunteerBLL
    {
        VolunteerDAL volunteerDAL = new VolunteerDAL();
      
        public List<Volunteers> GetVolunteers()
        {
            return volunteerDAL.GetVolunteers();
        }
        public Volunteers GetVolunteerById(int id)
        {
            return volunteerDAL.GetVolunteerById(id);
        }


        public Dictionary<string, List<VolunteersDTO>> GetVolunteersPerAddressThisMonth()
        {
            Dictionary<string, List<VolunteersDTO>> result = new Dictionary<string, List<VolunteersDTO>>();

            var allAssignments = new AssignedRequestsBLL().GetAllAssignedRequests();

            foreach (var assignment in allAssignments)
            {
                // Get request details
                var request = new RequestsBLL().GetRequestById(assignment.RequestId ?? 0);
                if (request == null)
                    continue;

                // Filter requests by current month
                if (request.Date.Value.Month != DateTime.Now.Month || request.Date.Value.Year != DateTime.Now.Year)
                    continue;

                // Get address from SeekingService
                var seeker = new SeekingServiceBLL().GetSeekingServiceById(request.SeekingServiceId);
                if (seeker == null || string.IsNullOrWhiteSpace(seeker.Address))
                    continue;

                // Get volunteer details
                var volunteer = new VolunteerBLL().GetVolunteerById(assignment.VolunteerId ?? 0);
                if (volunteer == null)
                    continue;

                var volunteerDTO = new VolunteersDTO
                {
                    VolunteerId = volunteer.VolunteerId,
                    Name = volunteer.Name,
                    PhoneNumber = volunteer.PhoneNumber
                };

                // Add to result
                if (!result.ContainsKey(seeker.Address))
                {
                    result[seeker.Address] = new List<VolunteersDTO>();
                }

                if (!result[seeker.Address].Any(v => v.VolunteerId == volunteer.VolunteerId))
                {
                    result[seeker.Address].Add(volunteerDTO);
                }
            }

            // Order by address
            return result.OrderBy(kv => kv.Key)
                         .ToDictionary(kv => kv.Key, kv => kv.Value);
        }

        public int GetRemainingMonthlyHoursForVolunteer(int volunteerId)
        {
            return volunteerDAL.GetRemainingMonthlyHoursForVolunteer(volunteerId);
        }

        public (int idVolunteer, string name, string phone) GetVolunteerWithMostRemainingHoursForService(int serviceId)
        {
            return volunteerDAL.GetVolunteerWithMostRemainingHoursForService(serviceId);
        }


        public (int totalHours, double avgHours) GetVolunteerMonthlyHours(int volunteerId)
        {
            return volunteerDAL.GetVolunteerMonthlyHours(volunteerId);
        }
    }



}
