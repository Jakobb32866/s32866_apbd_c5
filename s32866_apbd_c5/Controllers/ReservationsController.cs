using Microsoft.AspNetCore.Mvc;
using s32866_apbd_c5.Models;

namespace s32866_apbd_c5.Controllers;

//api/reservations
[Route("api/[controller]")]
[ApiController]
public class ReservationsController : ControllerBase
{
    public static List<Reservation> Reservations = new List<Reservation>()
    {
        new Reservation(1, "Jan Kowalski",    "Sprint Planning",        DateOnly.Parse("2026-04-21"), TimeOnly.Parse("09:00"), TimeOnly.Parse("10:00"), "Confirmed"),
        new Reservation(2, "Anna Nowak",      "Code Review",            DateOnly.Parse("2026-04-21"), TimeOnly.Parse("10:30"), TimeOnly.Parse("11:30"), "Confirmed"),
        new Reservation(3, "Piotr Wiśniewski","Client Presentation",    DateOnly.Parse("2026-04-22"), TimeOnly.Parse("13:00"), TimeOnly.Parse("14:30"), "Pending"),
        new Reservation(1, "Marta Zielińska", "Retrospective",          DateOnly.Parse("2026-04-22"), TimeOnly.Parse("15:00"), TimeOnly.Parse("16:00"), "Confirmed"),
        new Reservation(4, "Tomasz Lewandowski","Architecture Meeting",  DateOnly.Parse("2026-04-23"), TimeOnly.Parse("08:00"), TimeOnly.Parse("09:30"), "Confirmed"),
        new Reservation(2, "Karolina Wójcik", "HR Interview",           DateOnly.Parse("2026-04-23"), TimeOnly.Parse("11:00"), TimeOnly.Parse("12:00"), "Cancelled"),
        new Reservation(5, "Michał Kaczmarek", "Budget Review",         DateOnly.Parse("2026-04-24"), TimeOnly.Parse("14:00"), TimeOnly.Parse("15:00"), "Pending"),
        new Reservation(3, "Agnieszka Kamińska","Onboarding Session",   DateOnly.Parse("2026-04-24"), TimeOnly.Parse("10:00"), TimeOnly.Parse("11:30"), "Confirmed"),
        new Reservation(1, "Bartosz Lis",     "Team Standup",           DateOnly.Parse("2026-04-25"), TimeOnly.Parse("09:00"), TimeOnly.Parse("09:15"), "Confirmed"),
        new Reservation(4, "Natalia Mazur",   "Product Roadmap Review", DateOnly.Parse("2026-04-25"), TimeOnly.Parse("13:30"), TimeOnly.Parse("15:30"), "Pending")
    };
    
    // GET /api/reservations
    [HttpGet]
    public IActionResult GetAll([FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = Reservations.AsEnumerable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrEmpty(status))
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations.ToList());
    }
    
    // GET /api/reservations/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var reservation = Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        return Ok(reservation);
    }
    
    // POST /api/reservations
    [HttpPost]
    public IActionResult Create([FromBody] Reservation reservation)
    {
        var room = RoomsController.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return NotFound("Sala o podanym RoomId nie istnieje.");

        if (!room.IsActive)
            return BadRequest("Sala jest nieaktywna.");

        var conflict = Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.StartTime < reservation.EndTime &&
            r.EndTime > reservation.StartTime
        );
        if (conflict)
            return Conflict("Rezerwacja koliduje z istniejącą rezerwacją tej sali.");

        Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }
    
    // PUT /api/reservations/{id}
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Reservation updated)
    {
        var reservation = Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        reservation.RoomId        = updated.RoomId;
        reservation.OrganizerName = updated.OrganizerName;
        reservation.Topic         = updated.Topic;
        reservation.Date          = updated.Date;
        reservation.StartTime     = updated.StartTime;
        reservation.EndTime       = updated.EndTime;
        reservation.Status        = updated.Status;

        return Ok(reservation);
    }
    
    // DELETE /api/reservations/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var reservation = Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        Reservations.Remove(reservation);
        return NoContent();
    }
}