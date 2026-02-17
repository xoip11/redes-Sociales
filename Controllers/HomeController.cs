using System.Diagnostics;
using EquipoManolo.Models;
using EquipoManolo.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EquipoManolo.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRedSocialServices _service;

        public HomeController(IRedSocialServices service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Index(string query)
        {
            if (string.IsNullOrEmpty(query))
            {
                ViewBag.ErrorMessage = "Por favor, ingrese una consulta de búsqueda.";
                return View();
            }
            var videos = await _service.BuscarVideosAsync(query);
            return View(videos);
        }
    }
}
