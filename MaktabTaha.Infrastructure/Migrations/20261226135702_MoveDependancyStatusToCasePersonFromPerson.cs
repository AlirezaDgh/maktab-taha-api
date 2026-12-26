using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MoveDependancyStatusToCasePersonFromPerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Person_DependancyStatus_DependancyStatusId",
                table: "Person");

            migrationBuilder.DropIndex(
                name: "IX_Person_DependancyStatusId",
                table: "Person");

            migrationBuilder.DropColumn(
                name: "DependancyStatusId",
                table: "Person");

            migrationBuilder.RenameColumn(
                name: "IsDependent",
                table: "CasePerson",
                newName: "DependancyStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_CasePerson_DependancyStatusId",
                table: "CasePerson",
                column: "DependancyStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_CasePerson_DependancyStatus_DependancyStatusId",
                table: "CasePerson",
                column: "DependancyStatusId",
                principalTable: "DependancyStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CasePerson_DependancyStatus_DependancyStatusId",
                table: "CasePerson");

            migrationBuilder.DropIndex(
                name: "IX_CasePerson_DependancyStatusId",
                table: "CasePerson");

            migrationBuilder.RenameColumn(
                name: "DependancyStatusId",
                table: "CasePerson",
                newName: "IsDependent");

            migrationBuilder.AddColumn<int>(
                name: "DependancyStatusId",
                table: "Person",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Person_DependancyStatusId",
                table: "Person",
                column: "DependancyStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Person_DependancyStatus_DependancyStatusId",
                table: "Person",
                column: "DependancyStatusId",
                principalTable: "DependancyStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
