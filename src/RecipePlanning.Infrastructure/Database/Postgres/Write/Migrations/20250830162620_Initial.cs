using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipePlanning.Infrastructure.Database.Postgres.Write.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Medications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Dose = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DosageForm = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FullName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CardNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Privileges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PrivilegeType = table.Column<string>(type: "text", nullable: false),
                    CategoryCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Privileges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientMedicationNeeds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    MedicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    DailyNeed = table.Column<decimal>(type: "numeric", nullable: false),
                    NeedType = table.Column<string>(type: "text", nullable: false),
                    DaysInterval = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientMedicationNeeds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientMedicationNeeds_Medications_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "Medications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientMedicationNeeds_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Prescriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PrescriptionNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PrescriptionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExpirationPeriod = table.Column<int>(type: "integer", nullable: true),
                    IsRealised = table.Column<bool>(type: "boolean", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsRevoked = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    PackCount = table.Column<decimal>(type: "numeric", nullable: true),
                    PackNumber = table.Column<int>(type: "integer", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    MedicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    PrivilegeId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Medications_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "Medications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Privileges_PrivilegeId",
                        column: x => x.PrivilegeId,
                        principalTable: "Privileges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CoveragePeriods",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    MedicationId = table.Column<Guid>(type: "uuid", nullable: false),
                    PrescriptionId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CoverageDays = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoveragePeriods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoveragePeriods_Medications_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "Medications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CoveragePeriods_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CoveragePeriods_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CoveragePeriods_EndDate",
                table: "CoveragePeriods",
                column: "EndDate");

            migrationBuilder.CreateIndex(
                name: "IX_CoveragePeriods_MedicationId",
                table: "CoveragePeriods",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_CoveragePeriods_PatientId",
                table: "CoveragePeriods",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_CoveragePeriods_PatientId_MedicationId",
                table: "CoveragePeriods",
                columns: new[] { "PatientId", "MedicationId" });

            migrationBuilder.CreateIndex(
                name: "IX_CoveragePeriods_PrescriptionId",
                table: "CoveragePeriods",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_CoveragePeriods_StartDate",
                table: "CoveragePeriods",
                column: "StartDate");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_FullName",
                table: "Doctors",
                column: "FullName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Medications_Name",
                table: "Medications",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Medications_Name_Dose",
                table: "Medications",
                columns: new[] { "Name", "Dose" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicationNeeds_MedicationId",
                table: "PatientMedicationNeeds",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicationNeeds_PatientId",
                table: "PatientMedicationNeeds",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientMedicationNeeds_PatientId_MedicationId",
                table: "PatientMedicationNeeds",
                columns: new[] { "PatientId", "MedicationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_CardNumber",
                table: "Patients",
                column: "CardNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_FullName",
                table: "Patients",
                column: "FullName");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_DoctorId",
                table: "Prescriptions",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_IsDeleted",
                table: "Prescriptions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_IsRealised",
                table: "Prescriptions",
                column: "IsRealised");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_IsRevoked",
                table: "Prescriptions",
                column: "IsRevoked");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_MedicationId",
                table: "Prescriptions",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PatientId",
                table: "Prescriptions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PrescriptionNumber",
                table: "Prescriptions",
                column: "PrescriptionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PrivilegeId",
                table: "Prescriptions",
                column: "PrivilegeId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_ReleaseDate",
                table: "Prescriptions",
                column: "ReleaseDate");

            migrationBuilder.CreateIndex(
                name: "IX_Privileges_CategoryCode",
                table: "Privileges",
                column: "CategoryCode");

            migrationBuilder.CreateIndex(
                name: "IX_Privileges_PrivilegeType",
                table: "Privileges",
                column: "PrivilegeType");

            migrationBuilder.CreateIndex(
                name: "IX_Privileges_PrivilegeType_CategoryCode",
                table: "Privileges",
                columns: new[] { "PrivilegeType", "CategoryCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoveragePeriods");

            migrationBuilder.DropTable(
                name: "PatientMedicationNeeds");

            migrationBuilder.DropTable(
                name: "Prescriptions");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Medications");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Privileges");
        }
    }
}
