using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestForm.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MasterCourses",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterCourses", x => x.CourseId);
                });

            migrationBuilder.CreateTable(
                name: "MasterStates",
                columns: table => new
                {
                    StateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterStates", x => x.StateId);
                });

            migrationBuilder.CreateTable(
                name: "MasterBranches",
                columns: table => new
                {
                    BranchId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BranchName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterBranches", x => x.BranchId);
                    table.ForeignKey(
                        name: "FK_MasterBranches_MasterCourses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "MasterCourses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MasterDistricts",
                columns: table => new
                {
                    DistrictId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DistrictName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDistricts", x => x.DistrictId);
                    table.ForeignKey(
                        name: "FK_MasterDistricts_MasterStates_StateId",
                        column: x => x.StateId,
                        principalTable: "MasterStates",
                        principalColumn: "StateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentDetails",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DOB = table.Column<DateOnly>(type: "date", nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    Pin = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    BranchId = table.Column<int>(type: "int", nullable: false),
                    TenthMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TwelfthMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GraduationMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PassportPhoto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DocumentPath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AadhaarPath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentDetails", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_StudentDetails_MasterBranches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "MasterBranches",
                        principalColumn: "BranchId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentDetails_MasterCourses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "MasterCourses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentDetails_MasterDistricts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "MasterDistricts",
                        principalColumn: "DistrictId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentDetails_MasterStates_StateId",
                        column: x => x.StateId,
                        principalTable: "MasterStates",
                        principalColumn: "StateId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MasterBranches_CourseId",
                table: "MasterBranches",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDistricts_StateId",
                table: "MasterDistricts",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentDetails_BranchId",
                table: "StudentDetails",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentDetails_CourseId",
                table: "StudentDetails",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentDetails_DistrictId",
                table: "StudentDetails",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentDetails_StateId",
                table: "StudentDetails",
                column: "StateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentDetails");

            migrationBuilder.DropTable(
                name: "MasterBranches");

            migrationBuilder.DropTable(
                name: "MasterDistricts");

            migrationBuilder.DropTable(
                name: "MasterCourses");

            migrationBuilder.DropTable(
                name: "MasterStates");
        }
    }
}
