
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Data;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Models;

namespace ProyectoFinal_AlfaroQuesadaJoseRicardo.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class EstudiantesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EstudiantesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var estudiantes = await _context.Estudiantes
                .Include(e => e.Carrera)
                .OrderBy(e => e.NombreCompleto)
                .ToListAsync();

            return View(estudiantes);
        }

        public async Task<IActionResult> Details(int? estudianteid)
        {
            if (estudianteid == null)
                return NotFound();

            var estudiante = await _context.Estudiantes
                .Include(e => e.Carrera)
                .FirstOrDefaultAsync(e => e.EstudianteId == estudianteid);

            if (estudiante == null)
                return NotFound();

            return View(estudiante);
        }

        public async Task<IActionResult> Edit(int? estudianteid)
        {
            if (estudianteid == null)
                return NotFound();

            var estudiante = await _context.Estudiantes
                .Include(e => e.Carrera)
                .FirstOrDefaultAsync(e => e.EstudianteId == estudianteid);

            if (estudiante == null)
                return NotFound();

            return View(estudiante);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int estudianteid,
            [Bind("EstudianteId,CodigoEstudiante,NombreCompleto,Correo,Telefono")] Estudiante datos)
        {
            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.EstudianteId == estudianteid);

            if (estudiante == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                datos.CarreraId = estudiante.CarreraId;
                datos.Carrera = await _context.Carreras.FindAsync(estudiante.CarreraId);
                return View(datos);
            }

            estudiante.CodigoEstudiante = datos.CodigoEstudiante;
            estudiante.NombreCompleto = datos.NombreCompleto;
            estudiante.Correo = datos.Correo;
            estudiante.Telefono = datos.Telefono;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? estudianteid)
        {
            if (estudianteid == null)
                return NotFound();

            var estudiante = await _context.Estudiantes
                .Include(e => e.Carrera)
                .FirstOrDefaultAsync(e => e.EstudianteId == estudianteid);

            if (estudiante == null)
                return NotFound();

            return View(estudiante);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? estudianteid)
        {
            var estudiante = await _context.Estudiantes.FindAsync(estudianteid);

            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
