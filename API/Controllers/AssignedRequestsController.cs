using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace API.Controllers
{
    public class AssignedRequestsController : ApiController
    {
        AssignedRequestsBLL assignedRequestsBLL=new AssignedRequestsBLL();
        [Route("api/AssignedRequests/GetAssignedRequestsForVolunteer/{id}"), HttpGet]
        public IHttpActionResult GetAssignedRequestsForVolunteer(int id)
        {
            return Ok(assignedRequestsBLL.GetAssignedRequestsForVolunteer(id));
        }
    }
}
