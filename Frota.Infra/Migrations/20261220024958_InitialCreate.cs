using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Frota.Infra.Migrations;

/// <inheritdoc />
public partial class _20261220024958_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Login = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                SenhaHash = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Perfil = table.Column<string>(type: "NVARCHAR(30)", maxLength: 30, nullable: false),
                Ativo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.Id);
                table.UniqueConstraint("AK_Usuarios_Id_Perfil", x => new { x.Id, x.Perfil });
            });

        migrationBuilder.CreateTable(
            name: "Veiculos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Modelo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Ano = table.Column<int>(type: "int", nullable: false),
                Placa = table.Column<string>(type: "NVARCHAR(10)", maxLength: 10, nullable: false),
                CapacidadeCarga = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                QuilometragemAtual = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                QuilometragemUltimaManutencao = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                AnoIpva = table.Column<int>(type: "int", nullable: false),
                Estado = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Veiculos", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Motoristas",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                Cpf = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                NumeroCnh = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                CategoriaCnh = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                ValidadeCnh = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Motoristas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Motoristas_Usuarios_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Abastecimentos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IdVeiculo = table.Column<int>(type: "int", nullable: false),
                IdMotorista = table.Column<int>(type: "int", nullable: false),
                DataHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                QuantidadeLitros = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                ValorTotal = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                OdometroKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Abastecimentos", x => x.Id);
                table.CheckConstraint("CK_Abastecimentos_Litros_Positivo", "QuantidadeLitros > 0");
                table.CheckConstraint("CK_Abastecimentos_Odometro_Positivo", "OdometroKm >= 0");
                table.CheckConstraint("CK_Abastecimentos_Valor_Positivo", "ValorTotal > 0");
                table.ForeignKey(
                    name: "FK_Abastecimentos_Motoristas_IdMotorista",
                    column: x => x.IdMotorista,
                    principalTable: "Motoristas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Abastecimentos_Veiculos_IdVeiculo",
                    column: x => x.IdVeiculo,
                    principalTable: "Veiculos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Viagens",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IdVeiculo = table.Column<int>(type: "int", nullable: false),
                IdMotorista = table.Column<int>(type: "int", nullable: false),
                IdOperadorEntrada = table.Column<int>(type: "int", nullable: true),
                IdOperadorSaida = table.Column<int>(type: "int", nullable: false),
                KmInicial = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                KmFinal = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                HorarioRetorno = table.Column<DateTime>(type: "datetime2", nullable: true),
                HorarioSaida = table.Column<DateTime>(type: "datetime2", nullable: false),
                Resultado = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Viagens", x => x.Id);
                table.CheckConstraint("CK_Viagem_KmFinal_KmInicial", "KmFinal IS NULL OR KmFinal >= KmInicial");
                table.ForeignKey(
                    name: "FK_Viagens_Motorista",
                    column: x => x.IdMotorista,
                    principalTable: "Motoristas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Viagens_OperadorEntrada",
                    column: x => x.IdOperadorEntrada,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Viagens_OperadorSaida",
                    column: x => x.IdOperadorSaida,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Viagens_Veiculo",
                    column: x => x.IdVeiculo,
                    principalTable: "Veiculos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AbastecimentosEstornos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IdAbastecimento = table.Column<int>(type: "int", nullable: false),
                IdGestor = table.Column<int>(type: "int", nullable: false),
                DataHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                Justificativa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                PerfilGestor = table.Column<string>(type: "NVARCHAR(30)", maxLength: 30, nullable: false, computedColumnSql: "CAST(N'Gestor' AS NVARCHAR(30))", stored: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbastecimentosEstornos", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbastecimentosEstornos_Abastecimento",
                    column: x => x.IdAbastecimento,
                    principalTable: "Abastecimentos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_AbastecimentosEstornos_Usuarios_Gestor",
                    columns: x => new { x.IdGestor, x.PerfilGestor },
                    principalTable: "Usuarios",
                    principalColumns: new[] { "Id", "Perfil" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Ocorrencias",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IdViagem = table.Column<int>(type: "int", nullable: false),
                Descricao = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                DataHora = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ocorrencias", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ocorrencias_Viagens_IdViagem",
                    column: x => x.IdViagem,
                    principalTable: "Viagens",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ViagensEstornos",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                IdViagem = table.Column<int>(type: "int", nullable: false),
                IdGestor = table.Column<int>(type: "int", nullable: false),
                DataHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                Justificativa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                PerfilGestor = table.Column<string>(type: "NVARCHAR(30)", maxLength: 30, nullable: false, computedColumnSql: "CAST(N'Gestor' AS NVARCHAR(30))", stored: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ViagensEstornos", x => x.Id);
                table.ForeignKey(
                    name: "FK_ViagemEstorno_Usuario_Gestor",
                    columns: x => new { x.IdGestor, x.PerfilGestor },
                    principalTable: "Usuarios",
                    principalColumns: new[] { "Id", "Perfil" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ViagensEstornos_Viagem",
                    column: x => x.IdViagem,
                    principalTable: "Viagens",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Abastecimentos_IdMotorista",
            table: "Abastecimentos",
            column: "IdMotorista");

        migrationBuilder.CreateIndex(
            name: "IX_Abastecimentos_IdVeiculo_DataHora",
            table: "Abastecimentos",
            columns: new[] { "IdVeiculo", "DataHora" },
            unique: true)
            .Annotation("SqlServer:Include", new[] { "QuantidadeLitros", "OdometroKm" });

        migrationBuilder.CreateIndex(
            name: "IX_AbastecimentosEstornos_IdAbastecimento",
            table: "AbastecimentosEstornos",
            column: "IdAbastecimento",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AbastecimentosEstornos_IdGestor_PerfilGestor",
            table: "AbastecimentosEstornos",
            columns: new[] { "IdGestor", "PerfilGestor" });

        migrationBuilder.CreateIndex(
            name: "IX_Motoristas_Cpf",
            table: "Motoristas",
            column: "Cpf",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Motoristas_NumeroCnh",
            table: "Motoristas",
            column: "NumeroCnh",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Motoristas_UsuarioId",
            table: "Motoristas",
            column: "UsuarioId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Motoristas_ValidadeCnh",
            table: "Motoristas",
            column: "ValidadeCnh");

        migrationBuilder.CreateIndex(
            name: "IX_Ocorrencias_IdViagem",
            table: "Ocorrencias",
            column: "IdViagem");

        migrationBuilder.CreateIndex(
            name: "IX_Usuarios_Login",
            table: "Usuarios",
            column: "Login",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Veiculos_Placa",
            table: "Veiculos",
            column: "Placa",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Viagens_IdMotorista",
            table: "Viagens",
            column: "IdMotorista");

        migrationBuilder.CreateIndex(
            name: "IX_Viagens_IdOperadorEntrada",
            table: "Viagens",
            column: "IdOperadorEntrada");

        migrationBuilder.CreateIndex(
            name: "IX_Viagens_IdOperadorSaida",
            table: "Viagens",
            column: "IdOperadorSaida");

        migrationBuilder.CreateIndex(
            name: "IX_Viagens_IdVeiculo",
            table: "Viagens",
            column: "IdVeiculo");

        migrationBuilder.CreateIndex(
            name: "IX_ViagensEstornos_IdGestor_PerfilGestor",
            table: "ViagensEstornos",
            columns: new[] { "IdGestor", "PerfilGestor" });

        migrationBuilder.CreateIndex(
            name: "IX_ViagensEstornos_IdViagem",
            table: "ViagensEstornos",
            column: "IdViagem",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AbastecimentosEstornos");

        migrationBuilder.DropTable(
            name: "Ocorrencias");

        migrationBuilder.DropTable(
            name: "ViagensEstornos");

        migrationBuilder.DropTable(
            name: "Abastecimentos");

        migrationBuilder.DropTable(
            name: "Viagens");

        migrationBuilder.DropTable(
            name: "Motoristas");

        migrationBuilder.DropTable(
            name: "Veiculos");

        migrationBuilder.DropTable(
            name: "Usuarios");
    }
}
