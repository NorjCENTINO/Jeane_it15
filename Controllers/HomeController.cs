using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Linq;
using Safe_Final_Project.Models;
using Safe_Final_Project.Data;
using Safe_Final_Project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Safe_Final_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public HomeController(
            SignInManager<ApplicationUser> signInManager, 
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IAuditService auditService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
            _auditService = auditService;
        }

        // SPLASH SCREEN
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }
 
        // RESIDENT WATCHER (MAIN PORTAL)
        [AllowAnonymous]
        public IActionResult ResidentWatcher()
        {
            return View();
        }


        [AllowAnonymous]
        public IActionResult Policies()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Announcements()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult PublicReports()
        {
            return View();
        }

        // ⚠️ PUBLIC INCIDENT REPORTING
        [AllowAnonymous]
        public async Task<IActionResult> ReportIncident()
        {
            ViewBag.Branches = await _context.Branches.ToListAsync();
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReportIncident(IncidentReport report)
        {
            // Remove properties that we set automatically from validation
            ModelState.Remove("DateReported");
            ModelState.Remove("CreatedAt");
            ModelState.Remove("UpdatedAt");

            if (ModelState.IsValid)
            {
                report.DateReported = DateTime.Now;
                report.DateReported = DateTime.Now; // New
                report.CreatedAt = DateTime.Now;
                report.UpdatedAt = DateTime.Now;
                report.Status = "Reported";
                // If a name was provided in the form, use it. Otherwise, use user identity or "Anonymous Resident"
                if (string.IsNullOrWhiteSpace(report.ReportedBy))
                {
                    report.ReportedBy = User.Identity?.IsAuthenticated == true ? User.Identity.Name : "Anonymous Resident";
                }
                
                _context.IncidentReports.Add(report);
                await _context.SaveChangesAsync();

                await _auditService.LogAsync("Public Submission", "Community Safety", "IncidentReport", report.Id.ToString(), "A new incident was reported via the public portal.");
                
                TempData["Success"] = "Thank you! Your report has been submitted successfully. Our team will review it shortly.";
                return RedirectToAction(nameof(ResidentWatcher));
            }
            return View(report);
        }

        // =============================================
        // ✅ DASHBOARD STATISTICS (CENTRALIZED)
        // =============================================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetDashboardStats()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var roles = await _userManager.GetRolesAsync(user);
            var mainRole = roles.FirstOrDefault();

            object stats;

            if (mainRole == "SuperAdmin")
            {
                stats = new
                {
                    totalRisks = await _context.RiskRecords.CountAsync(),
                    totalCompliance = await _context.ComplianceRecords.CountAsync(),
                    totalIncidents = await _context.IncidentReports.CountAsync(),
                    totalUsers = await _context.Users.CountAsync(),
                    totalAuditLogs = await _context.AuditLogs.CountAsync()
                };
            }
            else if (mainRole == "Admin" || mainRole == "Chairman")
            {
                stats = new
                {
                    totalStaff = await _context.Users.CountAsync(u => u.BranchId == user.BranchId),
                    activeRisks = await _context.RiskRecords.CountAsync(r => r.BranchId == user.BranchId && r.Level != "Low"),
                    pendingCompliance = await _context.ComplianceRecords.CountAsync(c => c.BranchId == user.BranchId && c.Status != "Compliant"),
                    openIncidents = await _context.IncidentReports.CountAsync(i => i.BranchId == user.BranchId && i.Status != "Resolved"),
                    totalPolicies = await _context.BarangayPolicies.CountAsync(p => p.BranchId == user.BranchId && p.Status == "Active")
                };
            }
            else if (mainRole == "Staff")
            {
                stats = new
                {
                    myRisks = await _context.RiskRecords.CountAsync(r => r.BranchId == user.BranchId),
                    myIncidents = await _context.IncidentReports.CountAsync(i => i.BranchId == user.BranchId),
                    myCompliance = await _context.ComplianceRecords.CountAsync(c => c.BranchId == user.BranchId)
                };
            }
            else
            {
                stats = new { };
            }

            return Json(stats);
        }

        [Authorize]
        public IActionResult Privacy()
        {
            return View();
        }

        // ✅ LOGOUT METHOD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // ✅ AUDIT LOG (before sign out, so user is still authenticated)
            await _auditService.LogAsync(
                "Logout",
                "Authentication",
                "ApplicationUser",
                "",
                $"User '{User.Identity?.Name}' logged out"
            );

            await _signInManager.SignOutAsync();

            // 🔥 Go to original landing page (Splash Screen) instead of ResidentWatcher
            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
