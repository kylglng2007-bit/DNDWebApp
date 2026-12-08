using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DNDWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddedEquipmentMultipliers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConMult",
                table: "Weapon");

            migrationBuilder.DropColumn(
                name: "DexMult",
                table: "Weapon");

            migrationBuilder.DropColumn(
                name: "IntMult",
                table: "Weapon");

            migrationBuilder.DropColumn(
                name: "StrMult",
                table: "Weapon");

            migrationBuilder.DropColumn(
                name: "ConMult",
                table: "Armor");

            migrationBuilder.DropColumn(
                name: "DexMult",
                table: "Armor");

            migrationBuilder.DropColumn(
                name: "IntMult",
                table: "Armor");

            migrationBuilder.DropColumn(
                name: "StrMult",
                table: "Armor");

            migrationBuilder.AddColumn<bool>(
                name: "IsConMult",
                table: "Weapon",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDexMult",
                table: "Weapon",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDualScaled",
                table: "Weapon",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsIntMult",
                table: "Weapon",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStrMult",
                table: "Weapon",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsConMult",
                table: "Armor",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDexMult",
                table: "Armor",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDualScaled",
                table: "Armor",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsIntMult",
                table: "Armor",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStrMult",
                table: "Armor",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsConMult",
                table: "Weapon");

            migrationBuilder.DropColumn(
                name: "IsDexMult",
                table: "Weapon");

            migrationBuilder.DropColumn(
                name: "IsDualScaled",
                table: "Weapon");

            migrationBuilder.DropColumn(
                name: "IsIntMult",
                table: "Weapon");

            migrationBuilder.DropColumn(
                name: "IsStrMult",
                table: "Weapon");

            migrationBuilder.DropColumn(
                name: "IsConMult",
                table: "Armor");

            migrationBuilder.DropColumn(
                name: "IsDexMult",
                table: "Armor");

            migrationBuilder.DropColumn(
                name: "IsDualScaled",
                table: "Armor");

            migrationBuilder.DropColumn(
                name: "IsIntMult",
                table: "Armor");

            migrationBuilder.DropColumn(
                name: "IsStrMult",
                table: "Armor");

            migrationBuilder.AddColumn<double>(
                name: "ConMult",
                table: "Weapon",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DexMult",
                table: "Weapon",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "IntMult",
                table: "Weapon",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "StrMult",
                table: "Weapon",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ConMult",
                table: "Armor",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DexMult",
                table: "Armor",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "IntMult",
                table: "Armor",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "StrMult",
                table: "Armor",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}