using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCodeFirstAlumnos.Data;
using MVCodeFirstAlumnos.Models;

namespace MVCodeFirstAlumnos.Controllers
{
    [Authorize(Roles = "Profesor")]
    public class ParcialesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ParcialesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var parciales = await _context.Parciales
                .Include(p => p.Materia)
                .Where(p => p.Materia.ProfesorId == user.Id)
                .ToListAsync();

            return View(parciales);
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var materias = await _context.Materias
                    .Where(m => m.ProfesorId == user.Id)
                    .ToListAsync();

                ViewBag.Materias = new SelectList(materias, "Id", "Nombre");
                return View();
            }
            catch (Exception ex)
            {
                // Log del error (opcional)
                System.Diagnostics.Debug.WriteLine($"Error cargando formulario de creación: {ex}");
                TempData["Error"] = "Ocurrió un error al cargar el formulario.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(Parcial parcial)
        {
            if (ModelState.IsValid)
            {
                _context.Add(parcial);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Parcial creado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.GetUserAsync(User);
            var materias = await _context.Materias
                .Where(m => m.ProfesorId == user.Id)
                .ToListAsync();

            ViewBag.Materias = new SelectList(materias, "Id", "Nombre");
            return View(parcial);
        }

        public async Task<IActionResult> AsignarNotas(int id)
        {

            var parcial = await _context.Parciales
                .Include(p => p.Materia)
                    .ThenInclude(m => m.Inscripciones.Where(i => i.Activa))
                        .ThenInclude(i => i.Alumno)
                .Include(p => p.Notas)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parcial == null)
                return NotFound();

            // Verificar que el parcial pertenece al profesor actual
            var user = await _userManager.GetUserAsync(User);
            if (parcial.Materia.ProfesorId != user.Id)
                return Forbid();

            return View(parcial);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarNotas(int parcialId, Dictionary<int, decimal> notas, Dictionary<int, string> observaciones)
        {
            try
            {
                var parcial = await _context.Parciales
                    .Include(p => p.Materia)
                    .FirstOrDefaultAsync(p => p.Id == parcialId);

                if (parcial == null)
                {
                    TempData["Error"] = "El parcial no existe.";
                    return RedirectToAction(nameof(Index));
                }

                // Verificar que el parcial pertenece al profesor actual
                var user = await _userManager.GetUserAsync(User);
                if (parcial.Materia.ProfesorId != user.Id)
                {
                    TempData["Error"] = "No tienes permisos para modificar este parcial.";
                    return RedirectToAction(nameof(Index));
                }

                var errores = new List<string>();
                var notasGuardadas = 0;

                foreach (var kvp in notas)
                {
                    var inscripcionId = kvp.Key;
                    var valorNota = kvp.Value;

                    // Validar rango de notas
                    if (valorNota < parcial.NotaMinima || valorNota > parcial.NotaMaxima)
                    {
                        var inscripcion = await _context.Inscripciones
                            .Include(i => i.Alumno)
                            .FirstOrDefaultAsync(i => i.Id == inscripcionId);

                        errores.Add($"La nota de {inscripcion?.Alumno?.NombreCompleto ?? "alumno desconocido"} ({valorNota}) está fuera del rango permitido ({parcial.NotaMinima} - {parcial.NotaMaxima}).");
                        continue;
                    }

                    var inscripcionValida = await _context.Inscripciones
                        .FirstOrDefaultAsync(i => i.Id == inscripcionId && i.MateriaId == parcial.MateriaId && i.Activa);

                    if (inscripcionValida == null)
                    {
                        errores.Add($"La inscripción {inscripcionId} no es válida para esta materia.");
                        continue;
                    }

                    // Buscar si ya existe una nota para este alumno en este parcial
                    var notaExistente = await _context.Notas
                        .FirstOrDefaultAsync(n => n.AlumnoId == inscripcionValida.AlumnoId && n.ParcialId == parcialId);

                    if (notaExistente != null)
                    {
                        // Actualizar nota existente
                        notaExistente.Valor = valorNota;
                        notaExistente.Observaciones = observaciones.ContainsKey(inscripcionId) ? observaciones[inscripcionId] : "";
                        notaExistente.FechaRegistro = DateTime.Now;
                    }
                    else
                    {
                        // Crear nueva nota
                        var nuevaNota = new Nota
                        {
                            AlumnoId = inscripcionValida.AlumnoId,
                            ParcialId = parcialId,
                            InscripcionId = inscripcionId,
                            Valor = valorNota,
                            Observaciones = observaciones.ContainsKey(inscripcionId) ? observaciones[inscripcionId] : ""
                        };
                        _context.Add(nuevaNota);
                    }
                    notasGuardadas++;
                }

                if (errores.Any())
                {
                    TempData["Error"] = "Se encontraron errores: " + string.Join("; ", errores);
                    return RedirectToAction(nameof(AsignarNotas), new { id = parcialId });
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = $"Se guardaron {notasGuardadas} notas exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log del error (opcional)
                System.Diagnostics.Debug.WriteLine($"Error guardando notas: {ex}");

                TempData["Error"] = "Ocurrió un error inesperado al guardar las notas.";
                return RedirectToAction(nameof(AsignarNotas), new { id = parcialId });
            }
        }
    }
}