using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MVCodeFirstAlumnos.Models
{
    public class Parcial
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        public DateTime Fecha { get; set; }

        public decimal NotaMaxima { get; set; }

        public decimal NotaMinima { get; set; }

        // Clave foránea
        public int? MateriaId { get; set; }
        [ValidateNever]
        public virtual Materia? Materia { get; set; }

        // Propiedades de navegación
        public virtual ICollection<Nota> Notas { get; set; }

        public Parcial()
        {
            Notas = new HashSet<Nota>();
            NotaMaxima = 10;
            NotaMinima = 1;
        }
    }
}