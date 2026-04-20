using APBD_Tutorial_6.Models;
using APBD_Tutorial_6.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Tutorial_6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController: ControllerBase
{
    private RoomRepository roomRepository;
    private ReservationRepository reservationRepository;

    public RoomController()
    {
        roomRepository = new RoomRepository();
        reservationRepository = new ReservationRepository();
    }
    
    [HttpGet]
    public IActionResult GetRooms([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        if (minCapacity.HasValue && hasProjector.HasValue && activeOnly.HasValue)
        {
            return Ok(roomRepository.GetAllRoomsFilteredMinCapacityHasProjectorIsActive(minCapacity.Value, hasProjector.Value, activeOnly.Value));
        }
        
        return Ok(roomRepository.GetAllRooms());
    }

    [HttpGet("{id}")]
    public IActionResult GetRoom(int id)
    {
        var room = roomRepository.GetRoomById(id);
        if (room == null)
            return NotFound();
            
        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuilding(string buildingCode)
    {
        return Ok(roomRepository.GetRoomsByBuildingCode(buildingCode));
    }

    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room room)
    {
        roomRepository.AddRoom(room);
        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, [FromBody] Room room)
    {
        var existing = roomRepository.GetRoomById(id);
        if (existing == null)
            return NotFound();

        room.Id = id;
        roomRepository.UpdateRoom(room);
        return Ok(room);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = roomRepository.GetRoomById(id);
        if (room == null)
            return NotFound();

        var hasReservations = reservationRepository.GetAllReservations().Any(r => r.RoomId == id);
        if (hasReservations)
            return Conflict();

        roomRepository.DeleteRoom(room);
        return NoContent();
    }
}