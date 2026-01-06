using AppointmentBookingSystem.DTOs;
using AppointmentBookingSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppointmentBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IAppointmentSlotService _appointmentSlotService;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(
            IAppointmentService appointmentService,
            IAppointmentSlotService appointmentSlotService,
            ILogger<AppointmentsController> logger)
        {
            _appointmentService = appointmentService;
            _appointmentSlotService = appointmentSlotService;
            _logger = logger;
        }

        [Authorize(Roles = "User")]
        [HttpGet("my-appointments")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetMyAppointments()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userId, out var userIdInt))
                {
                    return Unauthorized();
                }

                var appointments = await _appointmentService.GetAppointmentsByUserAsync(userIdInt);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user appointments");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize]
        [HttpGet("{appointmentId}")]
        public async Task<ActionResult<AppointmentDto>> GetAppointment(int appointmentId)
        {
            try
            {
                var appointment = await _appointmentService.GetAppointmentByIdAsync(appointmentId);
                if (appointment == null)
                {
                    return NotFound(new { message = "Appointment not found" });
                }

                return Ok(appointment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting appointment {AppointmentId}", appointmentId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "User")]
        [HttpPost("book")]
        public async Task<ActionResult<AppointmentDto>> BookAppointment([FromBody] BookAppointmentRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userId, out var userIdInt))
                {
                    return Unauthorized();
                }

                var appointment = await _appointmentService.BookAppointmentAsync(userIdInt, request);
                if (appointment == null)
                {
                    return BadRequest(new { message = "Failed to book appointment. Slot may not be available." });
                }

                var appointmentDto = await _appointmentService.GetAppointmentByIdAsync(appointment.Id);
                return CreatedAtAction(nameof(GetAppointment), new { appointmentId = appointment.Id }, appointmentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error booking appointment");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpPut("{appointmentId}/status")]
        public async Task<ActionResult<AppointmentDto>> UpdateAppointmentStatus(int appointmentId, [FromBody] UpdateAppointmentStatusRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var appointment = await _appointmentService.UpdateAppointmentStatusAsync(appointmentId, request);
                if (appointment == null)
                {
                    return NotFound(new { message = "Appointment not found" });
                }

                var appointmentDto = await _appointmentService.GetAppointmentByIdAsync(appointmentId);
                return Ok(appointmentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating appointment status {AppointmentId}", appointmentId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "User,Doctor,Admin")]
        [HttpDelete("{appointmentId}")]
        public async Task<ActionResult> CancelAppointment(int appointmentId)
        {
            try
            {
                var result = await _appointmentService.CancelAppointmentAsync(appointmentId);
                if (!result)
                {
                    return NotFound(new { message = "Appointment not found" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling appointment {AppointmentId}", appointmentId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("slots")]
        public async Task<ActionResult<AppointmentSlotDto>> CreateAppointmentSlot([FromBody] CreateAppointmentSlotRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var slot = await _appointmentSlotService.CreateSlotAsync(request);
                if (slot == null)
                {
                    return BadRequest(new { message = "Failed to create appointment slot" });
                }

                return CreatedAtAction("GetSlot", new { slotId = slot.Id }, slot);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment slot");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpGet("doctor/{doctorId}/available-slots")]
        public async Task<ActionResult<IEnumerable<AppointmentSlotDto>>> GetAvailableSlots(int doctorId)
        {
            try
            {
                var slots = await _appointmentSlotService.GetAvailableSlotsByDoctorAsync(doctorId);
                return Ok(slots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available slots for doctor {DoctorId}", doctorId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("slots/{slotId}")]
        public async Task<ActionResult> DeleteAppointmentSlot(int slotId)
        {
            try
            {
                var result = await _appointmentSlotService.DeleteSlotAsync(slotId);
                if (!result)
                {
                    return NotFound(new { message = "Slot not found" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting appointment slot {SlotId}", slotId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }
    }
}
