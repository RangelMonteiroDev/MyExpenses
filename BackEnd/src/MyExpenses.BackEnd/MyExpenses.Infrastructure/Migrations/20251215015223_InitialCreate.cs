using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyExpenses.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    CategoriaID = table.Column<Guid>(type: "uuid", nullable: false),
                    Descricao_Value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Finalidade_Value = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.CategoriaID);
                });

            migrationBuilder.CreateTable(
                name: "pessoas",
                columns: table => new
                {
                    PessoaID = table.Column<Guid>(type: "uuid", nullable: false),
                    Name_Value = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Idade_Value = table.Column<int>(type: "integer", maxLength: 3, nullable: false),
                    Classe_Etaria = table.Column<string>(type: "text", nullable: false),
                    Adulto = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pessoas", x => x.PessoaID);
                });

            migrationBuilder.CreateTable(
                name: "transacoes",
                columns: table => new
                {
                    TransactionID = table.Column<Guid>(type: "uuid", nullable: false),
                    Descricao_Value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Valor_Value = table.Column<decimal>(type: "numeric", maxLength: 9999999, nullable: false),
                    Tipo_value = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CategoriaID = table.Column<Guid>(type: "uuid", nullable: false),
                    PessoaID = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transacoes", x => x.TransactionID);
                    table.ForeignKey(
                        name: "FK_transacoes_categorias_CategoriaID",
                        column: x => x.CategoriaID,
                        principalTable: "categorias",
                        principalColumn: "CategoriaID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_transacoes_pessoas_PessoaID",
                        column: x => x.PessoaID,
                        principalTable: "pessoas",
                        principalColumn: "PessoaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_transacoes_CategoriaID",
                table: "transacoes",
                column: "CategoriaID");

            migrationBuilder.CreateIndex(
                name: "IX_transacoes_PessoaID",
                table: "transacoes",
                column: "PessoaID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "transacoes");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "pessoas");
        }
    }
}
