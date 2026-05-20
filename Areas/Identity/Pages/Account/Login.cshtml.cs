using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Safe_Final_Project.Data;
using Safe_Final_Project.Models;

namespace Safe_Final_Project.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LoginModel> _logger;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginModel(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            ILogger<LoginModel> logger,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
            _logger = logger;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        public IList<AuthenticationScheme> ExternalLogins { get; set; } = default!;

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, errors = new[] { "Invalid form data." } });
                return Page();
            }

            // =======================
            // 🛡️ RECAPTCHA VALIDATION
            // =======================
            var recaptchaResponse = Request.Form["g-recaptcha-response"];
            if (string.IsNullOrEmpty(recaptchaResponse))
            {
                var errorMsg = "Please complete the reCAPTCHA validation.";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, errors = new[] { errorMsg } });
                
                ModelState.AddModelError("", errorMsg);
                return Page();
            }

            var client = _httpClientFactory.CreateClient();
            var secretKey = _configuration["RecaptchaSettings:SecretKey"];
            var response = await client.PostAsync($"https://www.google.com/recaptcha/api/siteverify?secret={secretKey}&response={recaptchaResponse}", null);

            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = "reCAPTCHA verification failed. Please try again.";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, errors = new[] { errorMsg } });

                ModelState.AddModelError("", errorMsg);
                return Page();
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            var recaptchaResult = JsonSerializer.Deserialize<RecaptchaResult>(jsonString);

            if (recaptchaResult == null || !recaptchaResult.Success)
            {
                var errorMsg = "reCAPTCHA verification failed. Please ensure you are not a robot.";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, errors = new[] { errorMsg } });

                ModelState.AddModelError("", errorMsg);
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);

            if (user == null)
            {
                var errorMsg = "Invalid login attempt.";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = false, errors = new[] { errorMsg } });

                ModelState.AddModelError("", errorMsg);
                return Page();
            }

            // Block login if the user's barangay is inactive (SuperAdmins are exempt)
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("SuperAdmin") && user.BranchId.HasValue)
            {
                var branch = await _context.Branches.FindAsync(user.BranchId.Value);
                if (branch != null && !branch.IsActive)
                {
                    var errorMsg = "Your barangay account is currently deactivated. Please contact the administrator.";
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return new JsonResult(new { success = false, errors = new[] { errorMsg } });

                    ModelState.AddModelError("", errorMsg);
                    return Page();
                }
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                Input.Password,
                Input.RememberMe,
                false);

            if (result.Succeeded)
            {
                string redirectUrl = returnUrl;

                if (roles.Any(r => r.Equals("SuperAdmin", System.StringComparison.OrdinalIgnoreCase)))
                    redirectUrl = Url.Action("Dashboard", "SuperAdmin");
                else if (roles.Any(r => r.Equals("Admin", System.StringComparison.OrdinalIgnoreCase) ||
                                 r.Equals("Chairman", System.StringComparison.OrdinalIgnoreCase) ||
                                 r.Equals("Treasurer", System.StringComparison.OrdinalIgnoreCase)))
                    redirectUrl = Url.Action("Index", "Chairman");
                else if (roles.Any(r => r.Equals("Staff", System.StringComparison.OrdinalIgnoreCase)))
                    redirectUrl = Url.Action("Risks", "Staff");

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return new JsonResult(new { success = true, redirectUrl });

                return LocalRedirect(redirectUrl);
            }

            var failMsg = "Invalid login attempt.";
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return new JsonResult(new { success = false, errors = new[] { failMsg } });

            ModelState.AddModelError("", failMsg);
            return Page();
        }
        public class RecaptchaResult
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }

            [JsonPropertyName("error-codes")]
            public string[]? ErrorCodes { get; set; }
        }
    }
}
