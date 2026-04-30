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

        // ============================
        // 📋 MY REQUESTS
        // ============================
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 10;
            if (page < 1) page = 1;

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var query = _context.ResourceRequests
                .Where(r => r.UserId == user.Id && r.IsArchived != true)
                .OrderByDescending(r => r.RequestDate);

            var totalRecords = await query.CountAsync();

            var requests = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var model = new StaffRequestsViewModel
            {
                Requests = requests,
                PageNumber = page,
                PageSize = pageSize,
                TotalRecords = totalRecords
            };

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_StaffRequestsTable", model);
            }

            return View(model);
        }

        // ➕ CREATE REQUEST
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ResourceRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            request.Status = "Pending Treasurer Review";
            request.RequestDate = DateTime.Now;
            request.UserId = _userManager.GetUserId(User)!;

            // ✅ MULTI-TENANCY: Assign Branch
            var branchId = _branchService.GetCurrentBranchId();
            if (branchId.HasValue)
            {
                request.BranchId = branchId.Value;
            }

            _context.ResourceRequests.Add(request);
            await _context.SaveChangesAsync();

            // ✅ AUDIT LOG
            await _auditService.LogAsync(
                "Create",
                "Purchase Requisition",
                "ResourceRequest",
                request.Id.ToString(),
                $"Resource request created: '{request.ItemName}' (Qty: {request.Quantity}, Purpose: {request.Purpose})"
            );

            TempData["Success"] = "Submitted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ✏️ EDIT (ONLY PENDING & OWN)
        public async Task<IActionResult> Edit(int id)
        {
            var request = await _context.ResourceRequests.FindAsync(id);

            if (request == null ||
                request.Status != "Pending" && request.Status != "Pending Treasurer Review" ||
                request.UserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ResourceRequest request)
        {
            var existing = await _context.ResourceRequests.FindAsync(request.Id);

            if (existing == null ||
                (existing.Status != "Pending" && existing.Status != "Pending Treasurer Review") ||
                existing.UserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            var oldItem = existing.ItemName;
            var oldQty = existing.Quantity;
            var oldPurpose = existing.Purpose;
            var oldCategory = existing.Category;
            var oldAmount = existing.EstimatedAmount;

            existing.ItemName = request.ItemName;
            existing.Quantity = request.Quantity;
            existing.Purpose = request.Purpose;
            existing.Category = request.Category;
            existing.EstimatedAmount = request.EstimatedAmount;

            await _context.SaveChangesAsync();

            // ✅ AUDIT LOG
            await _auditService.LogAsync(
                "Update",
                "Purchase Requisition",
                "ResourceRequest",
                existing.Id.ToString(),
                $"Request updated: Item '{oldItem}' → '{request.ItemName}', Qty {oldQty} → {request.Quantity}, Category '{oldCategory}' → '{request.Category}', Est. Amount {oldAmount:C} → {request.EstimatedAmount:C}"
            );

            TempData["Success"] = "Request updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // 🗑 DELETE (ONLY PENDING & OWN)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var request = _context.ResourceRequests.Find(id);

            if (request == null ||
                request.Status != "Pending" ||
                request.UserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            var itemName = request.ItemName;
            var qty = request.Quantity;

            _context.ResourceRequests.Remove(request);
            await _context.SaveChangesAsync();

            // ✅ AUDIT LOG
            await _auditService.LogAsync(
                "Delete",
                "Purchase Requisition",
                "ResourceRequest",
                id.ToString(),
                $"Resource request deleted: '{itemName}' (Qty: {qty})"
            );

            return RedirectToAction(nameof(Index));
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
                _context.RiskRecords.Add(risk);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Create", "Operational Oversight", "RiskRecord", risk.Id.ToString(), $"New risk record created: {risk.Title}");
                return RedirectToAction(nameof(Risks));
            }
            return View("Risks", await _context.RiskRecords.Where(r => r.BranchId == _branchService.GetCurrentBranchId()).ToListAsync());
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

        // ===============================
        // ⚠️ INCIDENT MANAGEMENT
        // ===============================
        public async Task<IActionResult> Incidents()
        {
            var branchId = _branchService.GetCurrentBranchId();
            var incidents = await _context.IncidentReports
                .Where(i => i.BranchId == branchId)
                .OrderByDescending(i => i.ReportedDate)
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
                _context.IncidentReports.Add(report);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Create", "Operational Oversight", "IncidentReport", report.Id.ToString(), $"New incident report created: {report.Title}");
                return RedirectToAction(nameof(Incidents));
            }
            return View("Incidents", await _context.IncidentReports.Where(i => i.BranchId == _branchService.GetCurrentBranchId()).ToListAsync());
        }
    }
}
