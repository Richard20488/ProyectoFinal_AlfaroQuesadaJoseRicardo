using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AlfaroQuesadaJoseRicardo.Models
{
    public class Matricula
    {
        [Key]
        public int MatriculaId { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [StringLength(10, ErrorMessage = "El código no puede superar los 10 caracteres")]
        public string CodigoMatricula { get; set; } = string.Empty;

        [Required]
        public DateTime FechaMatricula { get; set; } = DateTime.Now;

        public int EstudianteId { get; set; }

        public Estudiante Estudiante { get; set; } = null!;

        public int CursoId { get; set; }

        public Curso Curso { get; set; } = null!;
    }
}
