
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Models;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Data;

public class CarrerasController : Controller
{
    private readonly ApplicationDbContext _context;

    public CarrerasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        return View(await _context.Carreras.ToListAsync());
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var carrera = await _context.Carreras
            .FirstOrDefaultAsync(m => m.CarreraId == id);

        if (carrera == null)
            return NotFound();

        return View(carrera);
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
        [Bind("CodigoCarrera,Nombre,Cupos,Requisitos")] Carrera carrera)
    {
        if (ModelState.IsValid)
        {
            _context.Add(carrera);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(carrera);
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var carrera = await _context.Carreras.FindAsync(id);

        if (carrera == null)
            return NotFound();

        return View(carrera);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("CarreraId,CodigoCarrera,Nombre,Cupos,Requisitos")] Carrera carrera)
    {
        if (id != carrera.CarreraId)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(carrera);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarreraExists(carrera.CarreraId))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(carrera);
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var carrera = await _context.Carreras
            .FirstOrDefaultAsync(m => m.CarreraId == id);

        if (carrera == null)
            return NotFound();

        return View(carrera);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var carrera = await _context.Carreras.FindAsync(id);

        if (carrera != null)
        {
            _context.Carreras.Remove(carrera);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool CarreraExists(int id)
    {
        return _context.Carreras.Any(e => e.CarreraId == id);
    }
}
