using CommunityEventManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<CommunityEvent> Events => Set<CommunityEvent>();

    public DbSet<Participant> Participants => Set<Participant>();

    public DbSet<Venue> Venues => Set<Venue>();

    public DbSet<ActivityItem> Activities => Set<ActivityItem>();

    public DbSet<Registration> Registrations => Set<Registration>();

    public DbSet<EventRating> EventRatings => Set<EventRating>();

    public DbSet<AppUser> AppUsers => Set<AppUser>();

    public DbSet<EventVenue> EventVenues => Set<EventVenue>();

    public DbSet<EventActivity> EventActivities => Set<EventActivity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EventVenue>()
            .HasKey(eventVenue => new { eventVenue.CommunityEventId, eventVenue.VenueId });

        modelBuilder.Entity<EventActivity>()
            .HasKey(eventActivity => new { eventActivity.CommunityEventId, eventActivity.ActivityItemId });

        modelBuilder.Entity<Participant>()
            .HasIndex(participant => participant.Email)
            .IsUnique();

        modelBuilder.Entity<Registration>()
            .HasIndex(registration => new { registration.CommunityEventId, registration.ParticipantId })
            .IsUnique();

        modelBuilder.Entity<EventRating>()
            .HasIndex(rating => new { rating.CommunityEventId, rating.ParticipantId })
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<CommunityEvent>().HasData(
            new CommunityEvent
            {
                Id = 1,
                Name = "Digital Skills Workshop",
                Description = "A practical session helping residents build confidence with everyday digital tools.",
                StartsAt = new DateTime(2026, 6, 12, 10, 0, 0),
                Category = EventCategory.Workshop,
                Capacity = 40,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CommunityEvent
            {
                Id = 2,
                Name = "Community Garden Cleanup",
                Description = "A neighbourhood cleanup day with team activities and refreshments for volunteers.",
                StartsAt = new DateTime(2026, 6, 20, 9, 30, 0),
                Category = EventCategory.Cleanup,
                Capacity = 60,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CommunityEvent
            {
                Id = 3,
                Name = "Local History Talk",
                Description = "An evening talk exploring stories, buildings, and people from the local area.",
                StartsAt = new DateTime(2026, 7, 4, 18, 0, 0),
                Category = EventCategory.Talk,
                Capacity = 80,
                CreatedAt = new DateTime(2026, 1, 1)
            });

        modelBuilder.Entity<Participant>().HasData(
            new Participant { Id = 1, Name = "Asha Rai", Email = "asha.rai@example.com", PhoneNumber = "07123456789", CreatedAt = new DateTime(2026, 1, 1) },
            new Participant { Id = 2, Name = "Daniel Smith", Email = "daniel.smith@example.com", PhoneNumber = "07987654321", CreatedAt = new DateTime(2026, 1, 1) });

        modelBuilder.Entity<AppUser>().HasData(
            new AppUser
            {
                Id = 1,
                Name = "Site Administrator",
                Email = "admin@community.test",
                PasswordHash = "a109e36947ad56de1dca1cc49f0ef8ac9ad9a7b1aa0df41fb3c4cb73c1ff01ea",
                Role = UserRole.Admin,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new AppUser
            {
                Id = 2,
                Name = "Asha Rai",
                Email = "asha.rai@example.com",
                PasswordHash = "a109e36947ad56de1dca1cc49f0ef8ac9ad9a7b1aa0df41fb3c4cb73c1ff01ea",
                Role = UserRole.Customer,
                ParticipantId = 1,
                CreatedAt = new DateTime(2026, 1, 1)
            });

        modelBuilder.Entity<Venue>().HasData(
            new Venue { Id = 1, Name = "Riverside Community Hall", Address = "15 Riverside Road", Capacity = 120, CreatedAt = new DateTime(2026, 1, 1) },
            new Venue { Id = 2, Name = "West Park Pavilion", Address = "West Park", Capacity = 75, CreatedAt = new DateTime(2026, 1, 1) },
            new Venue { Id = 3, Name = "Central Library Room 2", Address = "Market Street", Capacity = 45, CreatedAt = new DateTime(2026, 1, 1) });

        modelBuilder.Entity<ActivityItem>().HasData(
            new ActivityItem { Id = 1, Name = "Hands-on workshop", Description = "Guided practical exercises for attendees.", Category = EventCategory.Workshop, CreatedAt = new DateTime(2026, 1, 1) },
            new ActivityItem { Id = 2, Name = "Guest speaker", Description = "A structured talk followed by questions.", Category = EventCategory.Talk, CreatedAt = new DateTime(2026, 1, 1) },
            new ActivityItem { Id = 3, Name = "Team challenge", Description = "Small group community activity.", Category = EventCategory.Game, CreatedAt = new DateTime(2026, 1, 1) });

        modelBuilder.Entity<EventVenue>().HasData(
            new EventVenue { CommunityEventId = 1, VenueId = 3 },
            new EventVenue { CommunityEventId = 2, VenueId = 2 },
            new EventVenue { CommunityEventId = 3, VenueId = 1 });

        modelBuilder.Entity<EventActivity>().HasData(
            new EventActivity { CommunityEventId = 1, ActivityItemId = 1 },
            new EventActivity { CommunityEventId = 2, ActivityItemId = 3 },
            new EventActivity { CommunityEventId = 3, ActivityItemId = 2 });

        modelBuilder.Entity<Registration>().HasData(
            new Registration
            {
                Id = 1,
                CommunityEventId = 1,
                ParticipantId = 1,
                RegisteredAt = new DateTime(2026, 5, 1),
                Status = RegistrationStatus.Confirmed
            });
    }
}
