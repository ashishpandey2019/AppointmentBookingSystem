using AppointmentBookingSystem.Entities;

namespace AppointmentBookingSystem.Data
{
    public static class DbSeeder
    {
        public static void SeedDefaultData(AppDbContext context)
        {
            // Only seed if database is empty
            if (context.Users.Any())
                return;

            // Create default admin user
            var adminUser = new User
            {
                Email = "admin@hospital.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                FullName = "Hospital Admin",
                PhoneNumber = "+1-555-0100",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.Add(adminUser);
            context.SaveChanges();

            // Create sample doctors
            var doctorUsers = new List<User>
            {
                new User
                {
                    Email = "dr.smith@hospital.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor123!"),
                    FullName = "Dr. John Smith",
                    PhoneNumber = "+1-555-0101",
                    Role = UserRole.Doctor,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Email = "dr.patel@hospital.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor123!"),
                    FullName = "Dr. Priya Patel",
                    PhoneNumber = "+1-555-0102",
                    Role = UserRole.Doctor,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    Email = "dr.williams@hospital.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor123!"),
                    FullName = "Dr. Michael Williams",
                    PhoneNumber = "+1-555-0103",
                    Role = UserRole.Doctor,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Users.AddRange(doctorUsers);
            context.SaveChanges();

            // Create doctor profiles
            var doctors = new List<Doctor>
            {
                new Doctor
                {
                    UserId = doctorUsers[0].Id.ToString(),
                    Specialization = "Cardiology",
                    LicenseNumber = "MD-2024-001",
                    Bio = "Board-certified cardiologist with 10+ years of experience",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Doctor
                {
                    UserId = doctorUsers[1].Id.ToString(),
                    Specialization = "General Practice",
                    LicenseNumber = "MD-2024-002",
                    Bio = "Experienced general practitioner focusing on preventive care",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Doctor
                {
                    UserId = doctorUsers[2].Id.ToString(),
                    Specialization = "Orthopedics",
                    LicenseNumber = "MD-2024-003",
                    Bio = "Specialist in musculoskeletal surgery and sports medicine",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.Doctors.AddRange(doctors);
            context.SaveChanges();

            // Create sample appointment slots
            var today = DateTime.UtcNow.Date;
            var slots = new List<AppointmentSlot>();

            // Create slots for next 7 days
            for (int d = 0; d < 7; d++)
            {
                var date = today.AddDays(d);
                
                // Skip weekends
                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    continue;

                // Create 4 slots per day per doctor (9am, 10:30am, 2pm, 3:30pm)
                var times = new[] { 9, 10, 14, 15 };
                var minutes = new[] { 0, 30, 0, 30 };

                foreach (var doctor in doctors)
                {
                    for (int i = 0; i < times.Length; i++)
                    {
                        var startTime = date.AddHours(times[i]).AddMinutes(minutes[i]);
                        var endTime = startTime.AddMinutes(30);

                        slots.Add(new AppointmentSlot
                        {
                            DoctorId = doctor.Id,
                            StartTime = startTime,
                            EndTime = endTime,
                            Status = AppointmentSlotStatus.Available,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            context.AppointmentSlots.AddRange(slots);
            context.SaveChanges();

            // Create sample test user
            var testUser = new User
            {
                Email = "patient@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Patient123!"),
                FullName = "John Patient",
                PhoneNumber = "+1-555-0200",
                Role = UserRole.User,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.Add(testUser);
            context.SaveChanges();
        }
    }
}
