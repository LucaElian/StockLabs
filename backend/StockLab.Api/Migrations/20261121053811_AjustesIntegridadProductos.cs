using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockLab.Api.Migrations
{
    /// <inheritdoc />
    public partial class AjustesIntegridadProductos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Precio",
                table: "productos",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)",
                oldPrecision: 12,
                oldScale: 2);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Productos_Nombre",
                table: "productos",
                sql: "length(btrim(\"Nombre\")) > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Productos_Nombre",
                table: "productos");

            migrationBuilder.AlterColumn<decimal>(
                name: "Precio",
                table: "productos",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)",
                oldPrecision: 12,
                oldScale: 2,
                oldDefaultValue: 0m);
        }
    }
}
