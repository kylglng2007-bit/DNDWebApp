using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DNDWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddConsumables2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Consumable",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StrBuff = table.Column<int>(type: "int", nullable: false),
                    DexBuff = table.Column<int>(type: "int", nullable: false),
                    ConBuff = table.Column<int>(type: "int", nullable: false),
                    IntBuff = table.Column<int>(type: "int", nullable: false),
                    HealAmount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consumable", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consumable");
        }
    }
}
