using G_NET106_efcore_02.Configuration;
using G_NET106_efcore_02.Models;
using Microsoft.EntityFrameworkCore;

namespace G_NET106_efcore_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new EventHubDbContext();
            var organizer = new Organizer
            {
                Name = "Essam Sleem",
                CompanyName = "Route",
                IsVerified = true,
                Profile = new OrganizerProfile
                {
                    Biography = "Organizing tech meetup",
                    WebsiteUrl = "https://example.com",
                    LogoUrl = "https://logo.png"
                }
            };
            var attendee = new Attendee
            {
                FullName = "Essam Sleem",
                Email = "essamsleem2006@gmail.com",
                Street = "20 elshiakh zouid ",
                City = "elshiakh zouid",
                Country = "Egypt",
                PostalCode = "45613",
                Badge = new Badge
                {
                    BadgeNumber = "BDG-2026-001",
                    IssuedAt = DateTime.UtcNow,
                    Tier = BadgeTier.VIP
                }
            };
            context.Organizers.Add(organizer);
            context.Attendees.Add(attendee);
            context.SaveChanges();

            var savedAttendee = context.Attendees.Include(a => a.Badge).First(a => a.Email == "essamsleem2006@gmail.com");

            Console.WriteLine($"Attendee: {savedAttendee.FullName}");
            Console.WriteLine($"Badge: {savedAttendee.Badge?.BadgeNumber} - {savedAttendee.Badge?.Tier}");
        }
    }
}
