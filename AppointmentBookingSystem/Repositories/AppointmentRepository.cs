using AppointmentBookingSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystem.Repositories
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetAppointmentsByUserAsync(int userId);
        Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId);
        Task<Appointment?> GetAppointmentWithDetailsAsync(int appointmentId);
    }

    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(Data.AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByUserAsync(int userId)
        {
            return await _dbSet
                .Include(a => a.AppointmentSlot)
                .Include(a => a.Doctor)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AppointmentSlot.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId)
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.AppointmentSlot)
                .Where(a => a.DoctorId == doctorId)
                .OrderBy(a => a.AppointmentSlot.StartTime)
                .ToListAsync();
        }

        public async Task<Appointment?> GetAppointmentWithDetailsAsync(int appointmentId)
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.Doctor)
                .Include(a => a.AppointmentSlot)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);
        }
    }
}
