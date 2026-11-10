
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Models;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Data;

public class MatriculasController : Controller
{
    private readonly ApplicationDbContext _context;

    public MatriculasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: MATRICULAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Matriculas.ToListAsync());
    }

    // GET: MATRICULAS/Details/5
    public async Task<IActionResult> Details(int? matriculaid)
    {
        if (matriculaid == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .FirstOrDefaultAsync(m => m.MatriculaId == matriculaid);
        if (matricula == null)
        {
            return NotFound();
        }

        return View(matricula);
    }

    // GET: MATRICULAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MATRICULAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MatriculaId,CodigoMatricula,FechaMatricula,EstudianteId,Estudiante,CursoId,Curso")] Matricula matricula)
    {
        if (ModelState.IsValid)
        {
            _context.Add(matricula);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(matricula);
    }

    // GET: MATRICULAS/Edit/5
    public async Task<IActionResult> Edit(int? matriculaid)
    {
        if (matriculaid == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas.FindAsync(matriculaid);
        if (matricula == null)
        {
            return NotFound();
        }
        return View(matricula);
    }

    // POST: MATRICULAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? matriculaid, [Bind("MatriculaId,CodigoMatricula,FechaMatricula,EstudianteId,Estudiante,CursoId,Curso")] Matricula matricula)
    {
        if (matriculaid != matricula.MatriculaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(matricula);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatriculaExists(matricula.MatriculaId))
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
        return View(matricula);
    }

    // GET: MATRICULAS/Delete/5
    public async Task<IActionResult> Delete(int? matriculaid)
    {
        if (matriculaid == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .FirstOrDefaultAsync(m => m.MatriculaId == matriculaid);
        if (matricula == null)
        {
            return NotFound();
        }

        return View(matricula);
    }

    // POST: MATRICULAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? matriculaid)
    {
        var matricula = await _context.Matriculas.FindAsync(matriculaid);
        if (matricula != null)
        {
            _context.Matriculas.Remove(matricula);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MatriculaExists(int? matriculaid)
    {
        return _context.Matriculas.Any(e => e.MatriculaId == matriculaid);
    }
}
