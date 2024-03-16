using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.SqLite.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WoordCombinaties",
                columns: table => new
                {
                    Nederlands = table.Column<string>(type: "TEXT", nullable: false),
                    Frans = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WoordCombinaties", x => x.Nederlands);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WoordCombinaties");
        }
    }
}
