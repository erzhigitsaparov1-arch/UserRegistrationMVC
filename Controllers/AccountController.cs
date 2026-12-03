
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserRegistrationMVC.Models;

namespace UserRegistrationMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // Тіркелу беті
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Жаңа пайдаланушыны тіркеу
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Email бұрын тіркелгенін тексеру
            var existingUser = await _userManager.FindByNameAsync(model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Бұл Email бұрын тіркелген.");
                return View(model);
            }

            // Жаңа пайдаланушыны құру
            var user = new ApplicationUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email
            };

            // Пайдаланушыны дерекқорға сақтау
            IdentityResult result;

            try
            {
                result = await _userManager.CreateAsync(user, model.Password);
            }
            catch (DbUpdateException ex) when
                (ex.InnerException is SqlException sqlEx &&
                (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                ModelState.AddModelError("Email", "Бұл Email бұрын тіркелген.");
                return View(model);
            }

            if (result.Succeeded)
            {
                // Автоматты түрде Student рөлін беру
                var roleResult = await _userManager.AddToRoleAsync(user, "Student");

                if (!roleResult.Succeeded)
                {
                    // Рөл берілмесе, пайдаланушыны өшіру
                    await _userManager.DeleteAsync(user);

                    foreach (var error in roleResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }

                    return View(model);
                }

                TempData["Success"] = "Тіркелу сәтті аяқталды!";

                return RedirectToAction("Login");
            }

            // Тіркелу кезіндегі қателерді көрсету
            foreach (var error in result.Errors)
            {
                if (error.Code == "DuplicateUserName" ||
                    error.Code == "DuplicateEmail")
                {
                    ModelState.AddModelError("Email", "Бұл Email бұрын тіркелген.");
                }
                else
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(model);
        }

        // Кіру беті
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Жүйеге кіру
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string email,
            string password,
            bool rememberMe)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Email мен құпиясөзді енгізіңіз.");
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(
                email,
                password,
                rememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    "", "Аккаунт уақытша бұғатталды. Кейінірек қайталап көріңіз.");
            }
            else
            {
                ModelState.AddModelError(
                    "", "Email немесе құпиясөз қате.");
            }

            return View();
        }

        // Жүйеден шығу
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}
