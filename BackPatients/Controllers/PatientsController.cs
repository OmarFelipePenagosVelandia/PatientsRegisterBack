using BackPatients.DTOs;
using BackPatients.Models;
using BackPatients.Services;
using Microsoft.AspNetCore.Mvc;

namespace BackPatients.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientsService _patientService;

        public PatientsController(IPatientsService patientService)
        {
            _patientService = patientService;
        }

        // GET: api/<PatientsController>
        [HttpGet]
        public ActionResult<IEnumerable<Patients>> GetAllPatients()
        {
            var patients = _patientService.ListPatients();
            return Ok(patients);
        }

        // POST api/<PatientsController>
        [HttpPost]
        public ActionResult<Patients> Post([FromBody] CreatePatientsDTO patientDTO)
        {
            if(_patientService.ExistsDocument(patientDTO.DocumentType, patientDTO.DocumentNumber))
            {
                return BadRequest("El Paciente con ese documento ya existe");
            }

            var patient = _patientService.CreatePatient(patientDTO);
            return CreatedAtAction(nameof(GetAllPatients), new { id = patient.Id }, patient);
        }
    }
}
