
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Data;
using ProyectoFinal_AlfaroQuesadaJoseRicardo.Models;

namespace ProyectoFinal_AlfaroQuesadaJoseRicardo.Controllers
{
    public class CuentaController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public CuentaController(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
        }

        private async Task CargarCarreras(int? carreraId = null)
        {
            var carreras = await _context.Carreras
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            ViewBag.Carreras = new SelectList(
                carreras,
                "CarreraId",
                "Nombre",
                carreraId);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var resultado = await _signInManager.PasswordSignInAsync(
                email, password, false, false);

            if (resultado.Succeeded)
                return RedirectToAction("Index", "Home");

            ViewBag.Error = "Correo o contraseña incorrectos.";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Registro()
        {
            await CargarCarreras();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(
            string email,
            string password,
            string nombreCompleto,
            int carreraId)
        {
            await CargarCarreras(carreraId);

            email = email?.Trim() ?? "";
            nombreCompleto = nombreCompleto?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(nombreCompleto))
            {
                ViewBag.Error = "Complete todos los campos obligatorios.";
                return View();
            }

            if (await _context.Estudiantes.AnyAsync(e => e.Correo == email))
            {
                ViewBag.Error = "Este correo ya está asociado a un estudiante.";
                return View();
            }

            var carrera = await _context.Carreras.FindAsync(carreraId);

            if (carrera == null)
            {
                ViewBag.Error = "Seleccione una carrera válida.";
                return View();
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var usuario = new IdentityUser
            {
                UserName = email,
                Email = email
            };

            var resultado = await _userManager.CreateAsync(usuario, password);

            if (!resultado.Succeeded)
            {
                await transaction.RollbackAsync();
                ViewBag.Error = string.Join(" ",
                    resultado.Errors.Select(e => e.Description));
                return View();
            }

            var resultadoRol = await _userManager.AddToRoleAsync(
                usuario, "Estudiante");

            if (!resultadoRol.Succeeded)
            {
                await transaction.RollbackAsync();
                ViewBag.Error = string.Join(" ",
                    resultadoRol.Errors.Select(e => e.Description));
                return View();
            }

            var estudiante = new Estudiante
            {
                CodigoEstudiante = string.Empty,
                NombreCompleto = nombreCompleto,
                Correo = email,
                Telefono = string.Empty,
                CarreraId = carreraId,
                IdentityUserId = usuario.Id
            };

            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            await _signInManager.SignInAsync(usuario, false);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
