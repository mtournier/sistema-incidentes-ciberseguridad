using Dominio;
using Dominio.Enums;
using Microsoft.AspNetCore.Mvc;

namespace AplicacionWeb.Controllers
{
    public class UsuarioController : Controller
    {
        private Sistema sistema = Sistema.Instancia;
        public IActionResult Login(string error)
        {
            ViewBag.Error = error;
            return View();
        }
        [HttpPost]
        public IActionResult Login(string ci, string password)
        {
            try
            {
                Persona persona = sistema.Login(ci, password);
                HttpContext.Session.SetString("usuario", persona.Nombre);
                HttpContext.Session.SetString("cedula", persona.Cedula);
                HttpContext.Session.SetString("rol", persona.Rol.ToString());
                return RedirectToAction("MiPerfil");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registro(string ci, string nombre, string email, string password, string telefono)
        {
            try
            {
                Persona nueva = new Persona(ci, nombre, password, Rol.OPERADOR, email, telefono, new List<Cuenta>());
                sistema.AltaPersona(nueva);
                HttpContext.Session.SetString("usuario", nueva.Nombre);
                HttpContext.Session.SetString("rol", nueva.Rol.ToString());
                HttpContext.Session.SetString("cedula", nueva.Cedula);  // Nuevo
                return RedirectToAction("MiPerfil");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        public IActionResult MiPerfil()
        {
            try
            {
                string cedula = HttpContext.Session.GetString("cedula");
                Persona persona = sistema.BuscarPersona(cedula);
                return View(persona);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return RedirectToAction("Login");
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}