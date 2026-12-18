using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class FaturamentoService : IFaturamentoService
    {
        private readonly IFaturamentoRepository _repository;
        private readonly IOrcamentosRepository _oRepository;
        public FaturamentoService(IFaturamentoRepository repository, IOrcamentosRepository oRepository)
        {
            _repository = repository;
            _oRepository = oRepository;
        }

        public void Adicionar(CriarFaturamentoDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Dados vazios. Não foi possível criar.");

            if (_oRepository.GetOrcamentoById(dto.IdOrcamento) == null)
                throw new ArgumentNullException("Dado inválido para Id do Orçamento. Nenhum registro encontrado.");
            if (_repository.GetFaturamentoByOrcamentoId(dto.IdOrcamento) != null)
                throw new ArgumentException("Dado inválido para Id do Orçamento. Já existe um faturamento vinculado.");
            if (!Enum.IsDefined<TipoCobrancaEnum>(dto.TipoCobranca) || dto.TipoCobranca == 0)
                throw new ArgumentException("Dado inválido para o tipo TipoCobrancaEnum");
            if (!Enum.IsDefined<MetodoPagamentoEnum>(dto.MetodoPagamento) || dto.MetodoPagamento == 0)
                throw new ArgumentException("Dado inválido para o tipo MetodoPagamentoEnum");
            if (!Enum.IsDefined<StatusFaturamentoEnum>(dto.StatusFaturamento) || dto.StatusFaturamento == 0)
                throw new ArgumentException("Dado inválido para o tipo StatusFaturamentoEnum");
            if (dto.ValorTotalCobrado <= 0)
                throw new ArgumentException("Valor cobrado não pode ser negativo ou nulo.");
            if (dto.ValorTotalLiquido <= 0)
                throw new ArgumentException("Valor líquido não pode ser negativo ou nulo.");

            var entity = new OrcamentoFaturamento(
                dto.IdOrcamento,
                dto.TipoCobranca,
                dto.MetodoPagamento,
                dto.ValorTotalCobrado,
                dto.ValorTotalLiquido,
                dto.StatusFaturamento
            );

            if (!string.IsNullOrWhiteSpace(dto.ObservacoesPagamento))
                entity.AtualizarObservacoes(dto.ObservacoesPagamento);

            _repository.AddFaturamento(entity);
        }

        public void Atualizar(int id, AtualizarFaturamentoDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetFaturamentoById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (dto.TipoCobranca.HasValue)
            {
                if (dto.TipoCobranca.Value == 0 || !Enum.IsDefined<TipoCobrancaEnum>(dto.TipoCobranca.Value))
                    throw new ArgumentException("Dado inválido para o tipo TipoCobrancaEnum.");

                entity.AtualizarTipoCobranca(dto.TipoCobranca.Value);
            }

            if (dto.StatusFaturamento.HasValue)
            {
                if (dto.StatusFaturamento.Value == 0 || !Enum.IsDefined<StatusFaturamentoEnum>(dto.StatusFaturamento.Value))
                    throw new ArgumentException("Dado inválido para o tipo StatusFaturamentoEnum.");

                entity.AtualizarStatus(dto.StatusFaturamento.Value);
            }

            if (dto.MetodoPagamento.HasValue)
            {
                if (dto.MetodoPagamento.Value == 0 || !Enum.IsDefined<MetodoPagamentoEnum>(dto.MetodoPagamento.Value))
                    throw new ArgumentException("Dado inválido para o tipo MetodoPagamentoEnum.");

                entity.AtualizarMetodoPagamento(dto.MetodoPagamento.Value);
            }

            if (dto.ValorTotalCobrado.HasValue)
            {
                if (dto.ValorTotalCobrado.Value <= 0.00m)
                    throw new ArgumentException("O valor total cobrado deve ser maior que zero.");

                entity.AtualizarValorCobrado(dto.ValorTotalCobrado.Value);
            }

            if (dto.ValorTotalLiquido.HasValue)
            {
                if (dto.ValorTotalLiquido.Value <= 0.00m)
                    throw new ArgumentException("O valor total líquido deve ser maior que zero.");

                entity.AtualizarValorLiquido(dto.ValorTotalLiquido.Value);
            }

            if (dto.ObservacoesPagamento != null)
            {
                if (dto.ObservacoesPagamento.Length < 5)
                    throw new ArgumentException("As observações devem possuir ao menos 5 caracteres.");
                entity.AtualizarObservacoes(dto.ObservacoesPagamento);
            }

            _repository.UpdateFaturamento();
        }

        public void Deletar(int id)
        {
            var entity = _repository.GetFaturamentoById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível realizar exclusão.");

            _repository.DeleteFaturamento(id);
        }

        public ResponseFaturamentoDTO ObterPorId(int id)
        {
            var entity = _repository.GetFaturamentoById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return new ResponseFaturamentoDTO
            {
                IdFaturamento = entity.IdFaturamento,
                IdOrcamento = entity.IdOrcamento,
                MetodoPagamento = entity.MetodoPagamento,
                ObservacoesPagamento = entity.ObservacoesPagamento,
                StatusFaturamento = entity.StatusFaturamento,
                TipoCobranca = entity.TipoCobranca,
                ValorTotalCobrado = entity.ValorTotalCobrado,
                ValorTotalLiquido = entity.ValorTotalLiquido
            };
        }

        public IEnumerable<ResponseFaturamentoDTO> ObterPorMetodoPagamento(MetodoPagamentoEnum metodoPagamento, int pagina, int tamanho)
        {
            var entity = _repository.GetFaturamentoByMetodoPagamento(metodoPagamento, pagina, tamanho);

            return entity.Select(of => new ResponseFaturamentoDTO
            {
                IdFaturamento = of.IdFaturamento,
                IdOrcamento = of.IdOrcamento,
                MetodoPagamento = of.MetodoPagamento,
                ObservacoesPagamento = of.ObservacoesPagamento,
                StatusFaturamento = of.StatusFaturamento,
                TipoCobranca = of.TipoCobranca,
                ValorTotalCobrado = of.ValorTotalCobrado,
                ValorTotalLiquido = of.ValorTotalLiquido
            });
        }

        public ResponseFaturamentoDTO ObterPorOrcamentoId(int orcamentoId)
        {
            var entity = _repository.GetFaturamentoByOrcamentoId(orcamentoId);

            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return new ResponseFaturamentoDTO
            {
                IdFaturamento = entity.IdFaturamento,
                IdOrcamento = entity.IdOrcamento,
                MetodoPagamento = entity.MetodoPagamento,
                ObservacoesPagamento = entity.ObservacoesPagamento,
                StatusFaturamento = entity.StatusFaturamento,
                TipoCobranca = entity.TipoCobranca,
                ValorTotalCobrado = entity.ValorTotalCobrado,
                ValorTotalLiquido = entity.ValorTotalLiquido
            };
        }

        public IEnumerable<ResponseFaturamentoDTO> ObterPorStatus(StatusFaturamentoEnum status, int pagina, int tamanho)
        {
            var entity = _repository.GetFaturamentoByStatus(status, pagina, tamanho);

            return entity.Select(of => new ResponseFaturamentoDTO
            {
                IdFaturamento = of.IdFaturamento,
                IdOrcamento = of.IdOrcamento,
                MetodoPagamento = of.MetodoPagamento,
                ObservacoesPagamento = of.ObservacoesPagamento,
                StatusFaturamento = of.StatusFaturamento,
                TipoCobranca = of.TipoCobranca,
                ValorTotalCobrado = of.ValorTotalCobrado,
                ValorTotalLiquido = of.ValorTotalLiquido
            });
        }

        public IEnumerable<ResponseFaturamentoDTO> ObterPorTipoCobranca(TipoCobrancaEnum tipoCobranca, int pagina, int tamanho)
        {
            var entity = _repository.GetFaturamentoByTipoCobranca(tipoCobranca, pagina, tamanho);

            return entity.Select(of => new ResponseFaturamentoDTO
            {
                IdFaturamento = of.IdFaturamento,
                IdOrcamento = of.IdOrcamento,
                MetodoPagamento = of.MetodoPagamento,
                ObservacoesPagamento = of.ObservacoesPagamento,
                StatusFaturamento = of.StatusFaturamento,
                TipoCobranca = of.TipoCobranca,
                ValorTotalCobrado = of.ValorTotalCobrado,
                ValorTotalLiquido = of.ValorTotalLiquido
            });
        }

        public IEnumerable<ResponseFaturamentoDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllFaturamentos(pagina, tamanho);

            return entity.Select(of => new ResponseFaturamentoDTO
            {
                IdFaturamento = of.IdFaturamento,
                IdOrcamento = of.IdOrcamento,
                MetodoPagamento = of.MetodoPagamento,
                ObservacoesPagamento = of.ObservacoesPagamento,
                StatusFaturamento = of.StatusFaturamento,
                TipoCobranca = of.TipoCobranca,
                ValorTotalCobrado = of.ValorTotalCobrado,
                ValorTotalLiquido = of.ValorTotalLiquido
            });
        }
    }
}
