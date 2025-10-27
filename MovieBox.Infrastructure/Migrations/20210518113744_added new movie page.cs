using Microsoft.EntityFrameworkCore.Migrations;

namespace MovieBox.Infrastructure.Migrations
{
    public partial class addednewmoviepage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Production",
                table: "MovieDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReleaseDate",
                table: "MovieDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Production",
                table: "MovieDetails");

            migrationBuilder.DropColumn(
                name: "ReleaseDate",
                table: "MovieDetails");
        }
    }
}
