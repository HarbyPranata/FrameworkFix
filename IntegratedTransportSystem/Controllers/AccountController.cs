using IntegratedTransportSystem.Models.Entities;
using IntegratedTransportSystem.Models.Enums;
using IntegratedTransportSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IntegratedTransportSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser>
            _userManager;

        private readonly SignInManager<ApplicationUser>
            _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        //------------------------------------------------
        // LOGIN
        //------------------------------------------------

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager
                .FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email atau password salah.");

                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Akun Anda tidak aktif.");

                return View(model);
            }

            var result = await _signInManager
                .PasswordSignInAsync(
                    user,
                    model.Password,
                    model.RememberMe,
                    false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email atau password salah.");

                return View(model);
            }

            //------------------------------------------------
            // REDIRECT BERDASARKAN ROLE
            //------------------------------------------------

            if (await _userManager.IsInRoleAsync(
                user,
                UserRole.Admin.ToString()))
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard");
            }

            if (await _userManager.IsInRoleAsync(
                user,
                UserRole.Passenger.ToString()))
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard");
            }

            if (await _userManager.IsInRoleAsync(
                user,
                UserRole.TransportCompany.ToString()))
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard");
            }

            if (await _userManager.IsInRoleAsync(
                user,
                UserRole.Police.ToString()))
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard");
            }

            return RedirectToAction(
                nameof(Login));
        }

        //------------------------------------------------
        // REGISTER
        //------------------------------------------------

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            RegisterVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = await _userManager
                .FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError(
                    "Email",
                    "Email sudah digunakan.");

                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                EmailConfirmed = true
            };

            var result = await _userManager
                .CreateAsync(
                    user,
                    model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }

            await _userManager.AddToRoleAsync(
                user,
                model.Role);

            TempData["Success"] =
                "Registrasi berhasil. Silakan login.";

            return RedirectToAction(
                nameof(Login));
        }

        //------------------------------------------------
        // FORGOT PASSWORD
        //------------------------------------------------

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager
                .FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email tidak ditemukan.");

                return View(model);
            }

            var token = await _userManager
                .GeneratePasswordResetTokenAsync(user);

            return RedirectToAction(
                nameof(ResetPassword),
                new
                {
                    email = model.Email,
                    token
                });
        }

        //------------------------------------------------
        // RESET PASSWORD
        //------------------------------------------------

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(
            string email,
            string token)
        {
            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(token))
            {
                return RedirectToAction(
                    nameof(Login));
            }

            var model = new ResetPasswordVM
            {
                Email = email,
                Token = token
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            ResetPasswordVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager
                .FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "User tidak ditemukan.");

                return View(model);
            }

            var result = await _userManager
                .ResetPasswordAsync(
                    user,
                    model.Token,
                    model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }

            TempData["Success"] =
                "Password berhasil diubah.";

            return RedirectToAction(
                nameof(Login));
        }

        //------------------------------------------------
        // LOGOUT
        //------------------------------------------------

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager
                .SignOutAsync();

            return RedirectToAction(
                nameof(Login));
        }

        //------------------------------------------------
        // ACCESS DENIED
        //------------------------------------------------

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}