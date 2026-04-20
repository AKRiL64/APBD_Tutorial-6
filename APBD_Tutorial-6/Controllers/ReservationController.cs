using APBD_Tutorial_6.Models;
using APBD_Tutorial_6.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Tutorial_6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController: ControllerBase
{
    private ReservationRepository reservationRepository;
    private RoomRepository roomRepository;

    public ReservationController()
    {
        reservationRepository = new ReservationRepository();
        roomRepository = new RoomRepository();
    }
    
    [HttpGet]
    public IActionResult GetReservations([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        return Ok(reservationRepository.GetReservationsFilteredDateStatusRoomId(date, status, roomId));
    }

    [HttpGet("{id}")]
    public IActionResult GetReservation(int id)
    {
        var reservation = reservationRepository.GetReservationById(id);
        if (reservation == null)
            return NotFound();
            
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation reservation)
    {
        if (reservation.EndTime <= reservation.StartTime)
            return BadRequest();

        var room = roomRepository.GetRoomById(reservation.RoomId);
        if (room == null)
            return BadRequest();

        if (!room.IsActive)
            return BadRequest();

        if (reservationRepository.HasOverlappingReservations(reservation.RoomId, reservation.Date, reservation.StartTime, reservation.EndTime))
            return Conflict();

        reservationRepository.AddReservation(reservation);
        return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation reservation)
    {
        if (reservation.EndTime <= reservation.StartTime)
            return BadRequest();

        var existing = reservationRepository.GetReservationById(id);
        if (existing == null)
            return NotFound();

        reservation.Id = id; 

        var room = roomRepository.GetRoomById(reservation.RoomId);
        if (room == null || !room.IsActive)
            return BadRequest();

        if (reservationRepository.HasOverlappingReservations(reservation.RoomId, reservation.Date, reservation.StartTime, reservation.EndTime, id))
            return Conflict();

        reservationRepository.UpdateReservation(reservation);
        return Ok(reservation);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = reservationRepository.GetReservationById(id);
        if (reservation == null)
            return NotFound();

        reservationRepository.DeleteReservation(reservation);
        return NoContent();
    }
}