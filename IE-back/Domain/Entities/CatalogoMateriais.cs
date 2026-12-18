using Domain.Enums;

namespace Domain.Entities
{
    public class CatalogoMateriais
    {
        public int IdMaterial { get; private set; }
        public int IdCategoria { get; private set; }
        public string DescricaoMaterial { get; private set; }
        public UnidadeMedidaEnum UnidadeMedida { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public int? QuantidadeMinimaAtacado { get; private set; }
        public decimal? PrecoAtacado { get; private set; }
        public string? UrlFoto { get; private set; }

        public CategoriaMateriais Categoria { get; private set; }
        public ICollection<OrcamentoMateriais> OrcamentoMateriais { get; set; } = new List<OrcamentoMateriais>();

        public CatalogoMateriais(
            string descricaoMaterial, 
            int idCategoria,
            UnidadeMedidaEnum unidadeMedida,
            decimal precoUnitario
        )
        {
            DescricaoMaterial = descricaoMaterial;
            IdCategoria = idCategoria;
            UnidadeMedida = unidadeMedida;
            PrecoUnitario = precoUnitario;
        }

        public void AdicionarAtacado(int? quantidadeMinimaAtacado, decimal? precoAtacado)
        {
            if (quantidadeMinimaAtacado <= 0 || precoAtacado < 0)
                throw new ArgumentException("Valor inválido para um dos parâmetros.");
            if (precoAtacado > PrecoUnitario)
                throw new Exception("O preço de atacado não pode ser maior que o unitário.");

            QuantidadeMinimaAtacado = quantidadeMinimaAtacado;
            PrecoAtacado = precoAtacado;
        }

        public void AtualizarIdCategoria(int idCategoria) => IdCategoria = idCategoria;
        public void AtualizarDescricao(string descricao)
        {
            if (string.IsNullOrEmpty(descricao))
                throw new ArgumentException("A descrição não pode estar vazia.");

            DescricaoMaterial = descricao.Trim();
        }

        public void AtualizarUnidadeMedida(UnidadeMedidaEnum unidade)
        {
            if (!Enum.IsDefined(typeof(UnidadeMedidaEnum), unidade))
                throw new ArgumentException("A unidade de medida informada é inválida.");

            UnidadeMedida = unidade;
        }

        public void AtualizarPrecoUnitario(decimal preco)
        {
            if (preco <= 0)
                throw new ArgumentException("Valor inválido.");

            PrecoUnitario = preco;
        }

        public void AtualizarPrecoAtacado(decimal preco)
        {
            if (preco <= 0)
                throw new ArgumentException("Valor inválido.");

            PrecoAtacado = preco;
        }

        public void AtualizarQuantidadeMinimaAtacado(int quantidade)
        {
            if (quantidade < 0)
                throw new ArgumentException("Quantidade inválida.");

            QuantidadeMinimaAtacado = quantidade;
        }

        public void AtualizarUrlFoto(string url)
        {
            if (string.IsNullOrEmpty(url))
                throw new ArgumentException("O conteúdo da URL é inválido");

            UrlFoto = url;
        }
    }
}
