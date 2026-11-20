
using Microsoft.AspNetCore.Mvc;
using UserRegistrationMVC.ViewModels;

namespace UserRegistrationMVC.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Тіркелу сәтті аяқталды!";
                return View(model);
            }

            return View(model);
        }
    }
}
