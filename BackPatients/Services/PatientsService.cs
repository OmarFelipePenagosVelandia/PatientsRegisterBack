using BackPatients.DTOs;
using BackPatients.Models;

namespace BackPatients.Services
{
    public class PatientsService : IPatientsService
    {
        private readonly List<Patients> _patients = new();
        private readonly object _lock = new();
        private int _nextId = 1;
        public IReadOnlyList<Patients> ListPatients()
        {
            lock (_lock)
            {
                return _patients.ToList();
            }
        }
        public Patients CreatePatient(CreatePatientsDTO patientDTO)
        {
            lock (_lock)
            {
                var patient = new Patients
                {
                    Id = _nextId++,
                    FirstName = patientDTO.FirstName.Trim(),
                    LastName = patientDTO.LastName.Trim(),
                    DocumentType = patientDTO.DocumentType.Trim(),
                    DocumentNumber = patientDTO.DocumentNumber.Trim(),
                    BirthDate = patientDTO.BirthDate,
                    Email = string.IsNullOrWhiteSpace(patientDTO.Email) ? null : patientDTO.Email.Trim()
                };
                _patients.Add(patient);
                return patient;
            }
        }

        public bool ExistsDocument(string documentType, string documentNumber)
        {
            lock (_lock)
            {
                return _patients.Any(p => p.DocumentType.Equals(documentType.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                          p.DocumentNumber.Equals(documentNumber.Trim()));
            }
        }
    }
}
