using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace API.Controllers
{
    public class VolunteerController : ApiController
    {
        VolunteerBLL volunteerBLL = new VolunteerBLL();
        [Route("api/Volunteer/GetVolunteersPerAddressThisMonth"), HttpGet]
        public IHttpActionResult GetVolunteersPerAddressThisMonth()
        {
            return Ok(volunteerBLL.GetVolunteersPerAddressThisMonth());
        }
    }
}