using AppointmentBookingSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystem.Repositories
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        Task<Doctor?> GetDoctorWithSlotsAsync(int doctorId);
        Task<IEnumerable<Doctor>> GetAllActiveDoctorsAsync();
    }

    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(Data.AppDbContext context) : base(context)
        {
        }

        public async Task<Doctor?> GetDoctorWithSlotsAsync(int doctorId)
        {
            return await _dbSet
                .Include(d => d.AppointmentSlots)
                .FirstOrDefaultAsync(d => d.Id == doctorId);
        }

        public async Task<IEnumerable<Doctor>> GetAllActiveDoctorsAsync()
        {
            return await _dbSet
                .Where(d => d.IsActive)
                .ToListAsync();
        }
    }
}
