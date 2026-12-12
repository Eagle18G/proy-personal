using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaContable_app.Migrations
{
    /// <inheritdoc />
    public partial class AddUsernameToUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "username",
                table: "Usuario",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "nombre_cuenta",
                table: "Cuenta",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "codigo_cuenta",
                table: "Cuenta",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Cuenta_id_cuenta_padre",
                table: "Cuenta",
                column: "id_cuenta_padre");

            migrationBuilder.AddForeignKey(
                name: "FK_Cuenta_Cuenta_id_cuenta_padre",
                table: "Cuenta",
                column: "id_cuenta_padre",
                principalTable: "Cuenta",
                principalColumn: "id_cuenta");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cuenta_Cuenta_id_cuenta_padre",
                table: "Cuenta");

            migrationBuilder.DropIndex(
                name: "IX_Cuenta_id_cuenta_padre",
                table: "Cuenta");

            migrationBuilder.DropColumn(
                name: "username",
                table: "Usuario");

            migrationBuilder.AlterColumn<string>(
                name: "nombre_cuenta",
                table: "Cuenta",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "codigo_cuenta",
                table: "Cuenta",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
