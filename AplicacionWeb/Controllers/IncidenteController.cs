using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace AplicacionWeb.Controllers
{
    public class IncidenteController : Controller
    {
        private Sistema sistema = Sistema.Instancia;

        public IActionResult VerIncidentes()
        {
            List<Incidente> incidentes = sistema.Incidentes;
            incidentes.Sort();
            return View(incidentes);
        }
    }
}