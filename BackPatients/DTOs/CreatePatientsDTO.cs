using System.ComponentModel.DataAnnotations;

namespace BackPatients.DTOs
{
    public class CreatePatientsDTO
    {
        [Required(ErrorMessage = "El primer nombre es obligatorio")]
        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string LastName { get; set; } = string.Empty;
        [Required(ErrorMessage = "El tipo de documento es obligatorio")]
        public string DocumentType { get; set; } = string.Empty;
        [Required(ErrorMessage = "El número de documento es obligatorio")]
        [MinLength(5, ErrorMessage = "El número de documento debe tener al menos 5 caracteres")]
        public string DocumentNumber { get; set; } = string.Empty;
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateOnly? BirthDate { get; set; }
        public string? Email { get; set; }
    }
}
