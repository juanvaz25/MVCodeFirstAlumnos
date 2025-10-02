using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCodeFirstAlumnos.Data;
using MVCodeFirstAlumnos.Models;

namespace MVCodeFirstAlumnos.Controllers
{
    [Authorize(Roles = "Alumno")]
    public class NotasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotasController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var notas = await _context.Notas
                    .Include(n => n.Parcial)
                        .ThenInclude(p => p.Materia)
                    .Include(n => n.Inscripcion)
                    .Where(n => n.AlumnoId == user.Id)
                    .OrderBy(n => n.Parcial.Materia.Nombre)
                    .ThenBy(n => n.Parcial.Fecha)
                    .ToListAsync();

                return View(notas);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "Ocurrió un error al procesar su solicitud.");
            }
        }

        public async Task<IActionResult> PorMateria(int materiaId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var materia = await _context.Materias.FindAsync(materiaId);

                if (materia == null)
                    return NotFound();

                var notas = await _context.Notas
                    .Include(n => n.Parcial)
                    .Include(n => n.Inscripcion)
                    .Where(n => n.AlumnoId == user.Id && n.Parcial.MateriaId == materiaId)
                    .OrderBy(n => n.Parcial.Fecha)
                    .ToListAsync();

                ViewBag.Materia = materia;
                return View(notas);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "Ocurrió un error al procesar su solicitud.");
            }
        }
    }
}