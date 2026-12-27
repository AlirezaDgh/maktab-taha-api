using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMedicalCostTypestoCaseDonorHelpsTasvibandOnvani : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MedicalCostTypesId",
                table: "CaseDonorHelpsTasvib",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MedicalCostTypesId",
                table: "CaseDonorHelpsOnvani",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsTasvib_MedicalCostTypesId",
                table: "CaseDonorHelpsTasvib",
                column: "MedicalCostTypesId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsOnvani_MedicalCostTypesId",
                table: "CaseDonorHelpsOnvani",
                column: "MedicalCostTypesId");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseDonorHelpsOnvani_MedicalCostTypes_MedicalCostTypesId",
                table: "CaseDonorHelpsOnvani",
                column: "MedicalCostTypesId",
                principalTable: "MedicalCostTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CaseDonorHelpsTasvib_MedicalCostTypes_MedicalCostTypesId",
                table: "CaseDonorHelpsTasvib",
                column: "MedicalCostTypesId",
                principalTable: "MedicalCostTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseDonorHelpsOnvani_MedicalCostTypes_MedicalCostTypesId",
                table: "CaseDonorHelpsOnvani");

            migrationBuilder.DropForeignKey(
                name: "FK_CaseDonorHelpsTasvib_MedicalCostTypes_MedicalCostTypesId",
                table: "CaseDonorHelpsTasvib");

            migrationBuilder.DropIndex(
                name: "IX_CaseDonorHelpsTasvib_MedicalCostTypesId",
                table: "CaseDonorHelpsTasvib");

            migrationBuilder.DropIndex(
                name: "IX_CaseDonorHelpsOnvani_MedicalCostTypesId",
                table: "CaseDonorHelpsOnvani");

            migrationBuilder.DropColumn(
                name: "MedicalCostTypesId",
                table: "CaseDonorHelpsTasvib");

            migrationBuilder.DropColumn(
                name: "MedicalCostTypesId",
                table: "CaseDonorHelpsOnvani");
        }
    }
}
