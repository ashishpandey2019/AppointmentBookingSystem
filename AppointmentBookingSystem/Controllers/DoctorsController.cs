using AppointmentBookingSystem.DTOs;
using AppointmentBookingSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppointmentBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        private readonly IAppointmentSlotService _appointmentSlotService;
        private readonly IAppointmentService _appointmentService;
        private readonly ILogger<DoctorsController> _logger;

        public DoctorsController(
            IDoctorService doctorService,
            IAppointmentSlotService appointmentSlotService,
            IAppointmentService appointmentService,
            ILogger<DoctorsController> logger)
        {
            _doctorService = doctorService;
            _appointmentSlotService = appointmentSlotService;
            _appointmentService = appointmentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAllDoctors()
        {
            try
            {
                var doctors = await _doctorService.GetAllDoctorsAsync();
                return Ok(doctors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all doctors");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpGet("{doctorId}")]
        public async Task<ActionResult<DoctorDto>> GetDoctor(int doctorId)
        {
            try
            {
                var doctor = await _doctorService.GetDoctorByIdAsync(doctorId);
                if (doctor == null)
                {
                    return NotFound(new { message = "Doctor not found" });
                }

                return Ok(doctor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting doctor {DoctorId}", doctorId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<DoctorDto>> CreateDoctor([FromBody] CreateDoctorRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var doctor = await _doctorService.CreateDoctorAsync(request);
                if (doctor == null)
                {
                    return BadRequest(new { message = "Failed to create doctor" });
                }

                return CreatedAtAction(nameof(GetDoctor), new { doctorId = doctor.Id }, doctor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating doctor");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{doctorId}")]
        public async Task<ActionResult<DoctorDto>> UpdateDoctor(int doctorId, [FromBody] UpdateDoctorRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var doctor = await _doctorService.UpdateDoctorAsync(doctorId, request);
                if (doctor == null)
                {
                    return NotFound(new { message = "Doctor not found" });
                }

                return Ok(doctor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating doctor {DoctorId}", doctorId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{doctorId}")]
        public async Task<ActionResult> DeleteDoctor(int doctorId)
        {
            try
            {
                var result = await _doctorService.DeleteDoctorAsync(doctorId);
                if (!result)
                {
                    return NotFound(new { message = "Doctor not found" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting doctor {DoctorId}", doctorId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("{doctorId}/schedule")]
        public async Task<ActionResult<IEnumerable<AppointmentSlotDto>>> GetDoctorSchedule(int doctorId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var slots = await _appointmentSlotService.GetSlotsByDoctorAsync(doctorId);
                return Ok(slots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting doctor schedule {DoctorId}", doctorId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("{doctorId}/appointments")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetDoctorAppointments(int doctorId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var appointments = await _appointmentService.GetAppointmentsByDoctorAsync(doctorId);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting doctor appointments {DoctorId}", doctorId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }
    }
}
