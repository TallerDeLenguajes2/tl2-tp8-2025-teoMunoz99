using Microsoft.AspNetCore.Mvc;
using ViewModels;

namespace MVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAuthenticationService _authService;

        public LoginController(IAuthenticationService authService)
        {
            _authService = authService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            // valido que los datos no esten vacios
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                model.ErrorMessage = "Debe ingresar usuario y contraseña.";
                return View("Index", model);
            }

            //autentico
            if (_authService.Login(model.Username, model.Password))
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                model.ErrorMessage = "Credenciales inválidas.";
                return View("Index", model); // Volvemos a la vista, pasando el modelo con el error
            }
        }

        public IActionResult Logout()
        {
            _authService.Logout();
            return RedirectToAction("Index");
        }
    }
}