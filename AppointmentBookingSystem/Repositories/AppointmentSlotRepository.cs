using AppointmentBookingSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystem.Repositories
{
    public interface IAppointmentSlotRepository : IRepository<AppointmentSlot>
    {
        Task<IEnumerable<AppointmentSlot>> GetAvailableSlotsByDoctorAsync(int doctorId);
        Task<IEnumerable<AppointmentSlot>> GetSlotsByDoctorAsync(int doctorId);
        Task<AppointmentSlot?> GetSlotWithAppointmentAsync(int slotId);
    }

    public class AppointmentSlotRepository : Repository<AppointmentSlot>, IAppointmentSlotRepository
    {
        public AppointmentSlotRepository(Data.AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AppointmentSlot>> GetAvailableSlotsByDoctorAsync(int doctorId)
        {
            return await _dbSet
                .Where(s => s.DoctorId == doctorId && s.Status == AppointmentSlotStatus.Available)
                .OrderBy(s => s.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSlot>> GetSlotsByDoctorAsync(int doctorId)
        {
            return await _dbSet
                .Where(s => s.DoctorId == doctorId)
                .OrderBy(s => s.StartTime)
                .ToListAsync();
        }

        public async Task<AppointmentSlot?> GetSlotWithAppointmentAsync(int slotId)
        {
            return await _dbSet
                .Include(s => s.Appointment)
                .FirstOrDefaultAsync(s => s.Id == slotId);
        }
    }
}
