using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace BLL
{
    public class SeekingServiceBLL
    {
        SeekingServiceDAL seekingServiceDAL=new SeekingServiceDAL();
        RequestsBLL requestsBLL=new RequestsBLL();
        public List<SeekingServices> GetAllSeekingService()
        {
            return seekingServiceDAL.GetAllSeekingService();
        }

        public SeekingServiceDTO GetSeekingServiceById(int id)
        {
            return Converters.SeekingServiceConverter.ConvertToSeekingServiceDTO(
                seekingServiceDAL.GetAllSeekingService().FirstOrDefault(x => x.SeekingServiceId == id));
        }

        public SeekingServiceDTO SeekerWithMostPendingRequests()
        {
            int countPendingRequests = 0;
            SeekingServices ss=new SeekingServices();
            foreach (SeekingServices item in seekingServiceDAL.GetAllSeekingService())
            {
                if (requestsBLL.GetCountPendingRequestsByIdSeeker(item.SeekingServiceId)> countPendingRequests)
                {
                    countPendingRequests = requestsBLL.GetCountPendingRequestsByIdSeeker(item.SeekingServiceId);
                    ss = item;
                }
            }
            return Converters.SeekingServiceConverter.ConvertToSeekingServiceDTO(ss);
        }
    }
}
