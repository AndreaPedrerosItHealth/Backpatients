using ApiPaciente.Models;

namespace ApiPaciente.Interfaces
{
    public interface IPatient
    {
        Reply GetListPatients();

        Reply GetPatientById(int id);

        Reply CreateOrUpdate(PatientModel patient);

        Reply DeletePatient(int id);

        Reply GetDocumentos();

    }
}
