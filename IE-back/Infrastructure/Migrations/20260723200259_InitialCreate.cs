using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categorias_materiais",
                columns: table => new
                {
                    IdCategoria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeCategoria = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias_materiais", x => x.IdCategoria);
                });

            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    IdCliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeCompleto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TelefoneContato = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrigemContato = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.IdCliente);
                });

            migrationBuilder.CreateTable(
                name: "niveis_dificuldade",
                columns: table => new
                {
                    IdDificuldade = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoNivel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ValorProfissional = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ValorAjudante = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_niveis_dificuldade", x => x.IdDificuldade);
                });

            migrationBuilder.CreateTable(
                name: "regras_deslocamento",
                columns: table => new
                {
                    IdRegra = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeRegra = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FranquiaKmIsento = table.Column<int>(type: "int", nullable: true),
                    FranquiaKmBase = table.Column<int>(type: "int", nullable: false),
                    ValorTaxaBase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorKmAdicional = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CobrarIdaEVolta = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_regras_deslocamento", x => x.IdRegra);
                });

            migrationBuilder.CreateTable(
                name: "catalogo_materiais",
                columns: table => new
                {
                    IdMaterial = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCategoria = table.Column<int>(type: "int", nullable: false),
                    DescricaoMaterial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnidadeMedida = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrecoUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    QuantidadeMinimaAtacado = table.Column<int>(type: "int", nullable: true),
                    PrecoAtacado = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UrlFoto = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_catalogo_materiais", x => x.IdMaterial);
                    table.ForeignKey(
                        name: "FK_catalogo_materiais_categorias_materiais_IdCategoria",
                        column: x => x.IdCategoria,
                        principalTable: "categorias_materiais",
                        principalColumn: "IdCategoria",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "enderecos_clientes",
                columns: table => new
                {
                    IdEndereco = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    IdentificacaoLocal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cep = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Logradouro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Complemento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bairro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enderecos_clientes", x => x.IdEndereco);
                    table.ForeignKey(
                        name: "FK_enderecos_clientes_clientes_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "clientes",
                        principalColumn: "IdCliente",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orcamentos",
                columns: table => new
                {
                    IdOrcamento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    DataEmissao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusOrcamento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescricaoSolicitacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrevisaoDiasTrabalho = table.Column<int>(type: "int", nullable: true),
                    ValorTotalMateriais = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ValorTotalServicos = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ValorTotalCustosAdicionais = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ValorTotalGeral = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orcamentos", x => x.IdOrcamento);
                    table.ForeignKey(
                        name: "FK_orcamentos_clientes_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "clientes",
                        principalColumn: "IdCliente",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "catalogo_servicos",
                columns: table => new
                {
                    IdServico = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescricaoServico = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdDificuldade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_catalogo_servicos", x => x.IdServico);
                    table.ForeignKey(
                        name: "FK_catalogo_servicos_niveis_dificuldade_IdDificuldade",
                        column: x => x.IdDificuldade,
                        principalTable: "niveis_dificuldade",
                        principalColumn: "IdDificuldade",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "agenda_visitas",
                columns: table => new
                {
                    IdVisita = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    IdOrcamento = table.Column<int>(type: "int", nullable: true),
                    TipoVisita = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataAgendada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ObservacoesVisita = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_agenda_visitas", x => x.IdVisita);
                    table.ForeignKey(
                        name: "FK_agenda_visitas_clientes_IdCliente",
                        column: x => x.IdCliente,
                        principalTable: "clientes",
                        principalColumn: "IdCliente",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_agenda_visitas_orcamentos_IdOrcamento",
                        column: x => x.IdOrcamento,
                        principalTable: "orcamentos",
                        principalColumn: "IdOrcamento",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "orcamento_custos_adicionais",
                columns: table => new
                {
                    IdCusto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOrcamento = table.Column<int>(type: "int", nullable: false),
                    ValorTaxaAlimentacao = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorFreteCalculado = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orcamento_custos_adicionais", x => x.IdCusto);
                    table.ForeignKey(
                        name: "FK_orcamento_custos_adicionais_orcamentos_IdOrcamento",
                        column: x => x.IdOrcamento,
                        principalTable: "orcamentos",
                        principalColumn: "IdOrcamento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orcamento_faturamento",
                columns: table => new
                {
                    IdFaturamento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOrcamento = table.Column<int>(type: "int", nullable: false),
                    TipoCobranca = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetodoPagamento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ValorTotalCobrado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorTotalLiquido = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StatusFaturamento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ObservacoesPagamento = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orcamento_faturamento", x => x.IdFaturamento);
                    table.ForeignKey(
                        name: "FK_orcamento_faturamento_orcamentos_IdOrcamento",
                        column: x => x.IdOrcamento,
                        principalTable: "orcamentos",
                        principalColumn: "IdOrcamento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orcamento_servicos",
                columns: table => new
                {
                    IdItemServico = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOrcamento = table.Column<int>(type: "int", nullable: false),
                    IdServico = table.Column<int>(type: "int", nullable: false),
                    QuantidadeServico = table.Column<int>(type: "int", nullable: false),
                    TempoEstimadoDias = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorProfissionalCobrado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    QuantidadeAjudantes = table.Column<int>(type: "int", nullable: false),
                    ValorAjudanteCobrado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orcamento_servicos", x => x.IdItemServico);
                    table.ForeignKey(
                        name: "FK_orcamento_servicos_catalogo_servicos_IdServico",
                        column: x => x.IdServico,
                        principalTable: "catalogo_servicos",
                        principalColumn: "IdServico",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_orcamento_servicos_orcamentos_IdOrcamento",
                        column: x => x.IdOrcamento,
                        principalTable: "orcamentos",
                        principalColumn: "IdOrcamento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "faturamento_parcelas",
                columns: table => new
                {
                    IdParcela = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFaturamento = table.Column<int>(type: "int", nullable: false),
                    NumeroParcela = table.Column<int>(type: "int", nullable: false),
                    ValorParcela = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DataVencimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusPagamento = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_faturamento_parcelas", x => x.IdParcela);
                    table.ForeignKey(
                        name: "FK_faturamento_parcelas_orcamento_faturamento_IdFaturamento",
                        column: x => x.IdFaturamento,
                        principalTable: "orcamento_faturamento",
                        principalColumn: "IdFaturamento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orcamento_materiais",
                columns: table => new
                {
                    IdItemMaterial = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOrcamento = table.Column<int>(type: "int", nullable: false),
                    IdItemServico = table.Column<int>(type: "int", nullable: false),
                    IdMaterial = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorUnitarioCobrado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orcamento_materiais", x => x.IdItemMaterial);
                    table.ForeignKey(
                        name: "FK_orcamento_materiais_catalogo_materiais_IdMaterial",
                        column: x => x.IdMaterial,
                        principalTable: "catalogo_materiais",
                        principalColumn: "IdMaterial",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_orcamento_materiais_orcamento_servicos_IdItemServico",
                        column: x => x.IdItemServico,
                        principalTable: "orcamento_servicos",
                        principalColumn: "IdItemServico",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_orcamento_materiais_orcamentos_IdOrcamento",
                        column: x => x.IdOrcamento,
                        principalTable: "orcamentos",
                        principalColumn: "IdOrcamento");
                });

            migrationBuilder.CreateIndex(
                name: "IX_agenda_visitas_IdCliente",
                table: "agenda_visitas",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_agenda_visitas_IdOrcamento",
                table: "agenda_visitas",
                column: "IdOrcamento");

            migrationBuilder.CreateIndex(
                name: "IX_catalogo_materiais_IdCategoria",
                table: "catalogo_materiais",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_catalogo_servicos_IdDificuldade",
                table: "catalogo_servicos",
                column: "IdDificuldade");

            migrationBuilder.CreateIndex(
                name: "IX_enderecos_clientes_IdCliente",
                table: "enderecos_clientes",
                column: "IdCliente");

            migrationBuilder.CreateIndex(
                name: "IX_faturamento_parcelas_IdFaturamento",
                table: "faturamento_parcelas",
                column: "IdFaturamento");

            migrationBuilder.CreateIndex(
                name: "IX_orcamento_custos_adicionais_IdOrcamento",
                table: "orcamento_custos_adicionais",
                column: "IdOrcamento");

            migrationBuilder.CreateIndex(
                name: "IX_orcamento_faturamento_IdOrcamento",
                table: "orcamento_faturamento",
                column: "IdOrcamento");

            migrationBuilder.CreateIndex(
                name: "IX_orcamento_materiais_IdItemServico",
                table: "orcamento_materiais",
                column: "IdItemServico");

            migrationBuilder.CreateIndex(
                name: "IX_orcamento_materiais_IdMaterial",
                table: "orcamento_materiais",
                column: "IdMaterial");

            migrationBuilder.CreateIndex(
                name: "IX_orcamento_materiais_IdOrcamento",
                table: "orcamento_materiais",
                column: "IdOrcamento");

            migrationBuilder.CreateIndex(
                name: "IX_orcamento_servicos_IdOrcamento",
                table: "orcamento_servicos",
                column: "IdOrcamento");

            migrationBuilder.CreateIndex(
                name: "IX_orcamento_servicos_IdServico",
                table: "orcamento_servicos",
                column: "IdServico");

            migrationBuilder.CreateIndex(
                name: "IX_orcamentos_IdCliente",
                table: "orcamentos",
                column: "IdCliente");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "agenda_visitas");

            migrationBuilder.DropTable(
                name: "enderecos_clientes");

            migrationBuilder.DropTable(
                name: "faturamento_parcelas");

            migrationBuilder.DropTable(
                name: "orcamento_custos_adicionais");

            migrationBuilder.DropTable(
                name: "orcamento_materiais");

            migrationBuilder.DropTable(
                name: "regras_deslocamento");

            migrationBuilder.DropTable(
                name: "orcamento_faturamento");

            migrationBuilder.DropTable(
                name: "catalogo_materiais");

            migrationBuilder.DropTable(
                name: "orcamento_servicos");

            migrationBuilder.DropTable(
                name: "categorias_materiais");

            migrationBuilder.DropTable(
                name: "catalogo_servicos");

            migrationBuilder.DropTable(
                name: "orcamentos");

            migrationBuilder.DropTable(
                name: "niveis_dificuldade");

            migrationBuilder.DropTable(
                name: "clientes");
        }
    }
}
