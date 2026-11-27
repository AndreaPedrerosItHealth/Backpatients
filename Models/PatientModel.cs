using System.ComponentModel.DataAnnotations;
using ApiPaciente.Repositore;

namespace ApiPaciente.Models
{
    public class PatientModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        public string Apellido { get; set; } = string.Empty;

        // Es el id del tipo de documento (ver GET api/Patient/documentos)
        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        [TipoDocumentoValido(ErrorMessage = "El tipo de documento no es válido.")]
        public int? TipoDocumento { get; set; }

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [MinLength(5, ErrorMessage = "El número de documento debe tener mínimo 5 caracteres.")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        public DateTime? FechaNacimiento { get; set; }

        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "El correo no tiene un formato válido.")]
        public string? Correo { get; set; }
    }

    /// <summary>
    /// Valida que el id del tipo de documento exista en la lista de tipos de documento.
    /// Si el valor es null no valida nada; de eso se encarga [Required].
    /// </summary>
    public class TipoDocumentoValidoAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            return value is not int id || PatiensRepository.Documentos.Any(d => d.id == id);
        }
    }

    public class TipoDocumento
    {
        public int id { get; set; }
        public string nombreTipoD { get; set; }
    }

    public class Reply
    {
        public bool Flag { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
    }
}
