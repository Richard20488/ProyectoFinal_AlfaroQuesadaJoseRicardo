using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AlfaroQuesadaJoseRicardo.Models
{
    public class Carrera
    {
        [Key]
        public int CarreraId { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [StringLength(10, ErrorMessage = "El código de la carrera no puede pasar de los 10 caracteres")]
        public string CodigoCarrera { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede pasar de los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe indicar los cupos")]
        [Range(1, 500, ErrorMessage = "Los cupos deben estar entre 1 y 500")]
        public int Cupos { get; set; }

        [Required(ErrorMessage = "Los requisitos son obligatorios")]
        public string Requisitos { get; set; } = string.Empty;

        public ICollection<Estudiante> Estudiantes { get; set; }
            = new List<Estudiante>();

        public ICollection<Curso> Cursos { get; set; }
            = new List<Curso>();
    }
}
