namespace AppointmentBookingSystem.Entities
{
    public class AppointmentSlot
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public AppointmentSlotStatus Status { get; set; } = AppointmentSlotStatus.Available;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        public Doctor Doctor { get; set; } = null!;
        public Appointment? Appointment { get; set; }
    }

    public enum AppointmentSlotStatus
    {
        Available = 1,
        Booked = 2,
        Cancelled = 3
    }
}

