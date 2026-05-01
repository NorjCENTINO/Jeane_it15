using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Safe_Final_Project.Data;
using Safe_Final_Project.Models;
using Safe_Final_Project.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Safe_Final_Project.Controllers
{
    [Authorize(Roles = "Admin,Chairman")]
    public class ChairmanController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;
        private readonly IBranchService _branchService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ChairmanController(
            ApplicationDbContext context, 
            IAuditService auditService, 
            IBranchService branchService,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _auditService = auditService;
            _branchService = branchService;
            _userManager = userManager;
            _roleManager = roleManager;
        }


        // ===============================
        // ✅ DASHBOARD (CARD STYLE)
        // ===============================
        public async Task<IActionResult> Index(DateTime? startDate = null, DateTime? endDate = null)
        {
            var branchId = _branchService.GetCurrentBranchId();
            
            // ✅ CHAIRMAN DASHBOARD MODEL
            var dashboardModel = new ChairmanDashboardViewModel
            {
                TotalStaff = await _userManager.Users.CountAsync(u => u.BranchId == branchId),
                ActiveRisks = await _context.RiskRecords.CountAsync(r => r.BranchId == branchId && r.Level != "Low"),
                OpenIncidents = await _context.IncidentReports.CountAsync(i => i.BranchId == branchId && i.Status != "Resolved" && i.Status != "Closed"),
                PendingCompliance = await _context.ComplianceRecords.CountAsync(c => c.BranchId == branchId && c.Status != "Compliant"),
                TotalPolicies = await _context.BarangayPolicies.CountAsync(p => p.BranchId == branchId && p.Status == "Active"),
                
                RecentRisks = await _context.RiskRecords.Where(r => r.BranchId == branchId).OrderByDescending(r => r.DateIdentified).Take(5).ToListAsync(),
                RecentIncidents = await _context.IncidentReports.Where(i => i.BranchId == branchId).OrderByDescending(i => i.DateReported).Take(5).ToListAsync(),
                RecentPolicies = await _context.BarangayPolicies.Where(p => p.BranchId == branchId).OrderByDescending(p => p.CreatedAt).Take(5).ToListAsync()
            };

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(dashboardModel);
            }

            return View(dashboardModel);
        }

        // ===============================
        // 📊 REPORTS MODULE (General)
        // ===============================
        public async Task<IActionResult> Reports()
        {
            var branchId = _branchService.GetCurrentBranchId();
            var dashboardModel = new ChairmanDashboardViewModel
            {
                TotalStaff = await _userManager.Users.CountAsync(u => u.BranchId == branchId),
                ActiveRisks = await _context.RiskRecords.CountAsync(r => r.BranchId == branchId && r.Level != "Low"),
                OpenIncidents = await _context.IncidentReports.CountAsync(i => i.BranchId == branchId && i.Status != "Resolved" && i.Status != "Closed"),
                PendingCompliance = await _context.ComplianceRecords.CountAsync(c => c.BranchId == branchId && c.Status != "Compliant"),
                TotalPolicies = await _context.BarangayPolicies.CountAsync(p => p.BranchId == branchId && p.Status == "Active")
            };

            return View(dashboardModel);
        }
        // ===============================
        // 👥 PERSONNEL MANAGEMENT
        // ===============================
        public async Task<IActionResult> Personnel()
        {
            var branchId = _branchService.GetCurrentBranchId();
            var staff = await _userManager.Users
                .Where(u => u.BranchId == branchId)
                .ToListAsync();

            var staffWithRoles = new List<UserWithRoleViewModel>();
            foreach (var user in staff)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Staff")) // Only show those with Staff role
                {
                    staffWithRoles.Add(new UserWithRoleViewModel
                    {
                        User = user,
                        Role = "Staff"
                    });
                }
            }
            return View(staffWithRoles);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStaff(AddAdminViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Re-load the personnel list if validation fails
                return await Personnel();
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                TempData["Error"] = "A user with this email already exists.";
                return RedirectToAction(nameof(Personnel));
            }

            var branchId = _branchService.GetCurrentBranchId();
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,
                FullName = model.FullName,
                BranchId = branchId
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Staff");
                await _auditService.LogAsync("Create", "Personnel Management", "ApplicationUser", user.Id, $"New Staff account created: {user.Email}");

                TempData["Success"] = "Staff account created successfully.";
            }
            else
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
            }

            return RedirectToAction(nameof(Personnel));
        }

        // ===============================
        // 🛡️ RISK MANAGEMENT
        // ===============================
        public async Task<IActionResult> Risks()
        {
            var branchId = _branchService.GetCurrentBranchId();
            var risks = await _context.RiskRecords
                .Where(r => r.BranchId == branchId)
                .OrderByDescending(r => r.Level)
                .ToListAsync();
            return View(risks);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRisk(RiskRecord risk)
        {
            if (ModelState.IsValid)
            {
                risk.BranchId = _branchService.GetCurrentBranchId();
                risk.DateIdentified = DateTime.Now;
                _context.RiskRecords.Add(risk);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Create", "Operational Oversight", "RiskRecord", risk.Id.ToString(), $"New risk record created: {risk.Title}");
                return RedirectToAction(nameof(Risks));
            }
            return View("Risks", await _context.RiskRecords.Where(r => r.BranchId == _branchService.GetCurrentBranchId()).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRisk(RiskRecord risk)
        {
            var existing = await _context.RiskRecords.FindAsync(risk.Id);
            if (existing == null) return NotFound();

            existing.Title = risk.Title;
            existing.Category = risk.Category;
            existing.Location = risk.Location;
            existing.Description = risk.Description;
            existing.Likelihood = risk.Likelihood;
            existing.Impact = risk.Impact;
            existing.Status = risk.Status;

            await _context.SaveChangesAsync();
            await _auditService.LogAsync("Update", "Operational Oversight", "RiskRecord", risk.Id.ToString(), $"Risk record updated: {risk.Title}");
            return RedirectToAction(nameof(Risks));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRisk(int id)
        {
            var risk = await _context.RiskRecords.FindAsync(id);
            if (risk != null)
            {
                _context.RiskRecords.Remove(risk);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Delete", "Operational Oversight", "RiskRecord", id.ToString(), $"Risk record deleted: {risk.Title}");
            }
            return RedirectToAction(nameof(Risks));
        }

        // ===============================
        // ✅ COMPLIANCE MANAGEMENT
        // ===============================
        public async Task<IActionResult> Compliance()
        {
            var branchId = _branchService.GetCurrentBranchId();
            var compliance = await _context.ComplianceRecords
                .Where(c => c.BranchId == branchId)
                .ToListAsync();
            return View(compliance);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCompliance(ComplianceRecord record)
        {
            if (ModelState.IsValid)
            {
                record.BranchId = _branchService.GetCurrentBranchId();
                _context.ComplianceRecords.Add(record);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Create", "Operational Oversight", "ComplianceRecord", record.Id.ToString(), $"New compliance record created: {record.Title}");
                return RedirectToAction(nameof(Compliance));
            }
            return View("Compliance", await _context.ComplianceRecords.Where(c => c.BranchId == _branchService.GetCurrentBranchId()).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCompliance(ComplianceRecord record)
        {
            var existing = await _context.ComplianceRecords.FindAsync(record.Id);
            if (existing == null) return NotFound();

            existing.Title = record.Title;
            existing.RequirementType = record.RequirementType;
            existing.AssignedTo = record.AssignedTo;
            existing.Description = record.Description;
            existing.DueDate = record.DueDate;
            existing.Status = record.Status;
            existing.Remarks = record.Remarks;

            await _context.SaveChangesAsync();
            await _auditService.LogAsync("Update", "Operational Oversight", "ComplianceRecord", record.Id.ToString(), $"Compliance record updated: {record.Title}");
            return RedirectToAction(nameof(Compliance));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCompliance(int id)
        {
            var record = await _context.ComplianceRecords.FindAsync(id);
            if (record != null)
            {
                _context.ComplianceRecords.Remove(record);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Delete", "Operational Oversight", "ComplianceRecord", id.ToString(), $"Compliance record deleted: {record.Title}");
            }
            return RedirectToAction(nameof(Compliance));
        }

        // ===============================
        // ⚠️ INCIDENT MANAGEMENT
        // ===============================
        public async Task<IActionResult> Incidents()
        {
            var branchId = _branchService.GetCurrentBranchId();
            var incidents = await _context.IncidentReports
                .Where(i => i.BranchId == branchId)
                .OrderByDescending(i => i.DateReported)
                .ToListAsync();
            return View(incidents);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateIncident(IncidentReport report)
        {
            if (ModelState.IsValid)
            {
                report.BranchId = _branchService.GetCurrentBranchId();
                report.DateReported = DateTime.Now;
                report.CreatedAt = DateTime.Now;
                report.UpdatedAt = DateTime.Now;
                _context.IncidentReports.Add(report);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Create", "Operational Oversight", "IncidentReport", report.Id.ToString(), $"New incident report created: {report.Title}");
                return RedirectToAction(nameof(Incidents));
            }
            return View("Incidents", await _context.IncidentReports.Where(i => i.BranchId == _branchService.GetCurrentBranchId()).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateIncident(IncidentReport report)
        {
            var existing = await _context.IncidentReports.FindAsync(report.Id);
            if (existing == null) return NotFound();

            existing.Title = report.Title;
            existing.IncidentType = report.IncidentType;
            existing.Location = report.Location;
            existing.Description = report.Description;
            existing.PriorityLevel = report.PriorityLevel;
            existing.Status = report.Status;
            existing.ActionTaken = report.ActionTaken;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            await _auditService.LogAsync("Update", "Operational Oversight", "IncidentReport", report.Id.ToString(), $"Incident report updated: {report.Title}");
            return RedirectToAction(nameof(Incidents));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteIncident(int id)
        {
            var report = await _context.IncidentReports.FindAsync(id);
            if (report != null)
            {
                _context.IncidentReports.Remove(report);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Delete", "Operational Oversight", "IncidentReport", id.ToString(), $"Incident report deleted: {report.Title}");
            }
            return RedirectToAction(nameof(Incidents));
        }

        // ===============================
        // 📜 POLICY GOVERNANCE
        // ===============================
        public async Task<IActionResult> Policies()
        {
            var branchId = _branchService.GetCurrentBranchId();
            var policies = await _context.BarangayPolicies
                .Where(p => p.BranchId == branchId)
                .ToListAsync();
            return View(policies);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePolicy(BarangayPolicy policy)
        {
            if (ModelState.IsValid)
            {
                policy.BranchId = _branchService.GetCurrentBranchId();
                policy.CreatedAt = DateTime.Now;
                policy.UpdatedAt = DateTime.Now;
                _context.BarangayPolicies.Add(policy);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Create", "Policy Governance", "BarangayPolicy", policy.Id.ToString(), $"New policy created: {policy.Title}");
                return RedirectToAction(nameof(Policies));
            }
            return View("Policies", await _context.BarangayPolicies.Where(p => p.BranchId == _branchService.GetCurrentBranchId()).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePolicy(BarangayPolicy policy)
        {
            var existing = await _context.BarangayPolicies.FindAsync(policy.Id);
            if (existing == null) return NotFound();

            existing.Title = policy.Title;
            existing.Category = policy.Category;
            existing.Description = policy.Description;
            existing.EffectiveDate = policy.EffectiveDate;
            existing.Status = policy.Status;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            await _auditService.LogAsync("Update", "Policy Governance", "BarangayPolicy", policy.Id.ToString(), $"Policy updated: {policy.Title}");
            return RedirectToAction(nameof(Policies));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePolicy(int id)
        {
            var policy = await _context.BarangayPolicies.FindAsync(id);
            if (policy != null)
            {
                _context.BarangayPolicies.Remove(policy);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Delete", "Policy Governance", "BarangayPolicy", id.ToString(), $"Policy deleted: {policy.Title}");
            }
            return RedirectToAction(nameof(Policies));
        }

        // ===============================
        // 👤 PROFILE & LOGOUT
        // ===============================
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();
            return View(user);
        }
    }
}
