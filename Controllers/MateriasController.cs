using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCodeFirstAlumnos.Data;
using MVCodeFirstAlumnos.Models;

namespace MVCodeFirstAlumnos.Controllers
{
    [Authorize]
    public class MateriasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MateriasController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            IQueryable<Materia> materiasQuery = _context.Materias.Include(m => m.Profesor);

            // Si es profesor, solo mostrar sus materias
            if (userRoles.Contains("Profesor"))
            {
                materiasQuery = materiasQuery.Where(m => m.ProfesorId == user.Id);
            }
            // Si es alumno, mostrar materias disponibles y en las que está inscripto
            else if (userRoles.Contains("Alumno"))
            {
                var materiasInscripto = await _context.Inscripciones
                    .Where(i => i.AlumnoId == user.Id && i.Activa)
                    .Select(i => i.MateriaId)
                    .ToListAsync();

                ViewBag.MateriasInscripto = materiasInscripto;
            }

            var materias = await materiasQuery.ToListAsync();
            return View(materias);
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create()
        {
            var profesores = await _userManager.GetUsersInRoleAsync("Profesor");
            ViewBag.Profesores = new SelectList(profesores, "Id", "NombreCompleto");
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(Materia materia)
        {
            // Limpiar validación de propiedades de navegación
            ModelState.Remove("Profesor");

            // Si ProfesorId está vacío, establecerlo como null
            if (string.IsNullOrEmpty(materia.ProfesorId))
            {
                materia.ProfesorId = null;
                ModelState.Remove("ProfesorId");
            }

            if (ModelState.IsValid)
            {
                _context.Add(materia);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Materia creada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            // Recargar la lista de profesores
            var profesores = await _userManager.GetUsersInRoleAsync("Profesor");
            ViewBag.Profesores = new SelectList(profesores, "Id", "NombreCompleto", materia.ProfesorId);
            return View(materia);
        }

        [HttpPost]
        [Authorize(Roles = "Alumno")]
        public async Task<IActionResult> Inscribirse(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var materia = await _context.Materias.FindAsync(id);

            if (materia == null || user == null)
                return NotFound();

            // Verificar si ya está inscripto
            var existeInscripcion = await _context.Inscripciones
                .AnyAsync(i => i.AlumnoId == user.Id && i.MateriaId == id && i.Activa);

            if (existeInscripcion)
            {
                TempData["Error"] = "Ya estás inscripto en esta materia";
                return RedirectToAction(nameof(Index));
            }

            var inscripcion = new Inscripcion
            {
                AlumnoId = user.Id,
                MateriaId = id
            };

            _context.Add(inscripcion);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Te has inscripto correctamente en {materia.Nombre}";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Alumno")]
        public async Task<IActionResult> Desinscribirse(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var inscripcion = await _context.Inscripciones
                .FirstOrDefaultAsync(i => i.AlumnoId == user.Id && i.MateriaId == id && i.Activa);

            if (inscripcion == null)
                return NotFound();

            inscripcion.Activa = false;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Te has desinscripto de la materia";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var materia = await _context.Materias
                .Include(m => m.Profesor)
                .Include(m => m.Parciales)
                .Include(m => m.Inscripciones)
                    .ThenInclude(i => i.Alumno)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (materia == null)
                return NotFound();

            return View(materia);
        }
    }
}