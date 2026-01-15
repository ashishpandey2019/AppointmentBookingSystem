using AppointmentBookingSystem.Data;

namespace AppointmentBookingSystem.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IDoctorRepository Doctors { get; }
        IAppointmentSlotRepository AppointmentSlots { get; }
        IAppointmentRepository Appointments { get; }
        Task<int> SaveChangesAsync();
        Task<bool> BeginTransactionAsync();
        Task<bool> CommitTransactionAsync();
        Task<bool> RollbackTransactionAsync();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IUserRepository? _userRepository;
        private IDoctorRepository? _doctorRepository;
        private IAppointmentSlotRepository? _appointmentSlotRepository;
        private IAppointmentRepository? _appointmentRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IUserRepository Users
        {
            get => _userRepository ??= new UserRepository(_context);
        }

        public IDoctorRepository Doctors
        {
            get => _doctorRepository ??= new DoctorRepository(_context);
        }

        public IAppointmentSlotRepository AppointmentSlots
        {
            get => _appointmentSlotRepository ??= new AppointmentSlotRepository(_context);
        }

        public IAppointmentRepository Appointments
        {
            get => _appointmentRepository ??= new AppointmentRepository(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> BeginTransactionAsync()
        {
            await _context.Database.BeginTransactionAsync();
            return true;
        }

        public async Task<bool> CommitTransactionAsync()
        {
            try
            {
                await _context.Database.CommitTransactionAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RollbackTransactionAsync()
        {
            try
            {
                await _context.Database.RollbackTransactionAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
