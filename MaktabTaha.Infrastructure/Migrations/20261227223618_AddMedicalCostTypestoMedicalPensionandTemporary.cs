using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMedicalCostTypestoMedicalPensionandTemporary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostType",
                table: "MedicalTemporary");

            migrationBuilder.AddColumn<int>(
                name: "MedicalCostTypesId",
                table: "MedicalTemporary",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MedicalCostTypesId",
                table: "MedicalPension",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalTemporary_MedicalCostTypesId",
                table: "MedicalTemporary",
                column: "MedicalCostTypesId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalPension_MedicalCostTypesId",
                table: "MedicalPension",
                column: "MedicalCostTypesId");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalPension_MedicalCostTypes_MedicalCostTypesId",
                table: "MedicalPension",
                column: "MedicalCostTypesId",
                principalTable: "MedicalCostTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalTemporary_MedicalCostTypes_MedicalCostTypesId",
                table: "MedicalTemporary",
                column: "MedicalCostTypesId",
                principalTable: "MedicalCostTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalPension_MedicalCostTypes_MedicalCostTypesId",
                table: "MedicalPension");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalTemporary_MedicalCostTypes_MedicalCostTypesId",
                table: "MedicalTemporary");

            migrationBuilder.DropIndex(
                name: "IX_MedicalTemporary_MedicalCostTypesId",
                table: "MedicalTemporary");

            migrationBuilder.DropIndex(
                name: "IX_MedicalPension_MedicalCostTypesId",
                table: "MedicalPension");

            migrationBuilder.DropColumn(
                name: "MedicalCostTypesId",
                table: "MedicalTemporary");

            migrationBuilder.DropColumn(
                name: "MedicalCostTypesId",
                table: "MedicalPension");

            migrationBuilder.AddColumn<string>(
                name: "CostType",
                table: "MedicalTemporary",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
