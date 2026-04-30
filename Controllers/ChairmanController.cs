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
            
            var requestQuery = _context.ResourceRequests.Where(r => r.BranchId == branchId);
            var invoiceQuery = _context.Invoices.Where(i => i.BranchId == branchId);

            if (startDate.HasValue)
            {
                requestQuery = requestQuery.Where(r => r.RequestDate >= startDate.Value);
                invoiceQuery = invoiceQuery.Where(i => i.CreatedDate >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                requestQuery = requestQuery.Where(r => r.RequestDate <= endDate.Value);
                invoiceQuery = invoiceQuery.Where(i => i.CreatedDate <= endDate.Value);
            }

            var allRequests = requestQuery.ToList();
            var allInvoices = invoiceQuery.ToList();

            var procurementSummary = new Safe_Final_Project.Models.ProcurementReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalRequests = allRequests.Count,
                ApprovedRequests = allRequests.Count(r => r.Status == "Approved" || r.Status == "ToReceive" || r.Status == "Partially Received" || r.Status == "Completed"),
                RejectedRequests = allRequests.Count(r => r.Status == "Rejected"),
                PendingRequests = allRequests.Count(r => r.Status == "Pending" || r.Status == "ForChairman"),
                TotalSpending = allInvoices.Where(i => i.PaymentStatus == "Paid").Sum(i => i.TotalAmount),
                PaidInvoices = allInvoices.Count(i => i.PaymentStatus == "Paid"),
                UnpaidInvoices = allInvoices.Count(i => i.PaymentStatus == "Unpaid"),

                SpendingByCategory = allRequests
                    .Where(r => !string.IsNullOrEmpty(r.Category))
                    .GroupBy(r => r.Category)
                    .Select(g => new ChartDataPoint
                    {
                        Label = g.Key,
                        Value = g.Sum(r => r.TotalAmount ?? 0)
                    })
                    .OrderByDescending(d => d.Value)
                    .ToList(),

                MonthlySpendingTrend = (startDate.HasValue && endDate.HasValue) ?
                    allInvoices
                        .GroupBy(i => i.CreatedDate.Date)
                        .Select(g => new ChartDataPoint
                        {
                            Label = g.Key.ToString("MMM dd"),
                            Value = g.Sum(i => i.TotalAmount)
                        })
                        .OrderBy(d => DateTime.ParseExact(d.Label, "MMM dd", null))
                        .ToList()
                    :
                    allInvoices
                        .GroupBy(i => new { i.CreatedDate.Year, i.CreatedDate.Month })
                        .Select(g => new ChartDataPoint
                        {
                            Label = $"{System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(g.Key.Month)} {g.Key.Year}",
                            Value = g.Sum(i => i.TotalAmount)
                        })
                        .OrderBy(d => d.Label)
                        .Take(12)
                        .ToList(),

                RequestStatusDistribution = new List<ChartDataPoint>
                {
                    new ChartDataPoint { Label = "Approved", Value = allRequests.Count(r => r.Status == "Approved" || r.Status == "Completed") },
                    new ChartDataPoint { Label = "Pending", Value = allRequests.Count(r => r.Status == "Pending" || r.Status == "ForChairman") },
                    new ChartDataPoint { Label = "Rejected", Value = allRequests.Count(r => r.Status == "Rejected") }
                },

                RecentApprovals = allRequests
                    .Where(r => r.Status == "Approved" || r.Status == "Completed")
                    .OrderByDescending(r => r.DecisionDate)
                    .Take(5)
                    .ToList()
            };

            // ✅ CHAIRMAN DASHBOARD MODEL
            var dashboardModel = new ChairmanDashboardViewModel
            {
                ProcurementSummary = procurementSummary,
                TotalStaff = await _userManager.Users.CountAsync(u => u.BranchId == branchId),
                ActiveRisks = await _context.RiskRecords.CountAsync(r => r.BranchId == branchId && r.Level != "Low"),
                OpenIncidents = await _context.IncidentReports.CountAsync(i => i.BranchId == branchId && i.Status != "Resolved" && i.Status != "Closed"),
                PendingCompliance = await _context.ComplianceRecords.CountAsync(c => c.BranchId == branchId && c.Status != "Compliant"),
                TotalPolicies = await _context.BarangayPolicies.CountAsync(p => p.BranchId == branchId && p.IsActive),
                
                RecentRisks = await _context.RiskRecords.Where(r => r.BranchId == branchId).OrderByDescending(r => r.LastAssessment).Take(5).ToListAsync(),
                RecentIncidents = await _context.IncidentReports.Where(i => i.BranchId == branchId).OrderByDescending(i => i.ReportedDate).Take(5).ToListAsync(),
                RecentPolicies = await _context.BarangayPolicies.Where(p => p.BranchId == branchId).OrderByDescending(p => p.CreatedDate).Take(5).ToListAsync()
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
        // ✅ VIEW REQUESTS FOR APPROVAL
        // ===============================
        public IActionResult ForApproval(int page = 1)
        {
            int pageSize = 10;
            if (page < 1) page = 1;

            var branchId = _branchService.GetCurrentBranchId();


            var query = _context.ResourceRequests
                .Include(r => r.User)
                .Include(r => r.ForwardedByUser)
                .Where(r => r.BranchId == branchId && r.Status == "ForChairman");


            var totalRecords = query.Count();

            var requests = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new ResourceRequestViewModel
            {
                Requests = requests,
                PageNumber = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                ControllerName = "Chairman",
                ActionName = "ForApproval"
            };

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_ForApprovalTable", model);
            }

            return View(model);
        }

        // ===============================
        // ✅ APPROVE REQUEST
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var branchId = _branchService.GetCurrentBranchId();
            var request = await _context.ResourceRequests
                .FirstOrDefaultAsync(r => r.Id == id && r.BranchId == branchId);

            if (request == null || request.Status != "ForChairman")

                return BadRequest();

            request.Status = "Approved";
            request.DecisionDate = DateTime.Now;

            _context.SaveChanges();

            // ✅ AUDIT LOG
            await _auditService.LogAsync(
                "Approve",
                "Purchase Requisition",
                "ResourceRequest",
                id.ToString(),
                $"Request '{request.ItemName}' (Qty: {request.Quantity}) approved by Chairman"
            );

            return RedirectToAction(nameof(ForApproval));
        }

        // ===============================
        // ❌ REJECT REQUEST
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var branchId = _branchService.GetCurrentBranchId();
            var request = await _context.ResourceRequests
                .FirstOrDefaultAsync(r => r.Id == id && r.BranchId == branchId);

            if (request == null || request.Status != "ForChairman")

                return BadRequest();

            request.Status = "Rejected";
            request.DecisionDate = DateTime.Now;

            _context.SaveChanges();

            // ✅ AUDIT LOG
            await _auditService.LogAsync(
                "Reject",
                "Purchase Requisition",
                "ResourceRequest",
                id.ToString(),
                $"Request '{request.ItemName}' (Qty: {request.Quantity}) rejected by Chairman"
            );

            return RedirectToAction(nameof(ForApproval));
        }

        // ===============================
        // 📋 VIEW REJECTED ONLY
        // ===============================
        public IActionResult RejectedCompleted(int page = 1)
        {
            int pageSize = 10;
            if (page < 1) page = 1;

            var branchId = _branchService.GetCurrentBranchId();


            var query = _context.ResourceRequests
                .Include(r => r.User)
                .Where(r => r.BranchId == branchId && (r.Status == "Rejected" || r.Status == "Completed") && !r.IsArchived);


            var totalRecords = query.Count();

            var requests = query
                .OrderByDescending(r => r.DecisionDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new ResourceRequestViewModel
            {
                Requests = requests,
                PageNumber = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                ControllerName = "Chairman",
                ActionName = "RejectedCompleted"
            };

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_RejectedCompletedTable", model);
            }

            return View(model);
        }

        // ===============================
        // 📊 PROCUREMENT REPORTS
        // ===============================
        public IActionResult Reports()
        {
            var branchId = _branchService.GetCurrentBranchId();
            var allRequests = _context.ResourceRequests
                .Where(r => r.BranchId == branchId).ToList();
            var allInvoices = _context.Invoices
                .Where(i => i.BranchId == branchId).ToList();


            var model = new Safe_Final_Project.Models.ProcurementReportViewModel
            {
                TotalRequests = allRequests.Count,
                ApprovedRequests = allRequests.Count(r => r.Status == "Approved" || r.Status == "ToReceive" || r.Status == "Partially Received" || r.Status == "Completed"),
                RejectedRequests = allRequests.Count(r => r.Status == "Rejected"),
                PendingRequests = allRequests.Count(r => r.Status == "Pending" || r.Status == "ForChairman"),
                TotalSpending = allInvoices.Where(i => i.PaymentStatus == "Paid").Sum(i => i.TotalAmount),
                PaidInvoices = allInvoices.Count(i => i.PaymentStatus == "Paid"),
                UnpaidInvoices = allInvoices.Count(i => i.PaymentStatus == "Unpaid")
            };

            return View(model);
        }

        // ===============================
        // 📦 ARCHIVE
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Archive(int id)
        {
            var branchId = _branchService.GetCurrentBranchId();
            var request = await _context.ResourceRequests
                .FirstOrDefaultAsync(r => r.Id == id && r.BranchId == branchId);

            if (request == null)

                return NotFound();

            if (request.Status != "Completed" && request.Status != "Rejected")
                return BadRequest("Only Completed or Rejected requests can be archived.");

            request.IsArchived = true;
            request.ArchivedDate = DateTime.Now;
            _context.SaveChanges();

            // ✅ AUDIT LOG
            await _auditService.LogAsync(
                "Archive",
                "Purchase Requisition",
                "ResourceRequest",
                id.ToString(),
                $"Request '{request.ItemName}' archived by Chairman"
            );

            TempData["Success"] = "Request archived successfully.";
            return RedirectToAction(nameof(RejectedCompleted));
        }

        // 📦 UNARCHIVE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unarchive(int id)
        {
            var branchId = _branchService.GetCurrentBranchId();
            var request = await _context.ResourceRequests
                .FirstOrDefaultAsync(r => r.Id == id && r.BranchId == branchId);

            if (request == null)

                return NotFound();

            request.IsArchived = false;
            request.ArchivedDate = null;
            _context.SaveChanges();

            // ✅ AUDIT LOG
            await _auditService.LogAsync(
                "Unarchive",
                "Purchase Requisition",
                "ResourceRequest",
                id.ToString(),
                $"Request '{request.ItemName}' restored from archive by Chairman"
            );

            TempData["Success"] = "Request restored from archive.";
            return RedirectToAction(nameof(ArchivedList));
        }

        // 📦 VIEW ARCHIVED LIST
        public IActionResult ArchivedList(int page = 1)
        {
            int pageSize = 10;
            if (page < 1) page = 1;

            var branchId = _branchService.GetCurrentBranchId();


            var query = _context.ResourceRequests
                .Include(r => r.User)
                .Where(r => r.BranchId == branchId && r.IsArchived);


            var totalRecords = query.Count();

            var archived = query
                .OrderByDescending(r => r.ArchivedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var model = new ResourceRequestViewModel
            {
                Requests = archived,
                PageNumber = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                ControllerName = "Chairman",
                ActionName = "ArchivedList"
            };

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_ArchivedListTable", model);
            }

            return View(model);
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
                _context.BarangayPolicies.Add(policy);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync("Create", "Policy Governance", "BarangayPolicy", policy.Id.ToString(), $"New policy created: {policy.Title}");
                return RedirectToAction(nameof(Policies));
            }
            return View("Policies", await _context.BarangayPolicies.Where(p => p.BranchId == _branchService.GetCurrentBranchId()).ToListAsync());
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
