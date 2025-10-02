using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MVCodeFirstAlumnos.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(100)]
        public string Apellido { get; set; }

        [StringLength(20)]
        public string DNI { get; set; }

        public DateTime FechaNacimiento { get; set; }

        [StringLength(200)]
        public string Direccion { get; set; }

        // Propiedades de navegación
        public virtual ICollection<Inscripcion> Inscripciones { get; set; }
        public virtual ICollection<Materia> MateriasADictar { get; set; }
        public virtual ICollection<Nota> Notas { get; set; }

        public ApplicationUser()
        {
            Inscripciones = new HashSet<Inscripcion>();
            MateriasADictar = new HashSet<Materia>();
            Notas = new HashSet<Nota>();
        }

        // Propiedades calculadas
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}
