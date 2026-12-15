
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Data;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Models;

public class CursosController : Controller
{
    private readonly ApplicationDbContext _context;

    public CursosController(ApplicationDbContext context)
    {
        _context = context;
    }

    private async Task CargarListas(int? carreraId = null, int? docenteId = null)
    {
        var carreras = await _context.Carreras
            .Select(c => new
            {
                c.CarreraId,
                Texto = c.CodigoCarrera + " - " + c.Nombre
            })
            .ToListAsync();

        var docentes = await _context.Docentes
            .Select(d => new
            {
                d.DocenteId,
                Texto = d.CodigoDocente + " - " + d.NombreCompleto
            })
            .ToListAsync();

        ViewData["CarreraId"] = new SelectList(
            carreras, "CarreraId", "Texto", carreraId);

        ViewData["DocenteId"] = new SelectList(
            docentes, "DocenteId", "Texto", docenteId);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var cursos = await _context.Cursos
            .Include(c => c.Carrera)
            .Include(c => c.Docente)
            .ToListAsync();

        return View(cursos);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var curso = await _context.Cursos
            .Include(c => c.Carrera)
            .Include(c => c.Docente)
            .FirstOrDefaultAsync(c => c.CursoId == id);

        if (curso == null)
            return NotFound();

        return View(curso);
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
        [Bind("CodigoCurso,Nombre,Nivel,Cupos,CarreraId,DocenteId")] Curso curso)
    {
        if (ModelState.IsValid)
        {
            _context.Add(curso);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await CargarListas(curso.CarreraId, curso.DocenteId);
        return View(curso);
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var curso = await _context.Cursos.FindAsync(id);

        if (curso == null)
            return NotFound();

        await CargarListas(curso.CarreraId, curso.DocenteId);
        return View(curso);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(
        [Bind("CursoId,CodigoCurso,Nombre,Nivel,Cupos,CarreraId,DocenteId")] Curso curso)
    {
        if (ModelState.IsValid)
        {
            var cursoExistente = await _context.Cursos.FindAsync(curso.CursoId);

            if (cursoExistente == null)
                return NotFound();

            cursoExistente.CodigoCurso = curso.CodigoCurso;
            cursoExistente.Nombre = curso.Nombre;
            cursoExistente.Nivel = curso.Nivel;
            cursoExistente.Cupos = curso.Cupos;
            cursoExistente.CarreraId = curso.CarreraId;
            cursoExistente.DocenteId = curso.DocenteId;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await CargarListas(curso.CarreraId, curso.DocenteId);
        return View(curso);
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var curso = await _context.Cursos
            .Include(c => c.Carrera)
            .Include(c => c.Docente)
            .FirstOrDefaultAsync(c => c.CursoId == id);

        if (curso == null)
            return NotFound();

        return View(curso);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);

        if (curso != null)
        {
            _context.Cursos.Remove(curso);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
