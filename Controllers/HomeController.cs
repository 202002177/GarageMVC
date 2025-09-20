using System.Diagnostics;
using GarageMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GarajeMVC.Controllers
{
    public class HomeController : Controller
    {
        // 6. Declarar e instanciar el objeto miGaraje
        private readonly Garage miGaraje;

        public HomeController()
        {
            // Inicializamos el garaje aquí
            miGaraje = new Garage(1, "Garaje de Marcos Rene Avila Carrillo", 10);
        }

        public IActionResult Index()
        {
            // 7. Ingresar tres autos diferentes
            miGaraje.ingresarAuto(new Auto(1, "Hyundai", "HBC 7685"));
            miGaraje.ingresarAuto(new Auto(2, "Mazda", "PDQ 0393"));
            miGaraje.ingresarAuto(new Auto(3, "Suzuki", "MDB 3837"));

            // 8. Pasar el objeto miGaraje a la vista
            return View(miGaraje);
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