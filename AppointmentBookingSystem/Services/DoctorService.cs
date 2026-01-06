using AppointmentBookingSystem.DTOs;
using AppointmentBookingSystem.Entities;
using AppointmentBookingSystem.Repositories;

namespace AppointmentBookingSystem.Services
{
    public interface IDoctorService
    {
        Task<DoctorDto?> GetDoctorByIdAsync(int doctorId);
        Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync();
        Task<Doctor?> CreateDoctorAsync(CreateDoctorRequest request);
        Task<Doctor?> UpdateDoctorAsync(int doctorId, UpdateDoctorRequest request);
        Task<bool> DeleteDoctorAsync(int doctorId);
    }

    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<DoctorService> _logger;

        public DoctorService(IDoctorRepository doctorRepository, IUserRepository userRepository, ILogger<DoctorService> logger)
        {
            _doctorRepository = doctorRepository;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<DoctorDto?> GetDoctorByIdAsync(int doctorId)
        {
            try
            {
                var doctor = await _doctorRepository.GetByIdAsync(doctorId);
                if (doctor == null)
                {
                    return null;
                }

                var user = await _userRepository.GetByIdAsync(doctor.Id);
                return MapToDto(doctor, user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting doctor {DoctorId}", doctorId);
                throw;
            }
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync()
        {
            try
            {
                var doctors = await _doctorRepository.GetAllActiveDoctorsAsync();
                var dtos = new List<DoctorDto>();

                foreach (var doctor in doctors)
                {
                    var user = await _userRepository.GetByIdAsync(doctor.Id);
                    if (user != null)
                    {
                        dtos.Add(MapToDto(doctor, user));
                    }
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all doctors");
                throw;
            }
        }

        public async Task<Doctor?> CreateDoctorAsync(CreateDoctorRequest request)
        {
            try
            {
                var existingUser = await _userRepository.GetByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    _logger.LogWarning("Doctor creation attempt with existing email: {Email}", request.Email);
                    return null;
                }

                var user = new User
                {
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    FullName = request.FullName,
                    PhoneNumber = request.PhoneNumber,
                    Role = UserRole.Doctor,
                    IsActive = true
                };

                await _userRepository.AddAsync(user);

                var doctor = new Doctor
                {
                    UserId = user.Id.ToString(),
                    Specialization = request.Specialization,
                    LicenseNumber = request.LicenseNumber,
                    Bio = request.Bio,
                    IsActive = true
                };

                await _doctorRepository.AddAsync(doctor);
                _logger.LogInformation("Doctor created successfully: {Email}", request.Email);
                return doctor;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating doctor: {Email}", request.Email);
                throw;
            }
        }

        public async Task<Doctor?> UpdateDoctorAsync(int doctorId, UpdateDoctorRequest request)
        {
            try
            {
                var doctor = await _doctorRepository.GetByIdAsync(doctorId);
                if (doctor == null)
                {
                    return null;
                }

                if (!string.IsNullOrEmpty(request.Specialization))
                {
                    doctor.Specialization = request.Specialization;
                }

                if (!string.IsNullOrEmpty(request.Bio))
                {
                    doctor.Bio = request.Bio;
                }

                if (request.IsActive.HasValue)
                {
                    doctor.IsActive = request.IsActive.Value;
                }

                doctor.UpdatedAt = DateTime.UtcNow;
                _doctorRepository.Update(doctor);
                await _doctorRepository.SaveChangesAsync();

                _logger.LogInformation("Doctor updated successfully: {DoctorId}", doctorId);
                return doctor;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating doctor {DoctorId}", doctorId);
                throw;
            }
        }

        public async Task<bool> DeleteDoctorAsync(int doctorId)
        {
            try
            {
                var doctor = await _doctorRepository.GetByIdAsync(doctorId);
                if (doctor == null)
                {
                    return false;
                }

                _doctorRepository.Remove(doctor);
                await _doctorRepository.SaveChangesAsync();

                _logger.LogInformation("Doctor deleted successfully: {DoctorId}", doctorId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting doctor {DoctorId}", doctorId);
                throw;
            }
        }

        private DoctorDto MapToDto(Doctor doctor, User? user)
        {
            return new DoctorDto
            {
                Id = doctor.Id,
                FullName = user?.FullName ?? string.Empty,
                Email = user?.Email ?? string.Empty,
                Specialization = doctor.Specialization,
                LicenseNumber = doctor.LicenseNumber,
                Bio = doctor.Bio,
                IsActive = doctor.IsActive
            };
        }
    }
}
