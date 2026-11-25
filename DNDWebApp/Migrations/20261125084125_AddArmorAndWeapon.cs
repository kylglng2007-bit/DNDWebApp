using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DNDWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddArmorAndWeapon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Armor",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseHpAdd = table.Column<double>(type: "float", nullable: false),
                    BaseDef = table.Column<double>(type: "float", nullable: false),
                    StrMult = table.Column<double>(type: "float", nullable: false),
                    DexMult = table.Column<double>(type: "float", nullable: false),
                    IntMult = table.Column<double>(type: "float", nullable: false),
                    ConMult = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Armor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Weapon",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseAtkDmg = table.Column<double>(type: "float", nullable: false),
                    BaseAtkSpd = table.Column<double>(type: "float", nullable: false),
                    StrMult = table.Column<double>(type: "float", nullable: false),
                    DexMult = table.Column<double>(type: "float", nullable: false),
                    IntMult = table.Column<double>(type: "float", nullable: false),
                    ConMult = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Weapon", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Armor");

            migrationBuilder.DropTable(
                name: "Weapon");
        }
    }
}
