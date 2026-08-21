using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL;


namespace BLL
{
    public class RequestsBLL
    {
        RequestsDAL requestsDAL=new RequestsDAL();
        SeekingServiceBLL seekingServiceBLL = new SeekingServiceBLL();
        AssignedRequestsBLL assignedRequestsBLL = new AssignedRequestsBLL();
        VolunteerBLL volunteersBLL=new VolunteerBLL();
        RequestsBLL requestsBLL = new RequestsBLL();
        public List<Requests> GetRequests()
        {
            return requestsDAL.GetRequests();
        }

        public RequestsDTO GetRequestById(int id)
        {
            return Converters.RequestsConverter.ConvertToRequestsDTO(
                requestsDAL.GetRequests().FirstOrDefault(r => r.RequestId == id));
        }

        public IDictionary<int, List<RequestsDTO>> GetPendingRequestsPerSeeker() 
        {
            IDictionary<int, List<RequestsDTO>> dic = new Dictionary<int, List<RequestsDTO>>();
            List <Requests> requests = new List<Requests>();
            foreach (SeekingServices item in seekingServiceBLL.GetAllSeekingService())
            {
                foreach(Requests r in GetRequests())
                {
                    if (r.SeekingServiceId == item.SeekingServiceId && r.RequestStatus == "Pending")
                        requests.Add(r);
                }
                dic.Add(item.SeekingServiceId, Converters.RequestsConverter.ConvertToRequestsDTO(requests));
            }
            return dic;
        }
        public int GetCountPendingRequestsByIdSeeker(int id)
        {
            return GetRequests().Count(x => x.SeekingServiceId == id && x.RequestStatus.Equals("pending"));
        }
        public List<AcceptedRequests> InformationForAcceptedRequests()
        {
            List<AcceptedRequests> acceptedRequests = new List<AcceptedRequests>();
            foreach (Requests req in GetRequests())
            {
                if (req.RequestStatus == "accepted")
                {
                    AcceptedRequests a = new AcceptedRequests();
                    a.volunteerName = volunteersBLL.GetVolunteerById((int)assignedRequestsBLL.GetAssignedRequestByIdRequest(req.RequestId).VolunteerId).Name;
                    a.seekingServiceName = seekingServiceBLL.GetAllSeekingService().Find(x => x.SeekingServiceId == req.SeekingServiceId).Name;
                    a.requestDate = (DateTime)req.Date;
                    a.RequestContent = req.RequestContent;
                    acceptedRequests.Add(a);
                }
            }
            return acceptedRequests;
        }

        public SortedDictionary<DateTime?, string> GetRequestsForMostFrequentSeekerByVolunteer(int volunteerId)
        {
            var result = new SortedDictionary<DateTime?, string>();

            // Step 1: Get all assigned requests for this volunteer
            var allAssignments = assignedRequestsBLL.GetAssignedRequestsForVolunteer(volunteerId);

            // Step 2: Load related requests using RequestId from DTOs
            var allRequests = allAssignments
                .Select(a => requestsBLL.GetRequestById(a.RequestId.Value))
                .Where(r => r != null && r.RequestStatus == "accepted")
                .ToList();

            // Step 3: Group by SeekingServiceId to find the most frequent one
            var mostFrequentSeekerGroup = allRequests
                .GroupBy(r => r.SeekingServiceId)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            if (mostFrequentSeekerGroup == null)
                return result;

            int mostFrequentSeekerId = mostFrequentSeekerGroup.Key;
            string seekerName = seekingServiceBLL.GetSeekingServiceById(mostFrequentSeekerId)?.Name ?? "Unknown";

            // Step 4: Fill the sorted dictionary with request data, ordered by date
            foreach (var req in mostFrequentSeekerGroup.OrderBy(r => r.Date))
            {
                if (req.Date != null && !result.ContainsKey(req.Date))
                {
                    result.Add(req.Date, $"תוכן בקשה: {req.RequestContent}, מבקש: {seekerName}");
                }
            }
            return result;
        }


        public Dictionary<string, List<RequestsDTO>> GetUpcomingRequestsPerVolunteer()
        {
            Dictionary<string, List<RequestsDTO>> result = new Dictionary<string, List<RequestsDTO>>();
            List<Volunteers> allVolunteers = volunteersBLL.GetVolunteers();

            foreach (var volunteer in allVolunteers)
            {
                // קבלת כל השיבוצים של המתנדב
                var assignedRequests = assignedRequestsBLL.GetAssignedRequestsForVolunteer(volunteer.VolunteerId);

                // סינון בקשות לפי תאריך עתידי וסטטוס מאושר
                var upcomingRequests = assignedRequests
                    .Select(a => requestsBLL.GetRequestById(a.RequestId ?? 0))
                    .Where(r => r != null && r.Date > DateTime.Now && r.RequestStatus == "accepted")
                    .OrderBy(r => r.Date)
                    .ToList();
                if (upcomingRequests.Any())
                {
                    result[volunteer.Name] = upcomingRequests;
                }
            }
            // מיון לפי שם מתנדב
            return result.OrderBy(kv => kv.Key)
                         .ToDictionary(kv => kv.Key, kv => kv.Value);
        }

        public (int volunteers,int acceptedRequests) GetVolunteersAndAcceptedRequests(int idService)
        {
            return requestsDAL.GetVolunteersAndAcceptedRequests(idService);
        }


        public List<UpcomingRequestDTO> GetUpcomingRequests(int volunteerId)
        {
            var rawList = requestsDAL.GetUpcomingRequests(volunteerId);
            return Converters.UpcomingRequestConverter.ConvertToDTOList(rawList);
        }


    }
}
