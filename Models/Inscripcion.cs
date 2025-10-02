namespace MVCodeFirstAlumnos.Models
{
    public class Inscripcion
    {
        public int Id { get; set; }

        public DateTime FechaInscripcion { get; set; }

        public bool Activa { get; set; }

        // Claves foráneas
        public string AlumnoId { get; set; }
        public virtual ApplicationUser Alumno { get; set; }

        public int MateriaId { get; set; }
        public virtual Materia Materia { get; set; }

        // Propiedades de navegación
        public virtual ICollection<Nota> Notas { get; set; }

        public Inscripcion()
        {
            Notas = new HashSet<Nota>();
            FechaInscripcion = DateTime.Now;
            Activa = true;
        }
    }
}