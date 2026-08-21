using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
namespace DAL
{
    public class VolunteerDAL
    {
        VolunteerOrganizationEntities DB = new VolunteerOrganizationEntities();
  
        public List<Volunteers> GetVolunteers()
        {
            return DB.Volunteers.ToList();
        }
        public Volunteers GetVolunteerById(int id)
        {
            return DB.Volunteers.FirstOrDefault(v => v.VolunteerId == id);
        }

        public int GetRemainingMonthlyHoursForVolunteer(int volunteerId)
        {
            var idParam = new SqlParameter
            {
                ParameterName = "@id",
                SqlDbType = SqlDbType.Int,
                Value = volunteerId
            };

            var resultParam = new SqlParameter
            {
                ParameterName = "@result",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            DB.Database.ExecuteSqlCommand(
                "EXEC dbo.GetRemainingMonthlyHoursForVolunteer @id, @result OUTPUT",
                idParam, resultParam
            );

            return resultParam.Value != DBNull.Value ? Convert.ToInt32(resultParam.Value) : 0;
        }

        public (int idVolunteer, string name, string phone) GetVolunteerWithMostRemainingHoursForService(int serviceId)
        {
            var serviceIdParam = new SqlParameter
            {
                ParameterName = "@idService",
                SqlDbType = SqlDbType.Int,
                Value = serviceId
            };

            var idVolunteerParam = new SqlParameter
            {
                ParameterName = "@idVolunteer",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            var nameParam = new SqlParameter
            {
                ParameterName = "@name",
                SqlDbType = SqlDbType.NVarChar,
                Size = 100,
                Direction = ParameterDirection.Output
            };

            var phoneParam = new SqlParameter
            {
                ParameterName = "@phone",
                SqlDbType = SqlDbType.NVarChar,
                Size = 20,
                Direction = ParameterDirection.Output
            };

            DB.Database.ExecuteSqlCommand(
                "EXEC dbo.GetVolunteerWithMostRemainingHoursForService @idService, @idVolunteer OUTPUT, @name OUTPUT, @phone OUTPUT",
                serviceIdParam, idVolunteerParam, nameParam, phoneParam
            );

            int id = idVolunteerParam.Value != DBNull.Value ? (int)idVolunteerParam.Value : -1;
            string name = nameParam.Value != DBNull.Value ? nameParam.Value.ToString() : null;
            string phone = phoneParam.Value != DBNull.Value ? phoneParam.Value.ToString() : null;

            return (id, name, phone);
        }

        public (int totalHours, double avgHours) GetVolunteerMonthlyHours(int volunteerId)
        {
            var idV = new SqlParameter
            {
                ParameterName = "@volunteerId",
                SqlDbType = System.Data.SqlDbType.Int,
                Value = volunteerId,
            };
            var totalHours = new SqlParameter
            {
                ParameterName = "@totalHours",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output,
            };
            var avgHours = new SqlParameter
            {
                ParameterName = "@avgHours",
                SqlDbType = System.Data.SqlDbType.Float,
                Direction = System.Data.ParameterDirection.Output,
            };
            
            DB.Database.ExecuteSqlCommand("EXEC [dbo].[GetVolunteerMonthlyHours] @volunteerId, @totalHours OUTPUT, @avgHours OUTPUT",
                idV, totalHours, avgHours);

            int total = totalHours.Value != DBNull.Value ? Convert.ToInt32(totalHours.Value) : 0;
            double avg = avgHours.Value != DBNull.Value ? Convert.ToDouble(avgHours.Value) : 0;
            return (total, avg);
        }

        //פונקצייה
        //int res= DB.Database.SqlQuery<int>("select [dbo].[CountMyDrives] @idDriver ", idV).FirstOrDefault();
    }
}
