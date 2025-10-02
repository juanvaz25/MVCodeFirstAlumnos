using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCodeFirstAlumnos.Models;

namespace MVCodeFirstAlumnos.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Materia> Materias { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }
        public DbSet<Parcial> Parciales { get; set; }
        public DbSet<Nota> Notas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuración de relaciones
            builder.Entity<Materia>()
                .HasOne(m => m.Profesor)
                .WithMany(u => u.MateriasADictar)
                .HasForeignKey(m => m.ProfesorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Inscripcion>()
                .HasOne(i => i.Alumno)
                .WithMany(u => u.Inscripciones)
                .HasForeignKey(i => i.AlumnoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Inscripcion>()
                .HasOne(i => i.Materia)
                .WithMany(m => m.Inscripciones)
                .HasForeignKey(i => i.MateriaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Parcial>()
                .HasOne(p => p.Materia)
                .WithMany(m => m.Parciales)
                .HasForeignKey(p => p.MateriaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Nota>()
                .HasOne(n => n.Alumno)
                .WithMany(u => u.Notas)
                .HasForeignKey(n => n.AlumnoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Nota>()
                .HasOne(n => n.Parcial)
                .WithMany(p => p.Notas)
                .HasForeignKey(n => n.ParcialId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Nota>()
                .HasOne(n => n.Inscripcion)
                .WithMany(i => i.Notas)
                .HasForeignKey(n => n.InscripcionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración de precisión decimal
            builder.Entity<Parcial>()
                .Property(p => p.NotaMaxima)
                .HasPrecision(4, 2);

            builder.Entity<Parcial>()
                .Property(p => p.NotaMinima)
                .HasPrecision(4, 2);

            builder.Entity<Nota>()
                .Property(n => n.Valor)
                .HasPrecision(4, 2);

            // Índices únicos
            builder.Entity<Inscripcion>()
                .HasIndex(i => new { i.AlumnoId, i.MateriaId })
                .IsUnique();
        }
    }
}
