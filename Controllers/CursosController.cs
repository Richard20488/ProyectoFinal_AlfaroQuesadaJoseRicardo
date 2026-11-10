
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Models;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Data;

public class CursosController : Controller
{
    private readonly ApplicationDbContext _context;

    public CursosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CURSOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Cursos.ToListAsync());
    }

    // GET: CURSOS/Details/5
    public async Task<IActionResult> Details(int? cursoid)
    {
        if (cursoid == null)
        {
            return NotFound();
        }

        var curso = await _context.Cursos
            .FirstOrDefaultAsync(m => m.CursoId == cursoid);
        if (curso == null)
        {
            return NotFound();
        }

        return View(curso);
    }

    // GET: CURSOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CURSOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CursoId,CodigoCurso,Nombre,Nivel,Cupos,CarreraId,Carrera,DocenteId,Docente,Matriculas")] Curso curso)
    {
        if (ModelState.IsValid)
        {
            _context.Add(curso);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(curso);
    }

    // GET: CURSOS/Edit/5
    public async Task<IActionResult> Edit(int? cursoid)
    {
        if (cursoid == null)
        {
            return NotFound();
        }

        var curso = await _context.Cursos.FindAsync(cursoid);
        if (curso == null)
        {
            return NotFound();
        }
        return View(curso);
    }

    // POST: CURSOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? cursoid, [Bind("CursoId,CodigoCurso,Nombre,Nivel,Cupos,CarreraId,Carrera,DocenteId,Docente,Matriculas")] Curso curso)
    {
        if (cursoid != curso.CursoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(curso);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CursoExists(curso.CursoId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(curso);
    }

    // GET: CURSOS/Delete/5
    public async Task<IActionResult> Delete(int? cursoid)
    {
        if (cursoid == null)
        {
            return NotFound();
        }

        var curso = await _context.Cursos
            .FirstOrDefaultAsync(m => m.CursoId == cursoid);
        if (curso == null)
        {
            return NotFound();
        }

        return View(curso);
    }

    // POST: CURSOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? cursoid)
    {
        var curso = await _context.Cursos.FindAsync(cursoid);
        if (curso != null)
        {
            _context.Cursos.Remove(curso);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CursoExists(int? cursoid)
    {
        return _context.Cursos.Any(e => e.CursoId == cursoid);
    }
}
