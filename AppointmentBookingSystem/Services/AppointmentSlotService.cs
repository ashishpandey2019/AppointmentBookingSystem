using AppointmentBookingSystem.DTOs;
using AppointmentBookingSystem.Entities;
using AppointmentBookingSystem.Repositories;

namespace AppointmentBookingSystem.Services
{
    public interface IAppointmentSlotService
    {
        Task<AppointmentSlotDto?> GetSlotByIdAsync(int slotId);
        Task<IEnumerable<AppointmentSlotDto>> GetAvailableSlotsByDoctorAsync(int doctorId);
        Task<IEnumerable<AppointmentSlotDto>> GetSlotsByDoctorAsync(int doctorId);
        Task<AppointmentSlot?> CreateSlotAsync(CreateAppointmentSlotRequest request);
        Task<bool> DeleteSlotAsync(int slotId);
    }

    public class AppointmentSlotService : IAppointmentSlotService
    {
        private readonly IAppointmentSlotRepository _slotRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly ILogger<AppointmentSlotService> _logger;

        public AppointmentSlotService(IAppointmentSlotRepository slotRepository, IDoctorRepository doctorRepository, ILogger<AppointmentSlotService> logger)
        {
            _slotRepository = slotRepository;
            _doctorRepository = doctorRepository;
            _logger = logger;
        }

        public async Task<AppointmentSlotDto?> GetSlotByIdAsync(int slotId)
        {
            try
            {
                var slot = await _slotRepository.GetByIdAsync(slotId);
                return slot == null ? null : MapToDto(slot);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting slot {SlotId}", slotId);
                throw;
            }
        }

        public async Task<IEnumerable<AppointmentSlotDto>> GetAvailableSlotsByDoctorAsync(int doctorId)
        {
            try
            {
                var doctor = await _doctorRepository.GetByIdAsync(doctorId);
                if (doctor == null)
                {
                    _logger.LogWarning("Doctor not found: {DoctorId}", doctorId);
                    return new List<AppointmentSlotDto>();
                }

                var slots = await _slotRepository.GetAvailableSlotsByDoctorAsync(doctorId);
                return slots.Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available slots for doctor {DoctorId}", doctorId);
                throw;
            }
        }

        public async Task<IEnumerable<AppointmentSlotDto>> GetSlotsByDoctorAsync(int doctorId)
        {
            try
            {
                var doctor = await _doctorRepository.GetByIdAsync(doctorId);
                if (doctor == null)
                {
                    _logger.LogWarning("Doctor not found: {DoctorId}", doctorId);
                    return new List<AppointmentSlotDto>();
                }

                var slots = await _slotRepository.GetSlotsByDoctorAsync(doctorId);
                return slots.Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting slots for doctor {DoctorId}", doctorId);
                throw;
            }
        }

        public async Task<AppointmentSlot?> CreateSlotAsync(CreateAppointmentSlotRequest request)
        {
            try
            {
                var doctor = await _doctorRepository.GetByIdAsync(request.DoctorId);
                if (doctor == null)
                {
                    _logger.LogWarning("Doctor not found for slot creation: {DoctorId}", request.DoctorId);
                    return null;
                }

                if (request.StartTime >= request.EndTime)
                {
                    _logger.LogWarning("Invalid slot times: StartTime >= EndTime");
                    return null;
                }

                var slot = new AppointmentSlot
                {
                    DoctorId = request.DoctorId,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    Status = AppointmentSlotStatus.Available
                };

                await _slotRepository.AddAsync(slot);
                _logger.LogInformation("Appointment slot created for doctor {DoctorId}", request.DoctorId);
                return slot;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment slot for doctor {DoctorId}", request.DoctorId);
                throw;
            }
        }

        public async Task<bool> DeleteSlotAsync(int slotId)
        {
            try
            {
                var slot = await _slotRepository.GetByIdAsync(slotId);
                if (slot == null)
                {
                    return false;
                }

                _slotRepository.Remove(slot);
                await _slotRepository.SaveChangesAsync();

                _logger.LogInformation("Appointment slot deleted: {SlotId}", slotId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting appointment slot {SlotId}", slotId);
                throw;
            }
        }

        private AppointmentSlotDto MapToDto(AppointmentSlot slot)
        {
            return new AppointmentSlotDto
            {
                Id = slot.Id,
                DoctorId = slot.DoctorId,
                StartTime = slot.StartTime,
                EndTime = slot.EndTime,
                Status = slot.Status
            };
        }
    }
}
