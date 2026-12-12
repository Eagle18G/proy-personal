using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaContable_app.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cuenta",
                columns: table => new
                {
                    id_cuenta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo_cuenta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    nombre_cuenta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tipo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tipoMovimiento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nivel = table.Column<int>(type: "int", nullable: true),
                    id_cuenta_padre = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cuenta", x => x.id_cuenta);
                });

            migrationBuilder.CreateTable(
                name: "Gestion",
                columns: table => new
                {
                    id_gestion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    anio = table.Column<int>(type: "int", nullable: true),
                    fecha_inicio = table.Column<DateTime>(type: "datetime2", nullable: true),
                    fecha_cierre = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cerrado = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gestion", x => x.id_gestion);
                });

            migrationBuilder.CreateTable(
                name: "LibroDiario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AsientoId = table.Column<int>(type: "int", nullable: false),
                    Cuenta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Debe = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Haber = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LibroDiario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LibroMayor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CuentaId = table.Column<int>(type: "int", nullable: false),
                    CuentaNombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SaldoAnterior = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalDebe = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalHaber = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SaldoActual = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LibroMayor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    id_usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    clave = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.id_usuario);
                });

            migrationBuilder.CreateTable(
                name: "Periodo",
                columns: table => new
                {
                    id_periodo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fecha_inicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    fecha_cierre = table.Column<DateTime>(type: "datetime2", nullable: false),
                    cerrado = table.Column<bool>(type: "bit", nullable: true),
                    nombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    id_gestion = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Periodo", x => x.id_periodo);
                    table.ForeignKey(
                        name: "FK_Periodo_Gestion_id_gestion",
                        column: x => x.id_gestion,
                        principalTable: "Gestion",
                        principalColumn: "id_gestion",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "AsientoContable",
                columns: table => new
                {
                    id_asiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fecha = table.Column<DateTime>(type: "datetime2", nullable: true),
                    descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    estado_a = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TipoAsiento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    id_periodo = table.Column<int>(type: "int", nullable: true),
                    id_usuario = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsientoContable", x => x.id_asiento);
                    table.ForeignKey(
                        name: "FK_AsientoContable_Periodo_id_periodo",
                        column: x => x.id_periodo,
                        principalTable: "Periodo",
                        principalColumn: "id_periodo",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AsientoContable_Usuario_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "Usuario",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "BalanceApertura",
                columns: table => new
                {
                    id_balance = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_periodo = table.Column<int>(type: "int", nullable: true),
                    id_cuenta = table.Column<int>(type: "int", nullable: true),
                    debe = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    haber = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BalanceApertura", x => x.id_balance);
                    table.ForeignKey(
                        name: "FK_BalanceApertura_Cuenta_id_cuenta",
                        column: x => x.id_cuenta,
                        principalTable: "Cuenta",
                        principalColumn: "id_cuenta");
                    table.ForeignKey(
                        name: "FK_BalanceApertura_Periodo_id_periodo",
                        column: x => x.id_periodo,
                        principalTable: "Periodo",
                        principalColumn: "id_periodo");
                });

            migrationBuilder.CreateTable(
                name: "DetalleAsiento",
                columns: table => new
                {
                    id_detalle = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    debe = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    haber = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    id_asiento = table.Column<int>(type: "int", nullable: true),
                    id_cuenta = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleAsiento", x => x.id_detalle);
                    table.ForeignKey(
                        name: "FK_DetalleAsiento_AsientoContable_id_asiento",
                        column: x => x.id_asiento,
                        principalTable: "AsientoContable",
                        principalColumn: "id_asiento",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetalleAsiento_Cuenta_id_cuenta",
                        column: x => x.id_cuenta,
                        principalTable: "Cuenta",
                        principalColumn: "id_cuenta",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsientoContable_id_periodo",
                table: "AsientoContable",
                column: "id_periodo");

            migrationBuilder.CreateIndex(
                name: "IX_AsientoContable_id_usuario",
                table: "AsientoContable",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_BalanceApertura_id_cuenta",
                table: "BalanceApertura",
                column: "id_cuenta");

            migrationBuilder.CreateIndex(
                name: "IX_BalanceApertura_id_periodo",
                table: "BalanceApertura",
                column: "id_periodo");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleAsiento_id_asiento",
                table: "DetalleAsiento",
                column: "id_asiento");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleAsiento_id_cuenta",
                table: "DetalleAsiento",
                column: "id_cuenta");

            migrationBuilder.CreateIndex(
                name: "IX_Periodo_id_gestion",
                table: "Periodo",
                column: "id_gestion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BalanceApertura");

            migrationBuilder.DropTable(
                name: "DetalleAsiento");

            migrationBuilder.DropTable(
                name: "LibroDiario");

            migrationBuilder.DropTable(
                name: "LibroMayor");

            migrationBuilder.DropTable(
                name: "AsientoContable");

            migrationBuilder.DropTable(
                name: "Cuenta");

            migrationBuilder.DropTable(
                name: "Periodo");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Gestion");
        }
    }
}
