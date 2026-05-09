using Microsoft.AspNetCore.Mvc;

namespace ProjetoFarma.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var usuarioLogado = HttpContext.Session.GetString("UsuarioLogado");

            if (string.IsNullOrEmpty(usuarioLogado))
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.Usuario = usuarioLogado;
            return View();
        }
    }
}