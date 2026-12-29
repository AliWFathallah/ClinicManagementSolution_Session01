using ClinicManagement.Enums;

namespace ClinicManagement.Entities
{
    public class Doctor : BaseEntity
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Title Title { get; set; }
        public int YearsOfExperience { get; set; }

        #region Relations
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = default!;


        public ICollection<Appointment> Appointments { get; set; } = [];
        #endregion


    }
}
