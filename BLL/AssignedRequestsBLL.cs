using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;
namespace BLL
{
    public class AssignedRequestsBLL
    {
        AssignedRequestsDAL assignedRequestsDAL=new AssignedRequestsDAL();

        public List<AssignedRequestsDTO> GetAssignedRequestsForVolunteer(int id)
        {
            return Converters.AssignedRequestsConverter.ConvertToAssignedRequestsDTO(assignedRequestsDAL.GetAssignedRequests().FindAll(x => x.VolunteerId == id));
        }
        public List<AssignedRequestsDTO> GetAllAssignedRequests()
        {
            return Converters.AssignedRequestsConverter.ConvertToAssignedRequestsDTO(assignedRequestsDAL.GetAssignedRequests());
        }

        public AssignedRequests GetAssignedRequestByIdRequest(int id)
        {
            return assignedRequestsDAL.GetAssignedRequests().Find(x=>x.RequestId==id);  
        }


    }
}
