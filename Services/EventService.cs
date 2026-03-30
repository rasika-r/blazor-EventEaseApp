using System.Collections.Generic;

namespace EventEaseApp.Services
{
    public class EventService
    {
        public class EventModel
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime Date { get; set; }
            public string Location { get; set; }
            public string? CreatedBy { get; set; }
            public string? CreatorEmail { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public List<RegistrationModel> Registrations { get; set; } = new();
        }

        public class RegistrationModel
        {
            public string Name { get; set; }
            public string Email { get; set; }
        }

        private List<EventModel> events = new List<EventModel>
        {
            new EventModel { Id = 1, Name = "Tech Conference 2026", Date = new DateTime(2026, 4, 15), Location = "San Francisco", CreatedBy = "Admin", CreatorEmail = "admin@example.com" },
            new EventModel { Id = 2, Name = "Music Fest", Date = new DateTime(2026, 5, 10), Location = "New York", CreatedBy = "Admin", CreatorEmail = "admin@example.com" },
            new EventModel { Id = 3, Name = "Art Expo", Date = new DateTime(2026, 6, 5), Location = "Chicago", CreatedBy = "Admin", CreatorEmail = "admin@example.com" }
        };

        public IReadOnlyList<EventModel> GetEvents() => events;
        public EventModel? GetEvent(int id) => events.FirstOrDefault(e => e.Id == id);
        public void AddEvent(EventModel evt)
        {
            evt.Id = events.Count > 0 ? events.Max(e => e.Id) + 1 : 1;
            evt.CreatedAt = DateTime.UtcNow;
            events.Add(evt);
        }
        public void UpdateEvent(EventModel evt)
        {
            var existing = GetEvent(evt.Id);
            if (existing != null)
            {
                existing.Name = evt.Name;
                existing.Date = evt.Date;
                existing.Location = evt.Location;
            }
        }
        public void DeleteEvent(int id)
        {
            var evt = GetEvent(id);
            if (evt != null)
                events.Remove(evt);
        }
        public void Register(int eventId, RegistrationModel reg)
        {
            var evt = GetEvent(eventId);
            if (evt != null)
                evt.Registrations.Add(reg);
        }
    }
}
