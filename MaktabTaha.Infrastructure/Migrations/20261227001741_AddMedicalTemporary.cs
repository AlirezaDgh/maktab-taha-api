using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMedicalTemporary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MedicalPensionPay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicalPensionId = table.Column<int>(type: "int", nullable: false),
                    PayDate = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    MonthlyMoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Stage = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalPensionPay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalPensionPay_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedicalPensionPay_MedicalPension_MedicalPensionId",
                        column: x => x.MedicalPensionId,
                        principalTable: "MedicalPension",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MedicalTemporary",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TasvibId = table.Column<int>(type: "int", nullable: true),
                    OnvaniPageId = table.Column<int>(type: "int", nullable: true),
                    ApproveDate = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    MoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PatientNationalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CostType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MedicalTemporaryStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotActiveReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MedicalTemporaryPayStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BankCheck = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    PeygiriNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PayDate = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    PayDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PayerId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalTemporary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalTemporary_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedicalTemporary_OnvaniPage_OnvaniPageId",
                        column: x => x.OnvaniPageId,
                        principalTable: "OnvaniPage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MedicalTemporary_Tasvib_TasvibId",
                        column: x => x.TasvibId,
                        principalTable: "Tasvib",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MedicalTemporary_Users_PayerId",
                        column: x => x.PayerId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalPensionPay_CaseNumber",
                table: "MedicalPensionPay",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalPensionPay_MedicalPensionId",
                table: "MedicalPensionPay",
                column: "MedicalPensionId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTemporary_CaseNumber",
                table: "MedicalTemporary",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTemporary_OnvaniPageId",
                table: "MedicalTemporary",
                column: "OnvaniPageId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTemporary_PayerId",
                table: "MedicalTemporary",
                column: "PayerId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTemporary_TasvibId",
                table: "MedicalTemporary",
                column: "TasvibId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedicalPensionPay");

            migrationBuilder.DropTable(
                name: "MedicalTemporary");
        }
    }
}
