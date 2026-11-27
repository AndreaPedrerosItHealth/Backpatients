using System.ComponentModel.DataAnnotations;
using ApiPaciente.Interfaces;
using ApiPaciente.Models;

namespace ApiPaciente.Repositore
{
    public class PatiensRepository : IPatient
    {
        List<PatientModel> Patients = new List<PatientModel>();

        public static readonly List<TipoDocumento> Documentos = new()
        {
            new TipoDocumento { id = 1,  nombreTipoD = "CC - Cédula de ciudadanía" },
            new TipoDocumento { id = 2,  nombreTipoD = "TI - Tarjeta de identidad" },
            new TipoDocumento { id = 3,  nombreTipoD = "RC - Registro civil" },
            new TipoDocumento { id = 4,  nombreTipoD = "CE - Cédula de extranjería" },
            new TipoDocumento { id = 5,  nombreTipoD = "PA - Pasaporte" },
            new TipoDocumento { id = 6,  nombreTipoD = "PE - Permiso especial de permanencia" },
            new TipoDocumento { id = 7,  nombreTipoD = "PT - Permiso por protección temporal" },
            new TipoDocumento { id = 8,  nombreTipoD = "CD - Carné diplomático" },
            new TipoDocumento { id = 9,  nombreTipoD = "MS - Menor sin identificación" },
            new TipoDocumento { id = 10, nombreTipoD = "AS - Adulto sin identificación" }
        };

        public Reply GetListPatients()
        {
            return new Reply
            {
                Flag = true,
                Message = Patients.Count() > 0 ? "Lista de pacientes retornada correctamente" : "No existen pacientes",
                Data = Patients

            };
        }

        public Reply GetPatientById(int id)
        {
            var patient = Patients.FirstOrDefault(x => x.Id == id);

            if (patient == null)
            {
                return new Reply
                {
                    Flag = false,
                    Message = "El paciente ingresado no existe",
                    Data = null

                };
            }

            return new Reply
            {
                Flag = true,
                Message = "Paciente retornado correctamente",
                Data = patient

            };
        }

        public Reply CreateOrUpdate(PatientModel patient)
        {
            if (patient == null)
            {
                return new Reply
                {
                    Flag = false,
                    Message = "Debe ingresar un paciente",
                    Data = null

                };
            }

            // Quitamos espacios al inicio y al final para que "   " o " 123 " no pasen las validaciones
            patient.Nombre = patient.Nombre?.Trim() ?? string.Empty;
            patient.Apellido = patient.Apellido?.Trim() ?? string.Empty;
            patient.NumeroDocumento = patient.NumeroDocumento?.Trim() ?? string.Empty;
            patient.Correo = string.IsNullOrWhiteSpace(patient.Correo) ? null : patient.Correo.Trim();

            // Ejecutamos las validaciones definidas en PatientModel (Required, MinLength, RegularExpression)
            var errores = new List<ValidationResult>();
            bool esValido = Validator.TryValidateObject(patient, new ValidationContext(patient), errores, validateAllProperties: true);

            if (!esValido)
            {
                return new Reply
                {
                    Flag = false,
                    Message = "El paciente tiene datos inválidos",
                    Data = errores.Select(e => e.ErrorMessage).ToList()
                };
            }

            if (patient.Id == 0)
            {
                //Agregamos un nuevo id. Se usa el máximo y no el conteo para no repetir ids después de eliminar pacientes
                patient.Id = Patients.Count == 0 ? 1 : Patients.Max(x => x.Id) + 1;
                Patients.Add(patient);

                return new Reply
                {
                    Flag = true,
                    Message = "Paciente creado correctamente",
                    Data = patient
                };
            }
            else
            {
                int index = Patients.FindIndex(x => x.Id == patient.Id);

                if (index == -1)
                {
                    return new Reply
                    {
                        Flag = false,
                        Message = "Paciente no encontrado",
                        Data = null
                    };
                }
                else
                {
                    Patients[index] = patient;

                    return new Reply
                    {
                        Flag = true,
                        Message = "Paciente editado correctamente",
                        Data = patient
                    };
                }
            }
        }

        public Reply DeletePatient(int id)
        {
            var patient = Patients.FirstOrDefault(x => x.Id == id);

            if (patient == null)
            {
                return new Reply
                {
                    Flag = false,
                    Message = "El paciente ingresado no existe",
                    Data = null
                };
            }

            Patients.RemoveAll(x => x.Id == id);

            return new Reply
            {
                Flag = true,
                Message = "El paciente ingresado ha sido eliminado",
                Data = null
            };

        }

        public Reply GetDocumentos()
        {
            return new Reply
            {
                Flag = true,
                Message = Documentos.Count() > 0 ? "Lista de documentos retornada correctamente" : "No existen tipos de documentos",
                Data = Documentos

            };
        }
    }
}
