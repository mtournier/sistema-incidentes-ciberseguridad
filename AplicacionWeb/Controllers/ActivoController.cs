using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace AplicacionWeb.Controllers
{
    public class ActivoController : Controller
    {
        private Sistema sistema = Sistema.Instancia;

        public IActionResult MisActivos()
        {
            try
            {
                string cedula = HttpContext.Session.GetString("cedula");
                Persona persona = sistema.BuscarPersona(cedula);
                List<Activo> activos = persona.ObtenerActivos();
                activos.Sort();
                return View(activos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return RedirectToAction("Login", "Usuario");
            }
        }

        public IActionResult VerActivosDeCuenta(string cedula, int idCuenta)
        {
            try
            {
                Persona persona = sistema.BuscarPersona(cedula);
                Cuenta cuenta = persona.BuscarCuenta(idCuenta);
                ViewBag.Cedula = cedula;
                ViewBag.IdCuenta = idCuenta;
                return View(cuenta.Activos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return RedirectToAction("VerPersonas", "Persona");
            }
        }

        [HttpPost]
        public IActionResult Desasociar(string cedula, int idCuenta, string idActivo)
        {
            try
            {
                Persona persona = sistema.BuscarPersona(cedula);
                Cuenta cuenta = persona.BuscarCuenta(idCuenta);
                cuenta.DesasociarActivo(idActivo);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return RedirectToAction("VerActivosDeCuenta", new { cedula = cedula, idCuenta = idCuenta });
        }
    }
}