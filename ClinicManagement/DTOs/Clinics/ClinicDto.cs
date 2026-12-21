namespace ClinicManagement.DTOs.Clinics
{
    // DTO -> data transfer object
    // carry data instead of exposing the real entity
    public class ClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Speciality { get; set; } = default!;
        public string Location { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public bool IsActive { get; set; }

    }
}
