
using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AlfaroQuesadaJoseRicardo.Models
{
    public class Estudiante
    {
        [Key]
        public int EstudianteId { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [StringLength(10, ErrorMessage = "El código no puede superar los 10 caracteres")]
        public string CodigoEstudiante { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre completo no puede superar los 100 caracteres")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido")]
        [StringLength(100, ErrorMessage = "El correo no puede superar los 100 caracteres")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(20, ErrorMessage = "El teléfono no puede superar los 20 caracteres")]
        public string Telefono { get; set; } = string.Empty;

        public int CarreraId { get; set; }

        public Carrera Carrera { get; set; } = null!;

        public string? IdentityUserId { get; set; }

        public ICollection<Matricula> Matriculas { get; set; }
            = new List<Matricula>();
    }
}
