using ApiPaciente.Interfaces;
using ApiPaciente.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiPaciente.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatient _patientRepository;

        public PatientController(IPatient patientRepository)
        {
            _patientRepository = patientRepository;
        }

        // GET api/Patient
        [HttpGet]
        public ActionResult<Reply> GetListPatients()
        {
            return Ok(_patientRepository.GetListPatients());
        }

        // GET api/Patient/5
        [HttpGet("{id:int}")]
        public ActionResult<Reply> GetPatientById(int id)
        {
            var reply = _patientRepository.GetPatientById(id);
            return reply.Flag ? Ok(reply) : NotFound(reply);
        }

        // POST api/Patient  -> Id = 0 crea, Id > 0 edita
        [HttpPost]
        public ActionResult<Reply> CreateOrUpdate([FromBody] PatientModel patient)
        {
            var reply = _patientRepository.CreateOrUpdate(patient);
            return reply.Flag ? Ok(reply) : BadRequest(reply);
        }

        // DELETE api/Patient/5
        [HttpDelete("{id:int}")]
        public ActionResult<Reply> DeletePatient(int id)
        {
            var reply = _patientRepository.DeletePatient(id);
            return reply.Flag ? Ok(reply) : NotFound(reply);
        }

        // GET api/Patient/documentos
        [HttpGet("documentos")]
        public ActionResult<Reply> GetDocumentos()
        {
            return Ok(_patientRepository.GetDocumentos());
        }
    }
}
