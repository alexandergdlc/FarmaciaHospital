using System.Diagnostics;
using FarmaciaHospital.Infrastructure.Repositories; // Para IUnitOfWork
using FarmaciaHospital.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace FarmaciaHospital.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _uow;

        // Inyectar el Unit of Work
        public HomeController(ILogger<HomeController> logger, IUnitOfWork uow)
        {
            _logger = logger;
            _uow = uow;
        }

        public async Task<IActionResult> Index()
        {
            // Definir el umbral de stock bajo
            int stockBajoThreshold = 20;

            var lowStockItems = await _uow.Productos.ListAsync(
                filter: p => p.Activo == true && p.Stock <= stockBajoThreshold,
                orderBy: q => q.OrderBy(p => p.Stock)
            );

            ViewBag.LowStockItems = lowStockItems;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
