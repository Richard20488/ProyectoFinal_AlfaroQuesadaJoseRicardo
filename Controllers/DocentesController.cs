
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Data;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Models;

namespace ProyectoFinal_AlfaroQuesadaJoseRicardo.Controllers
{
    public class DocentesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DocentesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var docentes = await _context.Docentes
                .OrderBy(d => d.NombreCompleto)
                .ToListAsync();

            return View(docentes);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var docente = await _context.Docentes
                .FirstOrDefaultAsync(d => d.DocenteId == id);

            if (docente == null)
                return NotFound();

            return View(docente);
        }

        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(
            [Bind("CodigoDocente,NombreCompleto,Correo,Telefono")] Docente docente)
        {
            if (!ModelState.IsValid)
                return View(docente);

            _context.Docentes.Add(docente);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var docente = await _context.Docentes.FindAsync(id);

            if (docente == null)
                return NotFound();

            return View(docente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(
            int docenteid,
            [Bind("DocenteId,CodigoDocente,NombreCompleto,Correo,Telefono")] Docente datos)
        {
            if (docenteid != datos.DocenteId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(datos);

            var docente = await _context.Docentes.FindAsync(docenteid);

            if (docente == null)
                return NotFound();

            docente.CodigoDocente = datos.CodigoDocente;
            docente.NombreCompleto = datos.NombreCompleto;
            docente.Correo = datos.Correo;
            docente.Telefono = datos.Telefono;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var docente = await _context.Docentes
                .FirstOrDefaultAsync(d => d.DocenteId == id);

            if (docente == null)
                return NotFound();

            return View(docente);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int docenteid)
        {
            var docente = await _context.Docentes.FindAsync(docenteid);

            if (docente != null)
            {
                _context.Docentes.Remove(docente);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
