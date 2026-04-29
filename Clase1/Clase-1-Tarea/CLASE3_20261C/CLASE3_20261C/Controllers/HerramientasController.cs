using Microsoft.AspNetCore.Mvc;
using Servicio;

namespace CLASE3_20261C.Controllers
{
    public class HerramientasController : Controller
    {
        private Servicio.IHerramientaServicio _herramientaServicio;
        public HerramientasController(IHerramientaServicio herramientaServicio)
        {
            _herramientaServicio = herramientaServicio;
        }

        public IActionResult Index()
        {
            return View(_herramientaServicio.ObtenerHerramientas());
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            _herramientaServicio.EliminarHerramienta(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CrearHerramienta(Entidad.Herramienta herramienta)
        {
            _herramientaServicio.agregarHerramienta(herramienta);
            return RedirectToAction("Index");
        }
    }
}
