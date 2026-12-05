using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DNDWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddCritRateToEnemies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CombatHealth",
                table: "Enemy",
                newName: "EvasionRate");

            migrationBuilder.AddColumn<double>(
                name: "CombatHp",
                table: "Enemy",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "CritRate",
                table: "Enemy",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "EvasionRate",
                table: "Armor",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CombatHp",
                table: "Enemy");

            migrationBuilder.DropColumn(
                name: "CritRate",
                table: "Enemy");

            migrationBuilder.DropColumn(
                name: "EvasionRate",
                table: "Armor");

            migrationBuilder.RenameColumn(
                name: "EvasionRate",
                table: "Enemy",
                newName: "CombatHealth");
        }
    }
}
