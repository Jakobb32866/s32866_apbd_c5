using Microsoft.AspNetCore.Mvc;
using s32866_apbd_c5.Models;

namespace s32866_apbd_c5.Controllers;

//api/rooms
[Route("api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    public static List<Room> Rooms = new List<Room>()
    {
        new Room("Sala Alpha",   1, 0, 10,  true,  true),
        new Room("Sala Beta",    1, 0, 20,  true,  true),
        new Room("Sala Gamma",   1, 1, 15,  false, true),
        new Room("Sala Delta",   1, 1, 30,  true,  true),
        new Room("Sala Epsilon", 2, 0, 8,   false, true),
        new Room("Sala Zeta",    2, 1, 50,  true,  true),
        new Room("Sala Eta",     2, 2, 12,  false, false),
        new Room("Sala Theta",   3, 0, 25,  true,  true),
        new Room("Sala Iota",    3, 1, 6,   false, true),
        new Room("Sala Kappa",   3, 2, 100, true,  false),
    };
    
    //GET /api/rooms/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var room = Rooms.FirstOrDefault(room => room.Id == id);
        if (room == null)
        {
            return NotFound();
        }

        return Ok(room);
    }
    
    //GET /api/rooms/building/{buildingCode}
    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuildingCode(int buildingCode)
    {
        var rooms = Rooms.Where(room => room.BuildingCode == buildingCode).ToList();
        if (!rooms.Any())
        {
            return NotFound();
        }

        return Ok(rooms);
    }
    
    //GET /api/rooms
    [HttpGet]
    public IActionResult GetAll([FromQuery] int? minCapacity, 
        [FromQuery] bool? hasProjector, 
        [FromQuery] bool? activeOnly)
    {
        var rooms = Rooms.AsEnumerable();

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);
    
        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);
    
        if (activeOnly.HasValue && activeOnly.Value)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms.ToList());
    }
    
    // POST /api/rooms
    [HttpPost]
    public IActionResult Create([FromBody] Room room)
    {
        Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }
    
    // PUT /api/rooms/{id}
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Room updated)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();

        room.Name          = updated.Name;
        room.BuildingCode  = updated.BuildingCode;
        room.Floor         = updated.Floor;
        room.Capacity      = updated.Capacity;
        room.HasProjector  = updated.HasProjector;
        room.IsActive      = updated.IsActive;

        return Ok(room);
    }
    
    // DELETE /api/rooms/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();

        //czy istnieją przyszłe rezerwacje dla tej sali?
        var hasFutureReservations = ReservationsController.Reservations
            .Any(res => res.RoomId == id && res.Date >= DateOnly.FromDateTime(DateTime.Today));
    
        if (hasFutureReservations)
            return Conflict("Nie można usunąć sali z przyszłymi rezerwacjami.");

        Rooms.Remove(room);
        return NoContent();
    }
}