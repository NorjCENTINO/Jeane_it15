using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Safe_Final_Project.Migrations
{
    /// <inheritdoc />
    public partial class FinalSchemaCleanup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastAssessment",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "MitigationPlan",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "NextAssessment",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "IncidentDate",
                table: "IncidentReports");

            migrationBuilder.DropColumn(
                name: "ReportedDate",
                table: "IncidentReports");

            migrationBuilder.DropColumn(
                name: "Severity",
                table: "IncidentReports");

            migrationBuilder.DropColumn(
                name: "LastUpdated",
                table: "ComplianceRecords");

            migrationBuilder.DropColumn(
                name: "NextAuditDate",
                table: "ComplianceRecords");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "BarangayPolicies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "BarangayPolicies");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "BarangayPolicies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastAssessment",
                table: "RiskRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "MitigationPlan",
                table: "RiskRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "NextAssessment",
                table: "RiskRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "IncidentDate",
                table: "IncidentReports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ReportedDate",
                table: "IncidentReports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Severity",
                table: "IncidentReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdated",
                table: "ComplianceRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "NextAuditDate",
                table: "ComplianceRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "BarangayPolicies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "BarangayPolicies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "BarangayPolicies",
                type: "datetime2",
                nullable: true);
        }
    }
}
