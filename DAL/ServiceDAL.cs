using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ServiceDAL
    {
        VolunteerOrganizationEntities DB = new VolunteerOrganizationEntities();
        public bool CheckIfServiceHasSufficientHours(int serviceId, int month, int year)
        {
            var serviceIdParam = new SqlParameter
            {
                ParameterName = "@ServiceId",
                SqlDbType = SqlDbType.Int,
                Value = serviceId
            };

            var monthParam = new SqlParameter
            {
                ParameterName = "@Month",
                SqlDbType = SqlDbType.Int,
                Value = month
            };

            var yearParam = new SqlParameter
            {
                ParameterName = "@Year",
                SqlDbType = SqlDbType.Int,
                Value = year
            };

            var resultParam = new SqlParameter
            {
                ParameterName = "@Result",
                SqlDbType = SqlDbType.Bit,
                Direction = ParameterDirection.Output
            };

            DB.Database.ExecuteSqlCommand(
                "EXEC dbo.IsServiceSupplySufficient @ServiceId, @Month, @Year, @Result OUTPUT",
                serviceIdParam, monthParam, yearParam, resultParam
            );

            return resultParam.Value != DBNull.Value && Convert.ToBoolean(resultParam.Value);
        }


        public int GetUniqueServiceCountForVolunteer(int volunteerId)
        {
            var idV = new SqlParameter
            {
                ParameterName = "@VolunteerId",
                SqlDbType = System.Data.SqlDbType.Int,
                Value = volunteerId,
            };

            var output = new SqlParameter
            {
                ParameterName = "@Result",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output
            };

            DB.Database.ExecuteSqlCommand(
                "EXEC dbo.GetUniqueServiceCountForVolunteer @VolunteerId, @Result OUTPUT",
                idV, output);

            return output.Value != DBNull.Value ? Convert.ToInt32(output.Value) : 0;
        }



    }
}
