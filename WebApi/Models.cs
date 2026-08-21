using System.ComponentModel.DataAnnotations;

namespace AfterBirthHelp.Api.Models;

public class Volunteer
{
    public int VolunteerId { get; set; }
    public string Name { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
}

public class Service
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = "";
}

public class SeekingService
{
    public int SeekingServiceId { get; set; }
    public string Name { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Address { get; set; } = "";
}

public class Request
{
    public int RequestId { get; set; }
    public int SeekingServiceId { get; set; }
    public string? RequestContent { get; set; }
    public string? RequestStatus { get; set; }
    public DateTime? Date { get; set; }
    public int ServiceId { get; set; }
    public int? NumberOfHours { get; set; }
}

public class AssignedRequest
{
    [Key]
    public int AssignmentId { get; set; }
    public int RequestId { get; set; }
    public int VolunteerId { get; set; }
}

public class VolunteerService
{
    public int VolunteerServiceId { get; set; }
    public int VolunteerId { get; set; }
    public int ServiceId { get; set; }
    public int? HoursPerMonth { get; set; }
}
