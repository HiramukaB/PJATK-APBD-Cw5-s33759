using TrainingCenterApi.Models;

namespace TrainingCenterApi.Data
{
    public static class DataStore
    {
        public static List<Room> Rooms { get; set; } = new List<Room>
        {
            new Room { Id = 1, Name = "Sala A", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
            new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
            new Room { Id = 3, Name = "Sala C", BuildingCode = "A", Floor = 3, Capacity = 15, HasProjector = false, IsActive = true },
            new Room { Id = 4, Name = "Magazyn", BuildingCode = "C", Floor = -1, Capacity = 5, HasProjector = false, IsActive = false }
        };

        public static List<Reservation> Reservations { get; set; } = new List<Reservation>
        {
            new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Szkolenie C#", Date = new DateOnly(2026, 5, 10), StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(15, 0, 0), Status = "confirmed" },
            new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Nowak", Topic = "Warsztaty HTTP", Date = new DateOnly(2026, 5, 10), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 30, 0), Status = "confirmed" },
            new Reservation { Id = 3, RoomId = 1, OrganizerName = "Piotr Wiśniewski", Topic = "Konsultacje", Date = new DateOnly(2026, 5, 11), StartTime = new TimeSpan(16, 0, 0), EndTime = new TimeSpan(18, 0, 0), Status = "planned" }
        };
    }
}