namespace BackPatients.Models
{
    public class Patients
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
        public DateOnly? BirthDate { get; set; }
        public string? Email { get; set; } = string.Empty;
    }
}
