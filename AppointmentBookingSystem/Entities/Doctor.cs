namespace AppointmentBookingSystem.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public string LicenseNumber { get; set; } = null!;
        public string? Bio { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<AppointmentSlot> AppointmentSlots { get; set; } = new List<AppointmentSlot>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
