using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PizzeriaAdmin.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPizzaSize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SIZE",
                table: "PIZZAS",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SIZE",
                table: "PIZZAS");
        }
    }
}
