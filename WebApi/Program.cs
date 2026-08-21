using AfterBirthHelp.Api;
using AfterBirthHelp.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=afterbirthhelp.db"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    Seed(db);
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI();

// ---- Volunteers ----

app.MapGet("/api/volunteers", async (AppDbContext db) =>
    await db.Volunteers.ToListAsync());

app.MapGet("/api/volunteers/{id}", async (int id, AppDbContext db) =>
    await db.Volunteers.FindAsync(id) is { } v ? Results.Ok(v) : Results.NotFound());

// Mirrors VolunteerBLL.GetVolunteersPerAddressThisMonth
app.MapGet("/api/volunteers/per-address-this-month", async (AppDbContext db) =>
{
    var now = DateTime.Now;
    var rows = await (
        from ar in db.AssignedRequests
        join r in db.Requests on ar.RequestId equals r.RequestId
        join ss in db.SeekingServices on r.SeekingServiceId equals ss.SeekingServiceId
        join v in db.Volunteers on ar.VolunteerId equals v.VolunteerId
        where r.Date != null && r.Date.Value.Month == now.Month && r.Date.Value.Year == now.Year
        select new { ss.Address, v.VolunteerId, v.Name, v.PhoneNumber }
    ).ToListAsync();

    var result = rows
        .Where(x => !string.IsNullOrWhiteSpace(x.Address))
        .GroupBy(x => x.Address)
        .OrderBy(g => g.Key)
        .ToDictionary(
            g => g.Key,
            g => g.Select(x => new { x.VolunteerId, x.Name, x.PhoneNumber })
                  .DistinctBy(x => x.VolunteerId)
                  .ToList());

    return Results.Ok(result);
});

// Mirrors VolunteerDAL.GetRemainingMonthlyHoursForVolunteer (stored proc GetRemainingMonthlyHoursForVolunteer)
app.MapGet("/api/volunteers/{id}/remaining-hours", async (int id, AppDbContext db) =>
{
    var monthlyHours = await db.VolunteerServices
        .Where(vs => vs.VolunteerId == id)
        .Select(vs => vs.HoursPerMonth ?? 0)
        .FirstOrDefaultAsync();

    var alreadyAssignedHours = await (
        from r in db.Requests
        join ar in db.AssignedRequests on r.RequestId equals ar.RequestId
        where ar.VolunteerId == id
        select r.NumberOfHours ?? 0
    ).SumAsync();

    return Results.Ok(new { volunteerId = id, remainingHours = monthlyHours - alreadyAssignedHours });
});

// Mirrors VolunteerDAL.GetVolunteerMonthlyHours (stored proc GetVolunteerMonthlyHours)
app.MapGet("/api/volunteers/{id}/monthly-hours", async (int id, AppDbContext db) =>
{
    var hours = await db.VolunteerServices
        .Where(vs => vs.VolunteerId == id)
        .Select(vs => vs.HoursPerMonth ?? 0)
        .ToListAsync();

    int total = hours.Sum();
    double avg = hours.Count > 0 ? hours.Average() : 0;

    return Results.Ok(new { volunteerId = id, totalHours = total, avgHours = Math.Round(avg, 2) });
});

// Mirrors VolunteerDAL.GetVolunteerWithMostRemainingHoursForService (stored proc GetVolunteerWithMostRemainingHoursForService)
app.MapGet("/api/services/{serviceId}/top-volunteer", async (int serviceId, AppDbContext db) =>
{
    var candidateIds = await db.VolunteerServices
        .Where(vs => vs.ServiceId == serviceId)
        .Select(vs => vs.VolunteerId)
        .Distinct()
        .ToListAsync();

    (int VolunteerId, string Name, string Phone, int Remaining)? best = null;

    foreach (var volunteerId in candidateIds)
    {
        var monthlyHours = await db.VolunteerServices
            .Where(vs => vs.VolunteerId == volunteerId)
            .Select(vs => vs.HoursPerMonth ?? 0)
            .FirstOrDefaultAsync();

        var assignedHours = await (
            from r in db.Requests
            join ar in db.AssignedRequests on r.RequestId equals ar.RequestId
            where ar.VolunteerId == volunteerId
            select r.NumberOfHours ?? 0
        ).SumAsync();

        var remaining = monthlyHours - assignedHours;
        if (best == null || remaining > best.Value.Remaining)
        {
            var volunteer = await db.Volunteers.FindAsync(volunteerId);
            if (volunteer != null)
                best = (volunteerId, volunteer.Name, volunteer.PhoneNumber, remaining);
        }
    }

    return best == null
        ? Results.NotFound()
        : Results.Ok(new { volunteerId = best.Value.VolunteerId, name = best.Value.Name, phone = best.Value.Phone, remainingHours = best.Value.Remaining });
});

// ---- Services ----

app.MapGet("/api/services", async (AppDbContext db) =>
    await db.Services.ToListAsync());

// Mirrors ServiceDAL.CheckIfServiceHasSufficientHours (function CheckIfServiceHasSufficientHours)
app.MapGet("/api/services/{serviceId}/sufficient-hours", async (int serviceId, int month, int year, AppDbContext db) =>
{
    var totalDonatedHours = await db.VolunteerServices
        .Where(vs => vs.ServiceId == serviceId)
        .SumAsync(vs => vs.HoursPerMonth ?? 0);

    var requestedHours = await db.Requests
        .Where(r => r.ServiceId == serviceId && r.Date != null && r.Date.Value.Month == month && r.Date.Value.Year == year)
        .Select(r => (double)(r.NumberOfHours ?? 0))
        .ToListAsync();

    double avgRequestedHours = requestedHours.Count > 0 ? requestedHours.Average() : 0;
    bool sufficient = avgRequestedHours > 0 && totalDonatedHours > avgRequestedHours;

    return Results.Ok(new { serviceId, month, year, sufficient });
});

// Mirrors ServiceDAL.GetUniqueServiceCountForVolunteer (function GetUniqueServiceCountForVolunteer)
app.MapGet("/api/volunteers/{id}/exclusive-service-count", async (int id, AppDbContext db) =>
{
    var myServiceIds = await db.VolunteerServices
        .Where(vs => vs.VolunteerId == id)
        .Select(vs => vs.ServiceId)
        .ToListAsync();

    int count = 0;
    foreach (var serviceId in myServiceIds)
    {
        bool othersProvideIt = await db.VolunteerServices
            .AnyAsync(vs => vs.ServiceId == serviceId && vs.VolunteerId != id);
        if (!othersProvideIt) count++;
    }

    return Results.Ok(new { volunteerId = id, exclusiveServiceCount = count });
});

// ---- Seeking services ----

app.MapGet("/api/seekingservices", async (AppDbContext db) =>
    await db.SeekingServices.ToListAsync());

// Mirrors SeekingServiceBLL.SeekerWithMostPendingRequests
app.MapGet("/api/seekingservices/most-pending", async (AppDbContext db) =>
{
    var seekers = await db.SeekingServices.ToListAsync();
    SeekingService? winner = null;
    int winnerCount = 0;

    foreach (var seeker in seekers)
    {
        int pendingCount = await db.Requests.CountAsync(r =>
            r.SeekingServiceId == seeker.SeekingServiceId &&
            r.RequestStatus != null && r.RequestStatus.ToLower() == "pending");

        if (pendingCount > winnerCount)
        {
            winnerCount = pendingCount;
            winner = seeker;
        }
    }

    return winner == null ? Results.NotFound() : Results.Ok(winner);
});

// ---- Requests ----

app.MapGet("/api/requests", async (AppDbContext db) =>
    await db.Requests.ToListAsync());

app.MapGet("/api/requests/{id}", async (int id, AppDbContext db) =>
    await db.Requests.FindAsync(id) is { } r ? Results.Ok(r) : Results.NotFound());

// Mirrors RequestsDAL.GetVolunteersAndAcceptedRequests (stored proc AmountOfVolunteersAndAcceptedRequestsForService)
app.MapGet("/api/services/{serviceId}/stats", async (int serviceId, AppDbContext db) =>
{
    int volunteers = await db.VolunteerServices.CountAsync(vs => vs.ServiceId == serviceId);
    int acceptedRequests = await db.Requests.CountAsync(r =>
        r.ServiceId == serviceId && r.RequestStatus != null && r.RequestStatus.ToLower() == "accepted");

    return Results.Ok(new { serviceId, volunteers, acceptedRequests });
});

// Mirrors RequestsDAL.GetUpcomingRequests (stored proc GetUpcomingRequestsForVolunteer)
app.MapGet("/api/volunteers/{volunteerId}/upcoming-requests", async (int volunteerId, AppDbContext db) =>
{
    var now = DateTime.Now;
    var result = await (
        from ar in db.AssignedRequests
        where ar.VolunteerId == volunteerId
        join r in db.Requests on ar.RequestId equals r.RequestId
        where r.Date != null && r.Date >= now
        join ss in db.SeekingServices on r.SeekingServiceId equals ss.SeekingServiceId
        join s in db.Services on r.ServiceId equals s.ServiceId
        orderby r.Date
        select new
        {
            SeekerName = ss.Name,
            SeekerPhoneNumber = ss.PhoneNumber,
            Address = ss.Address,
            ServiceName = s.ServiceName,
            RequestContent = r.RequestContent,
            Date = r.Date
        }
    ).ToListAsync();

    return Results.Ok(result);
});

// ---- Assigned requests ----

app.MapGet("/api/assignedrequests", async (AppDbContext db) =>
    await db.AssignedRequests.ToListAsync());

app.MapGet("/api/assignedrequests/volunteer/{id}", async (int id, AppDbContext db) =>
    await db.AssignedRequests.Where(a => a.VolunteerId == id).ToListAsync());

app.Run();

static void Seed(AppDbContext db)
{
    if (db.Volunteers.Any()) return;

    var cooking = new Service { ServiceName = "Cooking" };
    var cleaning = new Service { ServiceName = "Cleaning" };
    var transport = new Service { ServiceName = "Transportation" };
    db.Services.AddRange(cooking, cleaning, transport);

    var dana = new Volunteer { Name = "Dana Levi", PhoneNumber = "050-1111111" };
    var yossi = new Volunteer { Name = "Yossi Cohen", PhoneNumber = "050-2222222" };
    var maya = new Volunteer { Name = "Maya Ben-David", PhoneNumber = "050-3333333" };
    db.Volunteers.AddRange(dana, yossi, maya);

    var rivka = new SeekingService { Name = "Rivka Green", PhoneNumber = "03-5551111", Address = "12 Herzl St, Tel Aviv" };
    var avi = new SeekingService { Name = "Avi Mizrahi", PhoneNumber = "04-5552222", Address = "5 Ben Gurion Ave, Haifa" };
    db.SeekingServices.AddRange(rivka, avi);

    db.SaveChanges();

    db.VolunteerServices.AddRange(
        new VolunteerService { VolunteerId = dana.VolunteerId, ServiceId = cooking.ServiceId, HoursPerMonth = 20 },
        new VolunteerService { VolunteerId = dana.VolunteerId, ServiceId = cleaning.ServiceId, HoursPerMonth = 10 },
        new VolunteerService { VolunteerId = yossi.VolunteerId, ServiceId = cleaning.ServiceId, HoursPerMonth = 15 },
        new VolunteerService { VolunteerId = maya.VolunteerId, ServiceId = transport.ServiceId, HoursPerMonth = 25 }
    );

    var now = DateTime.Now;
    var r1 = new Request { SeekingServiceId = rivka.SeekingServiceId, ServiceId = cooking.ServiceId, RequestContent = "Weekly meal prep", RequestStatus = "Accepted", Date = now.AddDays(-5), NumberOfHours = 4 };
    var r2 = new Request { SeekingServiceId = rivka.SeekingServiceId, ServiceId = cleaning.ServiceId, RequestContent = "Apartment cleaning", RequestStatus = "Pending", Date = now.AddDays(3), NumberOfHours = 3 };
    var r3 = new Request { SeekingServiceId = avi.SeekingServiceId, ServiceId = transport.ServiceId, RequestContent = "Ride to clinic", RequestStatus = "Accepted", Date = now.AddDays(2), NumberOfHours = 2 };
    var r4 = new Request { SeekingServiceId = avi.SeekingServiceId, ServiceId = cooking.ServiceId, RequestContent = "Dinner delivery", RequestStatus = "Pending", Date = now.AddDays(10), NumberOfHours = 2 };
    db.Requests.AddRange(r1, r2, r3, r4);

    db.SaveChanges();

    db.AssignedRequests.AddRange(
        new AssignedRequest { RequestId = r1.RequestId, VolunteerId = dana.VolunteerId },
        new AssignedRequest { RequestId = r3.RequestId, VolunteerId = maya.VolunteerId }
    );

    db.SaveChanges();
}
