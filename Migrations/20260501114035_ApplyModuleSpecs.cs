using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Safe_Final_Project.Migrations
{
    /// <inheritdoc />
    public partial class ApplyModuleSpecs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "RiskRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "RiskRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "RiskRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateIdentified",
                table: "RiskRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Impact",
                table: "RiskRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Likelihood",
                table: "RiskRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "RiskRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "RiskRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ActionTaken",
                table: "IncidentReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "IncidentReports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateReported",
                table: "IncidentReports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "IncidentType",
                table: "IncidentReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PriorityLevel",
                table: "IncidentReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "IncidentReports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "AssignedTo",
                table: "ComplianceRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ComplianceRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "ComplianceRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "ComplianceRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "ComplianceRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RequirementType",
                table: "ComplianceRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "ComplianceRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "BarangayPolicies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "BarangayPolicies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "BarangayPolicies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "BarangayPolicies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "ReportRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReportTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneratedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateGenerated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FiltersUsed = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BranchId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportRecords_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportRecords_BranchId",
                table: "ReportRecords",
                column: "BranchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReportRecords");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "DateIdentified",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "Impact",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "Likelihood",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "ActionTaken",
                table: "IncidentReports");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "IncidentReports");

            migrationBuilder.DropColumn(
                name: "DateReported",
                table: "IncidentReports");

            migrationBuilder.DropColumn(
                name: "IncidentType",
                table: "IncidentReports");

            migrationBuilder.DropColumn(
                name: "PriorityLevel",
                table: "IncidentReports");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "IncidentReports");

            migrationBuilder.DropColumn(
                name: "AssignedTo",
                table: "ComplianceRecords");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ComplianceRecords");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ComplianceRecords");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "ComplianceRecords");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "ComplianceRecords");

            migrationBuilder.DropColumn(
                name: "RequirementType",
                table: "ComplianceRecords");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ComplianceRecords");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "BarangayPolicies");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "BarangayPolicies");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "BarangayPolicies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "BarangayPolicies");
        }
    }
}
