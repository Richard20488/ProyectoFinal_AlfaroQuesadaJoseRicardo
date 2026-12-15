
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Data;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Models;

namespace ProyectoFinal_AlfaroQuesadaJoseRicardo.Controllers
{
    public class MatriculasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public MatriculasController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Administrador,Estudiante")]
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Administrador"))
            {
                var todasLasMatriculas = await _context.Matriculas
                    .Include(m => m.Estudiante)
                    .Include(m => m.Curso)
                    .ToListAsync();

                return View(todasLasMatriculas);
            }

            var usuarioId = _userManager.GetUserId(User);

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.IdentityUserId == usuarioId);

            if (estudiante == null)
                return NotFound("No se encontró el perfil del estudiante.");

            var misMatriculas = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .Where(m => m.EstudianteId == estudiante.EstudianteId)
                .ToListAsync();

            var cursos = await _context.Cursos
                .Where(c => c.CarreraId == estudiante.CarreraId)
                .Include(c => c.Matriculas)
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            ViewBag.CursosDisponibles = cursos;
            ViewBag.Mensaje = TempData["Mensaje"];

            return View(misMatriculas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Estudiante")]
        public async Task<IActionResult> Matricular(int cursoId)
        {
            var usuarioId = _userManager.GetUserId(User);

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.IdentityUserId == usuarioId);

            if (estudiante == null)
                return NotFound("No se encontró el perfil del estudiante.");

            var curso = await _context.Cursos
                .Include(c => c.Matriculas)
                .FirstOrDefaultAsync(c =>
                    c.CursoId == cursoId &&
                    c.CarreraId == estudiante.CarreraId);

            if (curso == null)
            {
                TempData["Mensaje"] = "El curso no existe o no pertenece a tu carrera.";
                return RedirectToAction(nameof(Index));
            }

            var yaMatriculado = await _context.Matriculas.AnyAsync(m =>
                m.EstudianteId == estudiante.EstudianteId &&
                m.CursoId == cursoId);

            if (yaMatriculado)
            {
                TempData["Mensaje"] = "Ya estás matriculado en este curso.";
                return RedirectToAction(nameof(Index));
            }

            if (curso.Matriculas.Count >= curso.Cupos)
            {
                TempData["Mensaje"] = "Este curso ya no tiene cupos disponibles.";
                return RedirectToAction(nameof(Index));
            }

            var matricula = new Matricula
            {
                CodigoMatricula = "M" + Guid.NewGuid().ToString("N")[..9].ToUpper(),
                FechaMatricula = DateTime.Now,
                EstudianteId = estudiante.EstudianteId,
                CursoId = cursoId
            };

            _context.Matriculas.Add(matricula);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "La matrícula se realizó correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Details(int? matriculaid)
        {
            if (matriculaid == null)
                return NotFound();

            var matricula = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.MatriculaId == matriculaid);

            if (matricula == null)
                return NotFound();

            return View(matricula);
        }

        private async Task CargarListas(int? estudianteId = null, int? cursoId = null)
        {
            ViewBag.Estudiantes = new SelectList(
                await _context.Estudiantes
                    .OrderBy(e => e.NombreCompleto)
                    .ToListAsync(),
                "EstudianteId",
                "NombreCompleto",
                estudianteId);

            ViewBag.Cursos = new SelectList(
                await _context.Cursos
                    .OrderBy(c => c.Nombre)
                    .ToListAsync(),
                "CursoId",
                "Nombre",
                cursoId);
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create()
        {
            await CargarListas();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(
            [Bind("CodigoMatricula,FechaMatricula,EstudianteId,CursoId")] Matricula matricula)
        {
            await CargarListas(matricula.EstudianteId, matricula.CursoId);

            var estudianteExiste = await _context.Estudiantes
                .AnyAsync(e => e.EstudianteId == matricula.EstudianteId);

            if (!estudianteExiste)
                ModelState.AddModelError("EstudianteId", "Seleccione un estudiante válido.");

            var duplicada = await _context.Matriculas.AnyAsync(m =>
                m.EstudianteId == matricula.EstudianteId &&
                m.CursoId == matricula.CursoId);

            if (duplicada)
                ModelState.AddModelError("", "El estudiante ya está matriculado en este curso.");

            var curso = await _context.Cursos
                .Include(c => c.Matriculas)
                .FirstOrDefaultAsync(c => c.CursoId == matricula.CursoId);

            if (curso == null)
                ModelState.AddModelError("CursoId", "Seleccione un curso válido.");
            else if (curso.Matriculas.Count >= curso.Cupos)
                ModelState.AddModelError("", "El curso ya no tiene cupos disponibles.");

            if (!ModelState.IsValid)
                return View(matricula);

            _context.Matriculas.Add(matricula);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int? matriculaid)
        {
            if (matriculaid == null)
                return NotFound();

            var matricula = await _context.Matriculas.FindAsync(matriculaid);

            if (matricula == null)
                return NotFound();

            await CargarListas(matricula.EstudianteId, matricula.CursoId);

            return View(matricula);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(
            int matriculaid,
            [Bind("MatriculaId,CodigoMatricula,FechaMatricula,EstudianteId,CursoId")] Matricula datos)
        {
            if (matriculaid != datos.MatriculaId)
                return NotFound();

            var matricula = await _context.Matriculas
                .FirstOrDefaultAsync(m => m.MatriculaId == matriculaid);

            if (matricula == null)
                return NotFound();

            await CargarListas(datos.EstudianteId, datos.CursoId);

            var estudianteExiste = await _context.Estudiantes
                .AnyAsync(e => e.EstudianteId == datos.EstudianteId);

            if (!estudianteExiste)
                ModelState.AddModelError("EstudianteId", "Seleccione un estudiante válido.");

            var duplicada = await _context.Matriculas.AnyAsync(m =>
                m.MatriculaId != matriculaid &&
                m.EstudianteId == datos.EstudianteId &&
                m.CursoId == datos.CursoId);

            if (duplicada)
                ModelState.AddModelError("", "El estudiante ya está matriculado en este curso.");

            var curso = await _context.Cursos
                .Include(c => c.Matriculas)
                .FirstOrDefaultAsync(c => c.CursoId == datos.CursoId);

            if (curso == null)
            {
                ModelState.AddModelError("CursoId", "Seleccione un curso válido.");
            }
            else if (matricula.CursoId != datos.CursoId &&
                     curso.Matriculas.Count >= curso.Cupos)
            {
                ModelState.AddModelError("", "El curso ya no tiene cupos disponibles.");
            }

            if (!ModelState.IsValid)
                return View(datos);

            matricula.CodigoMatricula = datos.CodigoMatricula;
            matricula.FechaMatricula = datos.FechaMatricula;
            matricula.EstudianteId = datos.EstudianteId;
            matricula.CursoId = datos.CursoId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? matriculaid)
        {
            if (matriculaid == null)
                return NotFound();

            var matricula = await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.MatriculaId == matriculaid);

            if (matricula == null)
                return NotFound();

            return View(matricula);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int matriculaid)
        {
            var matricula = await _context.Matriculas.FindAsync(matriculaid);

            if (matricula != null)
            {
                _context.Matriculas.Remove(matricula);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
