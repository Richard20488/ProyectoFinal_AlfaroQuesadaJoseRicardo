using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AlfaroQuesadaJoseRicardo.Models
{
    public class Curso
    {
        [Key]
        public int CursoId { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [StringLength(10, ErrorMessage = "El código no puede superar los 10 caracteres")]
        public string CodigoCurso { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del curso es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nivel es obligatorio")]
        [StringLength(50, ErrorMessage = "El nivel no puede superar los 50 caracteres")]
        public string Nivel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe indicar los cupos")]
        [Range(1, 500, ErrorMessage = "Los cupos deben estar entre 1 y 500")]
        public int Cupos { get; set; }

        public int CarreraId { get; set; }

        public Carrera Carrera { get; set; } = null!;

        public int DocenteId { get; set; }

        public Docente Docente { get; set; } = null!;

        public ICollection<Matricula> Matriculas { get; set; }
            = new List<Matricula>();
    }
}
