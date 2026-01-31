using AlquilerVehiculos.Data;
using AlquilerVehiculos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlquilerVehiculos.Controllers
{
    public class AlquileresController : Controller
    {
        private readonly AlquilerVehiculosContext _context;

        public AlquileresController(AlquilerVehiculosContext context)
        {
            _context = context;
        }

        // GET: Alquileres
        public async Task<IActionResult> Index()
        {
            var alquileres = await _context.Alquileres
                .Include(a => a.Vehiculo)
                .Include(a => a.Cliente)
                .ToListAsync();
            return View(alquileres);
        }

        // GET: Alquileres/Create
        public IActionResult Create()
        {
            ViewData["Vehiculos"] = _context.Vehiculos.Where(v => v.Disponible).ToList();
            ViewData["Clientes"] = _context.Clientes.ToList();
            return View();
        }

        // POST: Alquileres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VehiculoId,ClienteId,FechaAlquiler,FechaDevolucion")] Alquiler alquiler)
        {
            if (ModelState.IsValid)
            {
                _context.Add(alquiler);
                await _context.SaveChangesAsync();

                // Marcar el vehículo como no disponible
                var vehiculo = await _context.Vehiculos.FindAsync(alquiler.VehiculoId);
                vehiculo.Disponible = false;
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            return View(alquiler);
        }
    }
}

