using CloudinaryDotNet.Actions;
using DotNetDiary.Web.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DotNetDiary.Web.Controllers
{
    public class AccountController : Controller
    {

        private readonly UserManager<IdentityUser> userManager;
        private readonly SignInManager<IdentityUser> signInManager;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {

            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM registerVM)
        {
            var identityUser = new IdentityUser
            {
                UserName = registerVM.Username,
                Email = registerVM.Email,

            };
            var identityResult = await userManager.CreateAsync(identityUser, registerVM.Password);
            if (identityResult.Succeeded)
            {
                var roleIdentityResult = await userManager.AddToRoleAsync(identityUser, "User");
                //Show Success notification
                TempData["SuccessMessage"] = "Registration successful! You can now log in.";
                return RedirectToAction("Register");
            }
            //show unsuccessful notification
            // Join all errors into one string
            var errorMessages = string.Join(" | ", identityResult.Errors.Select(e => e.Description));

            TempData["ErrorMessage"] = "Registration failed. Please try again. " + errorMessages;
            return View();

        }


        [HttpGet]
        public async Task<IActionResult> Login(string returnURL)
        {
            var model = new LoginVM
            {
                returnUrl = returnURL,

            };
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            var signInResult = await signInManager.PasswordSignInAsync(loginVM.Username,
                loginVM.Password, false, false);
            if (signInResult!=null && signInResult.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(loginVM.returnUrl))
                {
                    return RedirectToAction(loginVM.returnUrl);
                }
                //show success message
                return RedirectToAction("Index", "Home");
            }
            //Show error
            //var errors = string.Join(signInResult.
            TempData["ErrorMessage"] = "Login Failed!! ";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
