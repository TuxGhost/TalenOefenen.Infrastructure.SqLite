using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.SqLite.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WoordCombinatie",
                columns: table => new
                {
                    Id = table.Column<uint>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nederlands = table.Column<string>(type: "TEXT", nullable: false),
                    Frans = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WoordCombinatie", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WoordCombinatie_Nederlands",
                table: "WoordCombinatie",
                column: "Nederlands");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WoordCombinatie");
        }
    }
}
