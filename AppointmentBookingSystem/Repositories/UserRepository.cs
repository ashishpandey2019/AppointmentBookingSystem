using AppointmentBookingSystem.Entities;

namespace AppointmentBookingSystem.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
    }

    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(Data.AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await Task.FromResult(_dbSet.FirstOrDefault(u => u.Email == email));
        }
    }
}
