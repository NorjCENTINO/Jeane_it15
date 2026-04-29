using System.Collections.Generic;

namespace Safe_Final_Project.Models
{
    public class ChairmanDashboardViewModel
    {
        public int TotalStaff { get; set; }
        public int ActiveRisks { get; set; }
        public int OpenIncidents { get; set; }
        public int PendingCompliance { get; set; }
        public int TotalPolicies { get; set; }

        public List<RiskRecord> RecentRisks { get; set; } = new();
        public List<IncidentReport> RecentIncidents { get; set; } = new();
        public List<BarangayPolicy> RecentPolicies { get; set; } = new();
        public List<ApplicationUser> StaffMembers { get; set; } = new();

        // Already existing procurement data if needed
        public ProcurementReportViewModel ProcurementSummary { get; set; } = new();
    }
}
