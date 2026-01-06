using AppointmentBookingSystem.Entities;

namespace AppointmentBookingSystem.DTOs
{
    public class AppointmentSlotDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public AppointmentSlotStatus Status { get; set; }
    }

    public class CreateAppointmentSlotRequest
    {
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class AppointmentDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int DoctorId { get; set; }
        public int AppointmentSlotId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Notes { get; set; }
        public AppointmentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BookAppointmentRequest
    {
        public int AppointmentSlotId { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateAppointmentStatusRequest
    {
        public AppointmentStatus Status { get; set; }
    }
}
