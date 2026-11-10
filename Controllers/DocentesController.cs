
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Models;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Data;

public class DocentesController : Controller
{
    private readonly ApplicationDbContext _context;

    public DocentesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: DOCENTES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Docentes.ToListAsync());
    }

    // GET: DOCENTES/Details/5
    public async Task<IActionResult> Details(int? docenteid)
    {
        if (docenteid == null)
        {
            return NotFound();
        }

        var docente = await _context.Docentes
            .FirstOrDefaultAsync(m => m.DocenteId == docenteid);
        if (docente == null)
        {
            return NotFound();
        }

        return View(docente);
    }

    // GET: DOCENTES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DOCENTES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DocenteId,CodigoDocente,NombreCompleto,Correo,Telefono,Cursos")] Docente docente)
    {
        if (ModelState.IsValid)
        {
            _context.Add(docente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(docente);
    }

    // GET: DOCENTES/Edit/5
    public async Task<IActionResult> Edit(int? docenteid)
    {
        if (docenteid == null)
        {
            return NotFound();
        }

        var docente = await _context.Docentes.FindAsync(docenteid);
        if (docente == null)
        {
            return NotFound();
        }
        return View(docente);
    }

    // POST: DOCENTES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? docenteid, [Bind("DocenteId,CodigoDocente,NombreCompleto,Correo,Telefono,Cursos")] Docente docente)
    {
        if (docenteid != docente.DocenteId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(docente);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DocenteExists(docente.DocenteId))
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
        return View(docente);
    }

    // GET: DOCENTES/Delete/5
    public async Task<IActionResult> Delete(int? docenteid)
    {
        if (docenteid == null)
        {
            return NotFound();
        }

        var docente = await _context.Docentes
            .FirstOrDefaultAsync(m => m.DocenteId == docenteid);
        if (docente == null)
        {
            return NotFound();
        }

        return View(docente);
    }

    // POST: DOCENTES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? docenteid)
    {
        var docente = await _context.Docentes.FindAsync(docenteid);
        if (docente != null)
        {
            _context.Docentes.Remove(docente);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DocenteExists(int? docenteid)
    {
        return _context.Docentes.Any(e => e.DocenteId == docenteid);
    }
}
