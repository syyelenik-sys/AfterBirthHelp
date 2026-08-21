using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace API.Controllers
{
    public class SeekingServiceController : ApiController
    {
        SeekingServiceBLL seekingServiceBLL = new SeekingServiceBLL();
        [Route("api/SeekingService/SeekerWithMostPendingRequests"), HttpGet]
        public IHttpActionResult SeekerWithMostPendingRequests()
        {
            return Ok(seekingServiceBLL.SeekerWithMostPendingRequests());
        }
    }
}
