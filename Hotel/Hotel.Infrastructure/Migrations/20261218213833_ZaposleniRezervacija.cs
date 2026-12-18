using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hotel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ZaposleniRezervacija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ZaposleniId",
                table: "Rezervacije",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_ZaposleniId",
                table: "Rezervacije",
                column: "ZaposleniId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rezervacije_AspNetUsers_ZaposleniId",
                table: "Rezervacije",
                column: "ZaposleniId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rezervacije_AspNetUsers_ZaposleniId",
                table: "Rezervacije");

            migrationBuilder.DropIndex(
                name: "IX_Rezervacije_ZaposleniId",
                table: "Rezervacije");

            migrationBuilder.DropColumn(
                name: "ZaposleniId",
                table: "Rezervacije");
        }
    }
}
