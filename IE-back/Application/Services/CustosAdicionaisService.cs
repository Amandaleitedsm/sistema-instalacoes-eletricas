using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;

namespace Application.Services
{
    public class CustosAdicionaisService : ICustosAdicionaisService
    {
        private readonly ICustosAdicionaisRepository _repository;
        private readonly IOrcamentosRepository _oRepository;
        private readonly IRegrasDeslocamentoRepository _rdRepository;
        private readonly IOrcamentoServicosRepository _osRepository;

        public CustosAdicionaisService(
            ICustosAdicionaisRepository repository, 
            IOrcamentosRepository oRepository,
            IRegrasDeslocamentoRepository rdRepository,
            IOrcamentoServicosRepository osRepository)
        {
            _repository = repository;
            _oRepository = oRepository;
            _rdRepository = rdRepository;
            _osRepository = osRepository;
        }

        public void Adicionar(CriarCustosAdicionaisDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Não há dados para serem adicionados");
            
            var orcamento = _oRepository.GetOrcamentoById(dto.IdOrcamento);
            
            if (orcamento == null)
                throw new ArgumentNullException("Dado inválido para Id do Orçamento. Nenhum registro encontrado.");
            
            if (_rdRepository.GetRegrasDeslocamentoById(dto.IdDeslocamento) == null)
                throw new ArgumentException("Não foi encontrada regra de deslocamento para o id informado.");
                
            if (dto.DistanciaKm <= 0)
                throw new ArgumentException("A distãncia não pode ser negativa ou nula.");
                
            if (dto.ValorTaxaAlimentacao < 0)
                throw new ArgumentException("O valor da alimentação não pode ser negativo");


            var regra = _rdRepository.GetRegrasDeslocamentoById(dto.IdDeslocamento);
            var valorFrete = BudgetCalculator.CalcularFrete(regra, dto.DistanciaKm);

            var servicos = _osRepository.GetOrcamentoServicosByOrcamentoId(dto.IdOrcamento);
            var valorAlimentacao = BudgetCalculator.CalcularAlimentacao(servicos, dto.ValorTaxaAlimentacao);

            var entity = new OrcamentoCustosAdicionais(
                dto.IdOrcamento, 
                dto.ValorTaxaAlimentacao, 
                dto.IdDeslocamento, 
                dto.DistanciaKm,
                valorFrete, 
                valorAlimentacao);

            _repository.AddCustosAdicionais(entity);

            var subtotal = valorFrete + valorAlimentacao;
            orcamento.AtualizarValorTotalCustosAdicionais(subtotal);
            orcamento.AtualizarValorTotalGeral();
            _oRepository.UpdateOrcamento();
        }

        public void Atualizar(int id, AtualizarCustosAdicionaisDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetCustosAdicionaisById(id);
            var orcamento = _oRepository.GetOrcamentoById(entity.IdOrcamento);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (orcamento == null)
                throw new KeyNotFoundException("Orçamento não encontrado. Não foi possível atualizar.");

            if (dto.IdDeslocamento.HasValue)
            {
                if (_rdRepository.GetRegrasDeslocamentoById(dto.IdDeslocamento.Value) == null)
                    throw new ArgumentException("Não foi encontrada regra de deslocamento para o id informado.");
                entity.AtualizarRegraDeslocamento(dto.IdDeslocamento.Value);

                var regra = _rdRepository.GetRegrasDeslocamentoById(entity.IdDeslocamento);
                var valorFrete = BudgetCalculator.CalcularFrete(regra, entity.DistanciaKm);
                entity.AtualizarFreteCalculado(valorFrete);
            }
            if (dto.DistanciaKm.HasValue)
            {
                if (dto.DistanciaKm <= 0)
                    throw new ArgumentException("A distãncia não pode ser negativa ou nula.");
                entity.AtualizarDistancia(dto.DistanciaKm.Value);

                var regra = _rdRepository.GetRegrasDeslocamentoById(entity.IdDeslocamento);
                var valorFrete = BudgetCalculator.CalcularFrete(regra, entity.DistanciaKm);
                entity.AtualizarFreteCalculado(valorFrete);
            }

            if (dto.ValorTaxaAlimentacao != null)
            {
                if (dto.ValorTaxaAlimentacao.Value < 0)
                    throw new ArgumentException("O valor da taxa de alimentação não pode ser negativo.");
                entity.AtualizarTaxaAlimentacao(dto.ValorTaxaAlimentacao.Value);

                var servicos = _osRepository.GetOrcamentoServicosByOrcamentoId(entity.IdOrcamento);
                var valorAlimentacao = BudgetCalculator.CalcularAlimentacao(servicos, entity.ValorTaxaAlimentacao);
                entity.AtualizarAlimentacaoCalculado(valorAlimentacao);
            }

            var subtotal = entity.ValorFreteCalculado + entity.ValorAlimentacaoCalculado;
            orcamento.AtualizarValorTotalCustosAdicionais(subtotal);
            orcamento.AtualizarValorTotalGeral();
            _oRepository.UpdateOrcamento();
            _repository.UpdateCustosAdicionais();
        }

        public void Deletar(int id)
        {
            var entity = _repository.GetCustosAdicionaisById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível realizar exclusão.");
            var orcamento = _oRepository.GetOrcamentoById(entity.IdOrcamento);
            _repository.DeleteCustosAdicionais(id);
            orcamento.AtualizarValorTotalCustosAdicionais(0.00m);
            orcamento.AtualizarValorTotalGeral();
            _oRepository.UpdateOrcamento();
        }

        public ResponseCustosAdicionaisDTO ObterPorId(int id)
        {
            var entity = _repository.GetCustosAdicionaisById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return MapToResponseDTO(entity);
        }

        public ResponseCustosAdicionaisDTO ObterPorOrcamentoId(int orcamentoId)
        {
            var entity = _repository.GetCustosAdicionaisByOrcamentoId(orcamentoId);

            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return MapToResponseDTO(entity);
        }

        public IEnumerable<ResponseCustosAdicionaisDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllCustosAdicionais(pagina, tamanho);

            return entity.Select(MapToResponseDTO).ToList();
        }

        private ResponseCustosAdicionaisDTO MapToResponseDTO(OrcamentoCustosAdicionais entity)
        {
            return new ResponseCustosAdicionaisDTO
            {
                IdCusto = entity.IdCusto,
                IdOrcamento = entity.IdOrcamento,
                ValorFreteCalculado = entity.ValorFreteCalculado,
                ValorTaxaAlimentacao = entity.ValorTaxaAlimentacao
            };
        }
    }
}
