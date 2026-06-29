using Microsoft.AspNetCore.Mvc;
using MVC_WebAPP.Data;

namespace MVC_WebAPP.Controllers
{
    public class EstudiantesController : Controller
    {
        public IActionResult Index()
        {
            return View("Index",Datos.Estudiantes);
        }
    }
}
