using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FornoDigitalInfrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarEntregasFidelidadeOfertasCupons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Chave_Idempotencia",
                table: "Vendas",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Codigo_Cupom",
                table: "Vendas",
                type: "TEXT",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "Desconto_Cupom",
                table: "Vendas",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "Desconto_Pontos",
                table: "Vendas",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "Pontos_Ganhos",
                table: "Vendas",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Pontos_Resgatados",
                table: "Vendas",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "Oferta_Id",
                table: "Itens_Venda",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "Preco_Original",
                table: "Itens_Venda",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Saldo_Pontos",
                table: "Clientes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Cupons",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Tipo = table.Column<int>(type: "INTEGER", nullable: false),
                    Valor = table.Column<long>(type: "INTEGER", nullable: false),
                    Valor_Minimo_Compra = table.Column<long>(type: "INTEGER", nullable: true),
                    Desconto_Maximo = table.Column<long>(type: "INTEGER", nullable: true),
                    Inicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Fim = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Limite_Utilizacoes = table.Column<int>(type: "INTEGER", nullable: true),
                    Limite_Por_Cliente = table.Column<int>(type: "INTEGER", nullable: true),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    Quantidade_Utilizada = table.Column<int>(type: "INTEGER", nullable: false),
                    Data_Criacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Data_Atualizacao = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Criado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true),
                    Atualizado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cupons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Entregadores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Telefone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    Data_Criacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Data_Atualizacao = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Criado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true),
                    Atualizado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entregadores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movimentacoes_Pontos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Cliente_Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Pontos = table.Column<int>(type: "INTEGER", nullable: false),
                    Tipo = table.Column<int>(type: "INTEGER", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Venda_Id = table.Column<Guid>(type: "TEXT", nullable: true),
                    Justificativa = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    Data_Criacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Criado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movimentacoes_Pontos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movimentacoes_Pontos_Vendas_Venda_Id",
                        column: x => x.Venda_Id,
                        principalTable: "Vendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ofertas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Titulo = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    Produto_Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Preco_Promocional = table.Column<long>(type: "INTEGER", nullable: false),
                    Inicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Fim = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Quantidade_Limite_Milesimos = table.Column<long>(type: "INTEGER", nullable: true),
                    Quantidade_Vendida_Milesimos = table.Column<long>(type: "INTEGER", nullable: false),
                    Limite_Por_Cliente_Milesimos = table.Column<long>(type: "INTEGER", nullable: true),
                    Cancelada = table.Column<bool>(type: "INTEGER", nullable: false),
                    Data_Cancelamento = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Data_Criacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Data_Atualizacao = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Criado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true),
                    Atualizado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ofertas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ofertas_Produtos_Produto_Id",
                        column: x => x.Produto_Id,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Utilizacoes_Cupom",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Cupom_Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Venda_Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Cliente_Id = table.Column<Guid>(type: "TEXT", nullable: true),
                    Valor_Desconto = table.Column<long>(type: "INTEGER", nullable: false),
                    Data_Criacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Criado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilizacoes_Cupom", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Utilizacoes_Cupom_Clientes_Cliente_Id",
                        column: x => x.Cliente_Id,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Utilizacoes_Cupom_Cupons_Cupom_Id",
                        column: x => x.Cupom_Id,
                        principalTable: "Cupons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Utilizacoes_Cupom_Vendas_Venda_Id",
                        column: x => x.Venda_Id,
                        principalTable: "Vendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Entregas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Venda_Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Entregador_Id = table.Column<Guid>(type: "TEXT", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Cep = table.Column<string>(type: "TEXT", maxLength: 8, nullable: true),
                    Rua = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Numero = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Complemento = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Bairro = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Bairro_Normalizado = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Cidade = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Referencia = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Telefone_Contato = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Observacoes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Data_Inicio = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Data_Conclusao = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Data_Cancelamento = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Motivo_Cancelamento = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    Data_Criacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Data_Atualizacao = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Criado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true),
                    Atualizado_Por_Funcionario_Id = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entregas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Entregas_Entregadores_Entregador_Id",
                        column: x => x.Entregador_Id,
                        principalTable: "Entregadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Entregas_Vendas_Venda_Id",
                        column: x => x.Venda_Id,
                        principalTable: "Vendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vendas_Chave_Idempotencia",
                table: "Vendas",
                column: "Chave_Idempotencia",
                unique: true,
                filter: "\"Chave_Idempotencia\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Itens_Venda_Oferta_Id",
                table: "Itens_Venda",
                column: "Oferta_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Cupons_Codigo",
                table: "Cupons",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cupons_Data_Criacao",
                table: "Cupons",
                column: "Data_Criacao");

            migrationBuilder.CreateIndex(
                name: "IX_Entregadores_Nome",
                table: "Entregadores",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Entregas_Bairro_Normalizado",
                table: "Entregas",
                column: "Bairro_Normalizado");

            migrationBuilder.CreateIndex(
                name: "IX_Entregas_Data_Criacao",
                table: "Entregas",
                column: "Data_Criacao");

            migrationBuilder.CreateIndex(
                name: "IX_Entregas_Entregador_Id",
                table: "Entregas",
                column: "Entregador_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Entregas_Status_Data_Criacao",
                table: "Entregas",
                columns: new[] { "Status", "Data_Criacao" });

            migrationBuilder.CreateIndex(
                name: "IX_Entregas_Venda_Id",
                table: "Entregas",
                column: "Venda_Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Movimentacoes_Pontos_Cliente_Id_Data_Criacao",
                table: "Movimentacoes_Pontos",
                columns: new[] { "Cliente_Id", "Data_Criacao" });

            migrationBuilder.CreateIndex(
                name: "IX_Movimentacoes_Pontos_Venda_Id_Tipo",
                table: "Movimentacoes_Pontos",
                columns: new[] { "Venda_Id", "Tipo" },
                unique: true,
                filter: "\"Venda_Id\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Ofertas_Inicio",
                table: "Ofertas",
                column: "Inicio");

            migrationBuilder.CreateIndex(
                name: "IX_Ofertas_Produto_Id_Inicio_Fim",
                table: "Ofertas",
                columns: new[] { "Produto_Id", "Inicio", "Fim" });

            migrationBuilder.CreateIndex(
                name: "IX_Utilizacoes_Cupom_Cliente_Id",
                table: "Utilizacoes_Cupom",
                column: "Cliente_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Utilizacoes_Cupom_Cupom_Id_Cliente_Id",
                table: "Utilizacoes_Cupom",
                columns: new[] { "Cupom_Id", "Cliente_Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Utilizacoes_Cupom_Venda_Id",
                table: "Utilizacoes_Cupom",
                column: "Venda_Id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Itens_Venda_Ofertas_Oferta_Id",
                table: "Itens_Venda",
                column: "Oferta_Id",
                principalTable: "Ofertas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Itens_Venda_Ofertas_Oferta_Id",
                table: "Itens_Venda");

            migrationBuilder.DropTable(
                name: "Entregas");

            migrationBuilder.DropTable(
                name: "Movimentacoes_Pontos");

            migrationBuilder.DropTable(
                name: "Ofertas");

            migrationBuilder.DropTable(
                name: "Utilizacoes_Cupom");

            migrationBuilder.DropTable(
                name: "Entregadores");

            migrationBuilder.DropTable(
                name: "Cupons");

            migrationBuilder.DropIndex(
                name: "IX_Vendas_Chave_Idempotencia",
                table: "Vendas");

            migrationBuilder.DropIndex(
                name: "IX_Itens_Venda_Oferta_Id",
                table: "Itens_Venda");

            migrationBuilder.DropColumn(
                name: "Chave_Idempotencia",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "Codigo_Cupom",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "Desconto_Cupom",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "Desconto_Pontos",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "Pontos_Ganhos",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "Pontos_Resgatados",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "Oferta_Id",
                table: "Itens_Venda");

            migrationBuilder.DropColumn(
                name: "Preco_Original",
                table: "Itens_Venda");

            migrationBuilder.DropColumn(
                name: "Saldo_Pontos",
                table: "Clientes");
        }
    }
}
