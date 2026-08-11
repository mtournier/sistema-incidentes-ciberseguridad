using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace AplicacionWeb.Controllers
{
    public class PersonaController : Controller
    {
        private Sistema sistema = Sistema.Instancia;

        public IActionResult VerPersonas()
        {
            List<Persona> personas = sistema.Personas;
            return View(personas);
        }

        public IActionResult VerCuentas(string cedula)
        {
            try
            {
                Persona persona = sistema.BuscarPersona(cedula);
                ViewBag.Cedula = cedula;
                ViewBag.Nombre = persona.Nombre;
                return View(persona.Cuentas);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return RedirectToAction("VerPersonas");
            }
        }
    }
}