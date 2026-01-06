using AppointmentBookingSystem.DTOs;
using AppointmentBookingSystem.Entities;
using AppointmentBookingSystem.Repositories;

namespace AppointmentBookingSystem.Services
{
    public interface IAppointmentService
    {
        Task<AppointmentDto?> GetAppointmentByIdAsync(int appointmentId);
        Task<IEnumerable<AppointmentDto>> GetAppointmentsByUserAsync(int userId);
        Task<IEnumerable<AppointmentDto>> GetAppointmentsByDoctorAsync(int doctorId);
        Task<Appointment?> BookAppointmentAsync(int userId, BookAppointmentRequest request);
        Task<Appointment?> UpdateAppointmentStatusAsync(int appointmentId, UpdateAppointmentStatusRequest request);
        Task<bool> CancelAppointmentAsync(int appointmentId);
    }

    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IAppointmentSlotRepository _slotRepository;
        private readonly IUserRepository _userRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly ILogger<AppointmentService> _logger;

        public AppointmentService(
            IAppointmentRepository appointmentRepository,
            IAppointmentSlotRepository slotRepository,
            IUserRepository userRepository,
            IDoctorRepository doctorRepository,
            ILogger<AppointmentService> logger)
        {
            _appointmentRepository = appointmentRepository;
            _slotRepository = slotRepository;
            _userRepository = userRepository;
            _doctorRepository = doctorRepository;
            _logger = logger;
        }

        public async Task<AppointmentDto?> GetAppointmentByIdAsync(int appointmentId)
        {
            try
            {
                var appointment = await _appointmentRepository.GetAppointmentWithDetailsAsync(appointmentId);
                return appointment == null ? null : MapToDto(appointment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting appointment {AppointmentId}", appointmentId);
                throw;
            }
        }

        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByUserAsync(int userId)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found: {UserId}", userId);
                    return new List<AppointmentDto>();
                }

                var appointments = await _appointmentRepository.GetAppointmentsByUserAsync(userId);
                return appointments.Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting appointments for user {UserId}", userId);
                throw;
            }
        }

        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByDoctorAsync(int doctorId)
        {
            try
            {
                var doctor = await _doctorRepository.GetByIdAsync(doctorId);
                if (doctor == null)
                {
                    _logger.LogWarning("Doctor not found: {DoctorId}", doctorId);
                    return new List<AppointmentDto>();
                }

                var appointments = await _appointmentRepository.GetAppointmentsByDoctorAsync(doctorId);
                return appointments.Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting appointments for doctor {DoctorId}", doctorId);
                throw;
            }
        }

        public async Task<Appointment?> BookAppointmentAsync(int userId, BookAppointmentRequest request)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found for appointment booking: {UserId}", userId);
                    return null;
                }

                var slot = await _slotRepository.GetSlotWithAppointmentAsync(request.AppointmentSlotId);
                if (slot == null)
                {
                    _logger.LogWarning("Appointment slot not found: {SlotId}", request.AppointmentSlotId);
                    return null;
                }

                if (slot.Status != AppointmentSlotStatus.Available)
                {
                    _logger.LogWarning("Appointment slot is not available: {SlotId}", request.AppointmentSlotId);
                    return null;
                }

                var appointment = new Appointment
                {
                    UserId = userId,
                    DoctorId = slot.DoctorId,
                    AppointmentSlotId = request.AppointmentSlotId,
                    Notes = request.Notes,
                    Status = AppointmentStatus.Scheduled
                };

                slot.Status = AppointmentSlotStatus.Booked;

                await _appointmentRepository.AddAsync(appointment);
                _slotRepository.Update(slot);
                await _slotRepository.SaveChangesAsync();

                _logger.LogInformation("Appointment booked successfully for user {UserId}, slot {SlotId}", userId, request.AppointmentSlotId);
                return appointment;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error booking appointment for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Appointment?> UpdateAppointmentStatusAsync(int appointmentId, UpdateAppointmentStatusRequest request)
        {
            try
            {
                var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
                if (appointment == null)
                {
                    return null;
                }

                appointment.Status = request.Status;
                appointment.UpdatedAt = DateTime.UtcNow;

                _appointmentRepository.Update(appointment);
                await _appointmentRepository.SaveChangesAsync();

                _logger.LogInformation("Appointment status updated: {AppointmentId}, Status: {Status}", appointmentId, request.Status);
                return appointment;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating appointment status {AppointmentId}", appointmentId);
                throw;
            }
        }

        public async Task<bool> CancelAppointmentAsync(int appointmentId)
        {
            try
            {
                var appointment = await _appointmentRepository.GetAppointmentWithDetailsAsync(appointmentId);
                if (appointment == null)
                {
                    return false;
                }

                appointment.Status = AppointmentStatus.Cancelled;
                appointment.UpdatedAt = DateTime.UtcNow;

                var slot = appointment.AppointmentSlot;
                slot.Status = AppointmentSlotStatus.Available;

                _appointmentRepository.Update(appointment);
                _slotRepository.Update(slot);
                await _appointmentRepository.SaveChangesAsync();

                _logger.LogInformation("Appointment cancelled: {AppointmentId}", appointmentId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling appointment {AppointmentId}", appointmentId);
                throw;
            }
        }

        private AppointmentDto MapToDto(Appointment appointment)
        {
            return new AppointmentDto
            {
                Id = appointment.Id,
                UserId = appointment.UserId,
                DoctorId = appointment.DoctorId,
                AppointmentSlotId = appointment.AppointmentSlotId,
                StartTime = appointment.AppointmentSlot.StartTime,
                EndTime = appointment.AppointmentSlot.EndTime,
                Notes = appointment.Notes,
                Status = appointment.Status,
                CreatedAt = appointment.CreatedAt
            };
        }
    }
}
