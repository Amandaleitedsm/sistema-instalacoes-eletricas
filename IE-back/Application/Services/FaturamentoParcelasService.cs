using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class FaturamentoParcelasService : IFaturamentoParcelasService
    {
        private readonly IFaturamentoParcelasRepository _repository;
        private readonly IFaturamentoRepository _ofRepository;

        public FaturamentoParcelasService(IFaturamentoParcelasRepository repository, IFaturamentoRepository ofRepository)
        {
            _repository = repository;
            _ofRepository = ofRepository;
        }

        public void Adicionar(CriarFaturamentoParcelasDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Dados vazios. Não foi possível criar.");
            var faturamento = _ofRepository.GetFaturamentoById(dto.IdFaturamento);
            if (faturamento == null)
                throw new ArgumentNullException("Dado inválido para Id do Faturamento. Nenhum registro encontrado.");
            if (dto.DataPagamento < DateTime.Now)
                throw new ArgumentException("A data de pagamento da parcela não pode anterior a data atual");
            if (!Enum.IsDefined<StatusPagamentoParcelaEnum>(dto.StatusPagamento) || dto.StatusPagamento == 0)
                throw new ArgumentException("Dado inválido para o tipo StatusPagamentoParcelasEnum");
            if (dto.NumeroParcela <= 0)
                throw new ArgumentException("O número da parcela deve ser maior que zero");
            if (dto.ValorParcela > faturamento.ValorTotalCobrado)
                throw new ArgumentException("O valor da parcela deve ser menor que o valor cobrado.");

            var entity = new FaturamentoParcelas(dto.IdFaturamento,
                dto.NumeroParcela,
                dto.ValorParcela,
                dto.DataPagamento,
                dto.StatusPagamento
            );

            _repository.AddFaturamentoParcelas(entity);
        }

        public void Atualizar(int id, AtualizarFaturamentoParcelasDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetFaturamentoParcelasById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (dto.StatusPagamento.HasValue)
            {
                if (dto.StatusPagamento.Value == 0 || !Enum.IsDefined<StatusPagamentoParcelaEnum>(dto.StatusPagamento.Value))
                    throw new ArgumentException("Dado inválido para o tipo StatusPagamentoParcelaEnum.");

                entity.AtualizarStatusPagamento(dto.StatusPagamento.Value);
            }

            if (dto.DataPagamento.HasValue)
            {
                entity.AtualizarDataPagamento(dto.DataPagamento.Value);
            }

            _repository.UpdateFaturamentoParcelas();
        }

        public void Deletar(int id)
        {
            var entity = _repository.GetFaturamentoParcelasById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível atualizar");

            _repository.DeleteFaturamentoParcelas(id);
        }

        public async Task<IEnumerable<ResponseFaturamentoParcelasDTO>> ObterPagasPorMesAno(int ano, int mes)
        {
            var entity = await _repository.GetByPagasMesAno(ano, mes);

            return entity.Select(MapToResponseDTO);
        }

        public IEnumerable<ResponseFaturamentoParcelasDTO> ObterPorFaturamentoId(int faturamentoId, int pagina, int tamanho)
        {
            var entity = _repository.GetFaturamentoParcelasByFaturamentoId(faturamentoId, pagina, tamanho);

            return entity.Select(MapToResponseDTO);
        }

        public ResponseFaturamentoParcelasDTO ObterPorId(int id)
        {
            var entity = _repository.GetFaturamentoParcelasById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível atualizar");

            return MapToResponseDTO(entity);
        }

        public IEnumerable<ResponseFaturamentoParcelasDTO> ObterPorStatus(StatusPagamentoParcelaEnum status, int pagina, int tamanho)
        {
            var entity = _repository.GetFaturamentoParcelasByStatus(status, pagina, tamanho);

            return entity.Select(MapToResponseDTO);
        }

        public IEnumerable<ResponseFaturamentoParcelasDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllFaturamentoParcelas(pagina, tamanho);

            return entity.Select(MapToResponseDTO);
        }

        private ResponseFaturamentoParcelasDTO MapToResponseDTO (FaturamentoParcelas entity)
        {
            return new ResponseFaturamentoParcelasDTO
            {
                IdParcela = entity.IdParcela,
                IdFaturamento = entity.IdFaturamento,
                NumeroParcela = entity.NumeroParcela,
                DataPagamento = entity.DataPagamento,
                StatusPagamento = entity.StatusPagamento,
                ValorParcela = entity.ValorParcela
            };
        }
    }
}
