using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DNDWebApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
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
                    EvasionRate = table.Column<double>(type: "float", nullable: false),
                    IsDualScaled = table.Column<bool>(type: "bit", nullable: false),
                    IsStrMult = table.Column<bool>(type: "bit", nullable: false),
                    IsDexMult = table.Column<bool>(type: "bit", nullable: false),
                    IsIntMult = table.Column<bool>(type: "bit", nullable: false),
                    IsConMult = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Armor", x => x.Id);
                });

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

            migrationBuilder.CreateTable(
                name: "Enemy",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CombatPower = table.Column<double>(type: "float", nullable: false),
                    AttackPower = table.Column<double>(type: "float", nullable: false),
                    AttackSpeed = table.Column<double>(type: "float", nullable: false),
                    CombatHp = table.Column<double>(type: "float", nullable: false),
                    Defense = table.Column<double>(type: "float", nullable: false),
                    EvasionRate = table.Column<double>(type: "float", nullable: false),
                    CritRate = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enemy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Inventory",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SlotNumber = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsWeapon = table.Column<bool>(type: "bit", nullable: false),
                    IsArmor = table.Column<bool>(type: "bit", nullable: false),
                    IsConsumable = table.Column<bool>(type: "bit", nullable: false),
                    IsRandomItem = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventory", x => new { x.UserId, x.SlotNumber });
                    table.CheckConstraint("CK_Inventories_SlotNumber_Range", "[SlotNumber] >= 1 AND [SlotNumber] <= 8");
                });

            migrationBuilder.CreateTable(
                name: "Player",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxHp = table.Column<int>(type: "int", nullable: false),
                    CurrentHp = table.Column<int>(type: "int", nullable: false),
                    Gold = table.Column<int>(type: "int", nullable: false),
                    Str = table.Column<int>(type: "int", nullable: false),
                    Dex = table.Column<int>(type: "int", nullable: false),
                    Int = table.Column<int>(type: "int", nullable: false),
                    Con = table.Column<int>(type: "int", nullable: false),
                    CombatPower = table.Column<double>(type: "float", nullable: false),
                    AttackPower = table.Column<double>(type: "float", nullable: false),
                    AttackSpeed = table.Column<double>(type: "float", nullable: false),
                    CombatHp = table.Column<double>(type: "float", nullable: false),
                    Defense = table.Column<double>(type: "float", nullable: false),
                    EvasionRate = table.Column<double>(type: "float", nullable: false),
                    CritRate = table.Column<double>(type: "float", nullable: false),
                    EquippedWeaponId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EquippedArmorId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Player", x => x.UserId);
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
                    AddCritRate = table.Column<double>(type: "float", nullable: false),
                    IsDualScaled = table.Column<bool>(type: "bit", nullable: false),
                    IsStrMult = table.Column<bool>(type: "bit", nullable: false),
                    IsDexMult = table.Column<bool>(type: "bit", nullable: false),
                    IsIntMult = table.Column<bool>(type: "bit", nullable: false),
                    IsConMult = table.Column<bool>(type: "bit", nullable: false)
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
                name: "Consumable");

            migrationBuilder.DropTable(
                name: "Enemy");

            migrationBuilder.DropTable(
                name: "Inventory");

            migrationBuilder.DropTable(
                name: "Player");

            migrationBuilder.DropTable(
                name: "Weapon");
        }
    }
}
