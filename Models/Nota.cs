using System.ComponentModel.DataAnnotations;

namespace MVCodeFirstAlumnos.Models
{
    public class Nota
    {
        public int Id { get; set; }

        public decimal Valor { get; set; }

        public DateTime FechaRegistro { get; set; }

        [StringLength(500)]
        public string Observaciones { get; set; }

        // Claves foráneas
        public string AlumnoId { get; set; }
        public virtual ApplicationUser Alumno { get; set; }

        public int ParcialId { get; set; }
        public virtual Parcial Parcial { get; set; }

        public int InscripcionId { get; set; }
        public virtual Inscripcion Inscripcion { get; set; }

        public Nota()
        {
            FechaRegistro = DateTime.Now;
        }

        // Propiedad calculada
        public bool Aprobado => Valor >= 6;
    }
}