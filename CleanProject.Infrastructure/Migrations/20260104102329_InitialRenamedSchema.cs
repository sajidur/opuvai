using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CleanProject.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialRenamedSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DistrictDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Donors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonorDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LedgerGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LedgerGroupDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LedgerGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DonorID = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProjectDurationInMonth = table.Column<int>(type: "int", nullable: false),
                    FocalPerson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblLogIn",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AreaOfficeID = table.Column<int>(type: "int", nullable: false),
                    HasDashboardAccess = table.Column<bool>(type: "bit", nullable: false),
                    HasExpenditureAccess = table.Column<bool>(type: "bit", nullable: false),
                    HasReportAccess = table.Column<bool>(type: "bit", nullable: false),
                    HasCreateProjectAccess = table.Column<bool>(type: "bit", nullable: false),
                    HasSettingsAccess = table.Column<bool>(type: "bit", nullable: false),
                    HasAllEditAccess = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblLogIn", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AreaOffices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaOfficeDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DistrictID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AreaOffices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AreaOffices_Districts_DistrictID",
                        column: x => x.DistrictID,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LedgerSubGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LedgerSubGroupDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LedgerGroupID = table.Column<int>(type: "int", nullable: false),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LedgerSubGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LedgerSubGroups_LedgerGroups_LedgerGroupID",
                        column: x => x.LedgerGroupID,
                        principalTable: "LedgerGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectQuarterPeriods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    Y1Q1Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y1Q1End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y1Q2Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y1Q2End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y1Q3Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y1Q3End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y1Q4Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y1Q4End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y2Q1Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y2Q1End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y2Q2Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y2Q2End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y2Q3Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y2Q3End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y2Q4Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y2Q4End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y3Q1Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y3Q1End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y3Q2Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y3Q2End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y3Q3Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y3Q3End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y3Q4Start = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Y3Q4End = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectQuarterPeriods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectQuarterPeriods_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectWithAreas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    AreaOfficeID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectWithAreas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectWithAreas_AreaOffices_AreaOfficeID",
                        column: x => x.AreaOfficeID,
                        principalTable: "AreaOffices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectWithAreas_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserProjectMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    AreaOfficeID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProjectMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserProjectMappings_AreaOffices_AreaOfficeID",
                        column: x => x.AreaOfficeID,
                        principalTable: "AreaOffices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserProjectMappings_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserProjectMappings_tblLogIn_UserID",
                        column: x => x.UserID,
                        principalTable: "tblLogIn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ledgers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LedgerCodeDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LedgerSubGroupID = table.Column<int>(type: "int", nullable: false),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ledgers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ledgers_LedgerSubGroups_LedgerSubGroupID",
                        column: x => x.LedgerSubGroupID,
                        principalTable: "LedgerSubGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Budgets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    AreaOfficeID = table.Column<int>(type: "int", nullable: false),
                    LedgerID = table.Column<int>(type: "int", nullable: false),
                    Y1Q1Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y1Q2Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y1Q3Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y1Q4Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y2Q1Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y2Q2Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y2Q3Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y2Q4Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y3Q1Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y3Q2Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y3Q3Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y3Q4Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y4Q1Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y4Q2Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y4Q3Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y4Q4Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y5Q1Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y5Q2Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y5Q3Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Y5Q4Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Budgets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Budgets_AreaOffices_AreaOfficeID",
                        column: x => x.AreaOfficeID,
                        principalTable: "AreaOffices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Budgets_Ledgers_LedgerID",
                        column: x => x.LedgerID,
                        principalTable: "Ledgers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Budgets_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    AreaOfficeID = table.Column<int>(type: "int", nullable: false),
                    LedgerID = table.Column<int>(type: "int", nullable: false),
                    ExpenseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VoucherType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VoucherNo = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expenses_AreaOffices_AreaOfficeID",
                        column: x => x.AreaOfficeID,
                        principalTable: "AreaOffices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Expenses_Ledgers_LedgerID",
                        column: x => x.LedgerID,
                        principalTable: "Ledgers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Expenses_Projects_ProjectID",
                        column: x => x.ProjectID,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AreaOffices_DistrictID",
                table: "AreaOffices",
                column: "DistrictID");

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_AreaOfficeID",
                table: "Budgets",
                column: "AreaOfficeID");

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_LedgerID",
                table: "Budgets",
                column: "LedgerID");

            migrationBuilder.CreateIndex(
                name: "IX_Budgets_ProjectID",
                table: "Budgets",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_AreaOfficeID",
                table: "Expenses",
                column: "AreaOfficeID");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_LedgerID",
                table: "Expenses",
                column: "LedgerID");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_ProjectID",
                table: "Expenses",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_LedgerSubGroupID",
                table: "Ledgers",
                column: "LedgerSubGroupID");

            migrationBuilder.CreateIndex(
                name: "IX_LedgerSubGroups_LedgerGroupID",
                table: "LedgerSubGroups",
                column: "LedgerGroupID");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectQuarterPeriods_ProjectID",
                table: "ProjectQuarterPeriods",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectWithAreas_AreaOfficeID",
                table: "ProjectWithAreas",
                column: "AreaOfficeID");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectWithAreas_ProjectID",
                table: "ProjectWithAreas",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_UserProjectMappings_AreaOfficeID",
                table: "UserProjectMappings",
                column: "AreaOfficeID");

            migrationBuilder.CreateIndex(
                name: "IX_UserProjectMappings_ProjectID",
                table: "UserProjectMappings",
                column: "ProjectID");

            migrationBuilder.CreateIndex(
                name: "IX_UserProjectMappings_UserID",
                table: "UserProjectMappings",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Budgets");

            migrationBuilder.DropTable(
                name: "Donors");

            migrationBuilder.DropTable(
                name: "Expenses");

            migrationBuilder.DropTable(
                name: "ProjectQuarterPeriods");

            migrationBuilder.DropTable(
                name: "ProjectWithAreas");

            migrationBuilder.DropTable(
                name: "UserProjectMappings");

            migrationBuilder.DropTable(
                name: "Ledgers");

            migrationBuilder.DropTable(
                name: "AreaOffices");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "tblLogIn");

            migrationBuilder.DropTable(
                name: "LedgerSubGroups");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "LedgerGroups");
        }
    }
}
