using ClinicManagement.Enums;

namespace ClinicManagement.Entities
{
    public class Appointment : BaseEntity
    {


        public DateTime StartTime {  get; set; }
        public DateTime EndTime {  get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;


        #region Relations
        // Patient 1-M Appointments
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = default!;


        // Doctor 1-M Appointments
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = default!; 
        #endregion
    }
}
