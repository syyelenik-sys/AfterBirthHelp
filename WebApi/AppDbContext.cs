using Microsoft.EntityFrameworkCore;
using AfterBirthHelp.Api.Models;

namespace AfterBirthHelp.Api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Volunteer> Volunteers => Set<Volunteer>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<SeekingService> SeekingServices => Set<SeekingService>();
    public DbSet<Request> Requests => Set<Request>();
    public DbSet<AssignedRequest> AssignedRequests => Set<AssignedRequest>();
    public DbSet<VolunteerService> VolunteerServices => Set<VolunteerService>();
}
