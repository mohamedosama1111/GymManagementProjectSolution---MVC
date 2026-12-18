using GymManagementProject___MVC.Entities;
using GymManagementProject___MVC.Helpers;
using GymManagementProject___MVC.Services.Interfaces;
using GymManagementProject___MVC.ViewModels.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementProject___MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        #region Login
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                //check the pass
                //Succeed --> Generate cookie
                //password wrong
                //account lock
                var result = await _signInManager.PasswordSignInAsync(user, model.Password,
                    model.RememberMe, lockoutOnFailure: true);

                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid email or password");
            return View(model);
        }
        #endregion

        #region Logout
        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync(); //Delete the cookie from the storage
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region AccessDenied
        [HttpGet]
        public IActionResult AccessDenied() => View();
        #endregion

        #region Forget password
        [HttpGet]
        public IActionResult ForgetPassword() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            //check if email exist or not [exist --> send reset pass link]
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is not null)
            {
                //BaseUrl/Account/ResetPassword?email=mariam.shendy411@gmail.com&token=.....
                //Pass , ConfirmPass
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var resetLink = Url.Action("ResetPassword", "Account",
                    new { email = model.Email, token }, Request.Scheme);

                //Send email to user [Reset password link]
                await _emailService.SendEmailAsync(model.Email, "Reset your password",
                    EmailTemplates.ResetPassword(user.FirstName, resetLink!), ct);
            }

            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet]
        public IActionResult CheckYourInbox() => View();
        #endregion

        #region Reset password
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
                return RedirectToAction(nameof(Login));

            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
            {
                ModelState.AddModelError("", "Invalid request");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password reset successfully. Please login.";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }
        #endregion
    }
}