using Microsoft.AspNetCore.Mvc;

namespace HotelMontanaMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Servicios()
        {
            return View();
        }

        public IActionResult QuienesSomos()
        {
            return View();
        }

        public IActionResult Gallery()
        {
            return View();
        }

        // GET
        public IActionResult Contacto()
        {
            return View();
        }

        // POST (esto es lo importante 🔥)
        [HttpPost]
        public IActionResult Contacto(string nombre, string correo, string mensaje)
        {
            ViewBag.Respuesta = "Mensaje enviado correctamente ✔";
            return View();
        }

        public IActionResult Horarios()
        {
            return View();
        }
    }
}