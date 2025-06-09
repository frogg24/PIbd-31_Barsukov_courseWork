using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Database.Migrations
{
    /// <inheritdoc />
    public partial class updRoom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AlarmSystem",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CentralizedPipelines",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ElectricalProtectionSystem",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "EquipmentArea",
                table: "Rooms",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "EquipmentVolume",
                table: "Rooms",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FireExtinguishingSystem",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstAidKit",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeatingSystem",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Illuminance",
                table: "Rooms",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LightingType",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MaximumLoad",
                table: "Rooms",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfWorkstations",
                table: "Rooms",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProtectiveEquipment",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SewageSystem",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TemperatureAndHumidity",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TotalArea",
                table: "Rooms",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TotalVolume",
                table: "Rooms",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VentilationSystem",
                table: "Rooms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WaterSupplySystem",
                table: "Rooms",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AlarmSystem",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "CentralizedPipelines",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "ElectricalProtectionSystem",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "EquipmentArea",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "EquipmentVolume",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "FireExtinguishingSystem",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "FirstAidKit",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "HeatingSystem",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "Illuminance",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "LightingType",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "MaximumLoad",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "NumberOfWorkstations",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "ProtectiveEquipment",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "SewageSystem",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "TemperatureAndHumidity",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "TotalArea",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "TotalVolume",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "VentilationSystem",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "WaterSupplySystem",
                table: "Rooms");
        }
    }
}
