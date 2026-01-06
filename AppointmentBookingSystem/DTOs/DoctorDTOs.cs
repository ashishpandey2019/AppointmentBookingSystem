namespace AppointmentBookingSystem.DTOs
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public string LicenseNumber { get; set; } = null!;
        public string? Bio { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateDoctorRequest
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public string LicenseNumber { get; set; } = null!;
        public string? Bio { get; set; }
    }

    public class UpdateDoctorRequest
    {
        public string? Specialization { get; set; }
        public string? Bio { get; set; }
        public bool? IsActive { get; set; }
    }
}
