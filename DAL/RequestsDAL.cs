using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DAL
{
    public class RequestsDAL
    {
        private readonly VolunteerOrganizationEntities DB = new VolunteerOrganizationEntities();

        public List<Requests> GetRequests()
        {
            return DB.Requests.ToList();
        }

        public Requests GetRequestById(int id)
        {
            return DB.Requests.FirstOrDefault(r => r.RequestId == id);
        }

        public (int volunteers, int acceptedRequests) GetVolunteersAndAcceptedRequests(int idService)
        {
            var idServiceParam = new SqlParameter("@idService", SqlDbType.Int) { Value = idService };
            var volunteersParam = new SqlParameter("@volunteers", SqlDbType.Int) { Direction = ParameterDirection.Output };
            var acceptedRequestsParam = new SqlParameter("@acceptedRequests", SqlDbType.Int) { Direction = ParameterDirection.Output };

            DB.Database.ExecuteSqlCommand(
                "EXEC dbo.AmountOfVolunteersAndAcceptedRequestsForService @idService, @volunteers OUTPUT, @acceptedRequests OUTPUT",
                idServiceParam, volunteersParam, acceptedRequestsParam
            );

            int volunteers = volunteersParam.Value != DBNull.Value ? Convert.ToInt32(volunteersParam.Value) : 0;
            int acceptedRequests = acceptedRequestsParam.Value != DBNull.Value ? Convert.ToInt32(acceptedRequestsParam.Value) : 0;

            return (volunteers, acceptedRequests);
        }

        public List<UpcomingRequests> GetUpcomingRequests(int volunteerId)
        {
            var volunteerIdParam = new SqlParameter("@VolunteerId", SqlDbType.Int) { Value = volunteerId };

            return DB.Database.SqlQuery<UpcomingRequests>(
                "EXEC dbo.GetUpcomingRequestsForVolunteer @VolunteerId",
                volunteerIdParam
            ).ToList();
        }
    }
}


