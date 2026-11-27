using BackPatients.DTOs;
using BackPatients.Models;

namespace BackPatients.Services
{
    public interface IPatientsService
    {
        IReadOnlyList<Patients> ListPatients();
        Patients CreatePatient(CreatePatientsDTO patientDTO);
        bool ExistsDocument(string documentType, string documentNumber);
    }
}
