using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Safe_Final_Project.Data;
using Safe_Final_Project.Models;
using Safe_Final_Project.Services;
using Microsoft.EntityFrameworkCore;

namespace Safe_Final_Project.Controllers
{
    [Authorize(Roles = "Staff")]
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;
        private readonly IBranchService _branchService;
        private readonly UserManager<ApplicationUser> _userManager;

        public StaffController(
            ApplicationDbContext context,
            IAuditService auditService,
            IBranchService branchService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _auditService = auditService;
            _branchService = branchService;
            _userManager = userManager;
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

        public async Task<IActionResult> Reports()
        {
            var branchId = _branchService.GetCurrentBranchId();
            var model = new ChairmanDashboardViewModel
            {
                ActiveRisks = await _context.RiskRecords.CountAsync(r => r.BranchId == branchId && r.Status == "Active"),
                PendingCompliance = await _context.ComplianceRecords.CountAsync(c => c.BranchId == branchId && c.Status != "Compliant"),
                OpenIncidents = await _context.IncidentReports.CountAsync(i => i.BranchId == branchId && i.Status != "Resolved" && i.Status != "Closed"),
                TotalPolicies = await _context.BarangayPolicies.CountAsync(p => p.BranchId == branchId && p.Status == "Active")
            };
            return View(model);
        }
    }
}
