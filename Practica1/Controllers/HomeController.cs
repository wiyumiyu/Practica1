using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Practica1.Models;
using System;

namespace Practica1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Aguinaldo()
        {
            // Datos quemados
            var persona = new Persona // creamos la instancia
            {
                PersonId = 1,
                Name = "Juan García",
                PhoneNumber = "8888-8888",
                Email = "juan@correo.com",
                FechaInicioLaboral = new DateTime(2025, 7, 15),
                SalarioMensual = 1500000
            };

            var reporte = new Aguinaldo
            {
                Empleado = persona,
                PeriodoInicio = new DateTime(2025, 7, 15),
                PeriodoFin = new DateTime(2025, 11, 30),
                FechaPago = new DateTime(2025, 12, 1),
                SalariosDevengados = 6750000
            };

            return View(reporte); // busca Views/Home/Aguinaldo.cshtml
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
