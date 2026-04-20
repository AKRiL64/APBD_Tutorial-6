using APBD_Tutorial_6.Models;

namespace APBD_Tutorial_6.Repositories;

public class ReservationRepository
{
    private static List<Reservation> reservations = new List<Reservation>()
    {
        new Reservation()
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Person Some",
            Topic = "Midterm",
            Date = new DateTime(2025, 4, 30),
            StartTime = new TimeSpan(14, 0, 0),
            EndTime = new TimeSpan(15, 0, 0),
            Status = "Pending"
        },
        
        new Reservation()
        {
            Id = 2,
            RoomId = 2,
            OrganizerName = "Some Person",
            Topic = "Some Person's Show",
            Date = new DateTime(2025, 4, 20),
            StartTime = new TimeSpan(14, 0, 0),
            EndTime = new TimeSpan(15, 0, 0),
            Status = "Ended"
        },
        
        new Reservation()
        {
            Id = 3,
            RoomId = 3,
            OrganizerName = "Lecturer",
            Topic = "Lecture",
            Date = new DateTime(2025, 4, 21),
            StartTime = new TimeSpan(8, 30, 0),
            EndTime = new TimeSpan(8, 30, 0),
            Status = "Canceled"
        },
        
        new Reservation()
        {
            Id = 4,
            RoomId = 4,
            OrganizerName = "Security",
            Topic = "Investigation",
            Date = new DateTime(2025, 4, 22),
            StartTime = new TimeSpan(0, 0, 0),
            EndTime = new TimeSpan(23, 59, 59),
            Status = "Pending"
        }
    };

    public List<Reservation> GetAllReservations()
    {
        return reservations;
    }

    public Reservation GetReservationById(int id)
    {
        return reservations.FirstOrDefault(r => r.Id == id);
    }

    public void AddReservation(Reservation reservation)
    {
        reservation.Id = reservations.Max(r => r.Id) + 1;
        reservations.Add(reservation);
    }

    public void UpdateReservation(Reservation reservation)
    {
        var existingReservation = reservations.FirstOrDefault(r => r.Id == reservation.Id);
        if (existingReservation != null)
        {
            existingReservation.Id = reservation.Id;
            existingReservation.RoomId = reservation.RoomId;
            existingReservation.OrganizerName = reservation.OrganizerName;
            existingReservation.Topic = reservation.Topic;
            existingReservation.Date = reservation.Date;
            existingReservation.StartTime = reservation.StartTime;
            existingReservation.EndTime = reservation.EndTime;
            existingReservation.Status = reservation.Status;
        }
    }

    public void DeleteReservation(Reservation reservation)
    {
        reservations.Remove(reservation);
    }

    public bool HasOverlappingReservations(int roomId, DateTime date, TimeSpan start, TimeSpan end,
        int? excludeReservationId = null)
    {
        return reservations.Any(r =>
            r.RoomId == roomId
            && r.Date.Date == date
            && r.Id != excludeReservationId
            && (start <= r.EndTime && end >= r.StartTime));
    }

    public List<Reservation> GetReservationsFilteredDateStatusRoomId(DateTime? date, string status, int? roomId)
    {
        var query = reservations.AsQueryable();

        if (date.HasValue)
        {
            query = query.Where(r => r.Date.Date == date.Value.Date);
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            query = query.Where(r => r.RoomId == roomId.Value);
        }

        return query.ToList();
    }
}