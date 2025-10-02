using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MVCodeFirstAlumnos.Models
{
    public class Materia
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        public int CantidadHoras { get; set; }

        public int Cuatrimestre { get; set; }

        public int Año { get; set; }

        // Clave foránea al profesor
        public string? ProfesorId { get; set; }
        [ValidateNever]
        public virtual ApplicationUser? Profesor { get; set; }

        // Propiedades de navegación
        public virtual ICollection<Inscripcion> Inscripciones { get; set; }
        public virtual ICollection<Parcial> Parciales { get; set; }

        public Materia()
        {
            Inscripciones = new HashSet<Inscripcion>();
            Parciales = new HashSet<Parcial>();
        }
    }
}