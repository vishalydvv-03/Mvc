using LoginMvc.Models.Entities;
using LoginMvc.Models.ViewModels;
using LoginMvc.Persistence;
using LoginMvc.Services.JwtToken;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoginMvc.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext context;
        private readonly IJwtTokenService jwtTokenService;
        public AuthController(AppDbContext context, IJwtTokenService jwtTokenService)
        {
            this.context = context;
            this.jwtTokenService = jwtTokenService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new User()
                {
                    Username = model.Username,
                    Password = model.Password,
                    Role = model.Role,
                };

                await context.Users.AddAsync(user);
                await context.SaveChangesAsync();
                return RedirectToAction("Login");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
                
            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Username == model.Username && u.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            var token = jwtTokenService.GenerateToken(user);
            Response.Cookies.Append("jwtToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.Now.AddHours(1)
            });

            return RedirectToAction("Index", "Home");
        }
    }
}
