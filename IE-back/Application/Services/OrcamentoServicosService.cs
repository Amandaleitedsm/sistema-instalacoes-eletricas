using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;

namespace Application.Services
{
    public class OrcamentoServicosService : IOrcamentoServicosService
    {
        private readonly IOrcamentoServicosRepository _repository;
        private readonly ICatalogoServicosRepository _csRepository;
        private readonly IOrcamentosRepository _oRepository;

        public OrcamentoServicosService(
            IOrcamentoServicosRepository repository, 
            ICatalogoServicosRepository csRepository, 
            IOrcamentosRepository oRepository
        )
        {
            _repository = repository;
            _csRepository = csRepository;
            _oRepository = oRepository;
        }

        public async Task Adicionar(CriarOrcamentoServicosDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Não há dados para serem adicionados");
            if (await _csRepository.GetCatalogoServicosById(dto.IdServico) == null)
                throw new ArgumentNullException("Dado inválido para Id do Serviço. Nenhum registro encontrado.");
            
            var orcamento = _oRepository.GetOrcamentoById(dto.IdOrcamento);
            
            if (orcamento == null)
                throw new ArgumentNullException("Dado inválido para Id do Orçamento. Nenhum registro encontrado.");
            if (dto.TempoEstimadoDias <= 0)
                throw new ArgumentException("Dado inválido para o Tempo Estimado de Dias. Deve ser maior que zero.");
            if (dto.QuantidadeAjudantes < 0)
                throw new ArgumentException("Dado inválido para a Quantidade de Ajudantes. Deve ser maior ou igual a zero.");

            var servico = await _csRepository.GetCatalogoServicosById(dto.IdServico);
            var valorAjudante = BudgetCalculator.DefinirValorAjudanteCobrado(servico);
            var valorProfissional = BudgetCalculator.DefinirValorProfissionalCobrado(servico);


            var entity = new OrcamentoServicos(dto.IdOrcamento,
                dto.IdServico,
                dto.QuantidadeServico,
                dto.TempoEstimadoDias,
                valorProfissional,
                dto.QuantidadeAjudantes,
                valorAjudante
            );

            var subtotal = BudgetCalculator.CalcularSubtotal(
                entity.ValorAjudanteCobrado,
                entity.QuantidadeAjudantes,
                entity.ValorProfissionalCobrado,
                entity.QuantidadeServico,
                entity.TempoEstimadoDias
            );


            entity.AtualizarSubtotal(subtotal);
            _repository.AddOrcamentoServicos(entity);

            var servicosOrcamento = _repository.GetOrcamentoServicosByOrcamentoId(entity.IdOrcamento);
            var subtotalServicos = BudgetCalculator.CalcularSubtotalServicos(servicosOrcamento);

            var totalDias = BudgetCalculator.CalcularTempoEstimadoDias(servicosOrcamento);
            orcamento.AtualizarValorTotalServicos(subtotalServicos);
            orcamento.AtualizarPrevisaoDiasTrabalho(totalDias);

            orcamento.AtualizarValorTotalGeral();
            _oRepository.UpdateOrcamento();
        }

        public void Atualizar(int id, AtualizarOrcamentoServicosDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetOrcamentoServicosById(id);
            var orcamento = _oRepository.GetOrcamentoById(entity.IdOrcamento);
            var servicosOrcamento = _repository.GetOrcamentoServicosByOrcamentoId(entity.IdOrcamento);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (orcamento == null)
                throw new KeyNotFoundException("Orçamento não encontrado. Não foi possível atualizar.");

            if (dto.QuantidadeServico.HasValue)
            {
                if (dto.QuantidadeServico.Value < 0)
                    throw new ArgumentException("A quantidade do serviço não pode ser negativa.");
                entity.AtualizarQuantidadeServico(dto.QuantidadeServico.Value);
            }

            if (dto.QuantidadeAjudantes.HasValue)
            {
                if (dto.QuantidadeAjudantes.Value < 0)
                    throw new ArgumentException("A quantidade de ajudantes não pode ser negativa.");
                entity.AtualizarQuantidadeAjudantes(dto.QuantidadeAjudantes.Value);
            }

            if (dto.TempoEstimadoDias.HasValue)
            {
                if (dto.TempoEstimadoDias.Value < 0)
                    throw new ArgumentException("O tempo estimado em dias não pode ser negativo.");
                entity.AtualizarTempoEstimadoDias(dto.TempoEstimadoDias.Value);

                var totalDias = BudgetCalculator.CalcularTempoEstimadoDias(servicosOrcamento);
                orcamento.AtualizarPrevisaoDiasTrabalho(totalDias);

            }

            var subtotal = BudgetCalculator.CalcularSubtotal(
                entity.ValorAjudanteCobrado, 
                entity.QuantidadeAjudantes, 
                entity.ValorProfissionalCobrado, 
                entity.QuantidadeServico, 
                entity.TempoEstimadoDias
            );
            entity.AtualizarSubtotal(subtotal);

            _repository.UpdateOrcamentoServicos();

            servicosOrcamento = _repository.GetOrcamentoServicosByOrcamentoId(entity.IdOrcamento);
            var subtotalServicos = BudgetCalculator.CalcularSubtotalServicos(servicosOrcamento);
            
            orcamento.AtualizarValorTotalServicos(subtotalServicos);
            orcamento.AtualizarValorTotalGeral();
            _oRepository.UpdateOrcamento();
        }

        public void Deletar(int id)
        {
            var entity = _repository.GetOrcamentoServicosById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível atualizar");

            var orcamento = _oRepository.GetOrcamentoById(entity.IdOrcamento);
            _repository.DeleteOrcamentoServicos(id);

            var servicosOrcamento = _repository.GetOrcamentoServicosByOrcamentoId(entity.IdOrcamento);
            var subtotal = BudgetCalculator.CalcularSubtotalServicos(servicosOrcamento);

            orcamento.AtualizarValorTotalServicos(subtotal);

            orcamento.AtualizarValorTotalGeral();
            _oRepository.UpdateOrcamento();
        }

        public ResponseOrcamentoServicosDTO ObterPorId(int id)
        {
            var entity = _repository.GetOrcamentoServicosById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível atualizar");

            return MapToResponseDTO(entity);
        }

        public IEnumerable<ResponseOrcamentoServicosDTO> ObterPorOrcamentoId(int orcamentoId, int pagina, int tamanho)
        {
            var entity = _repository.GetOrcamentoServicosByOrcamentoId(orcamentoId, pagina, tamanho);

            return entity.Select(MapToResponseDTO).ToList();
        }

        public IEnumerable<ResponseOrcamentoServicosDTO> ObterPorQuantidadeAjudantes(int quantidadeAjudantes, int pagina, int tamanho)
        {
            var entity = _repository.GetOrcamentoServicosByQuantidadeAjudantes(quantidadeAjudantes, pagina, tamanho);

            return entity.Select(MapToResponseDTO).ToList();
        }

        public IEnumerable<ResponseOrcamentoServicosDTO> ObterPorServicoId(int servicoId, int pagina, int tamanho)
        {
            var entity = _repository.GetOrcamentoServicosByServicoId(servicoId, pagina, tamanho);

            return entity.Select(MapToResponseDTO).ToList();
        }

        public IEnumerable<ResponseOrcamentoServicosDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllOrcamentoServicos(pagina, tamanho);

            return entity.Select(MapToResponseDTO).ToList();
        }

        private ResponseOrcamentoServicosDTO MapToResponseDTO(OrcamentoServicos entity)
        {
            return new ResponseOrcamentoServicosDTO
            {
                IdItemServico = entity.IdItemServico,
                IdOrcamento = entity.IdOrcamento,
                IdServico = entity.IdServico,
                QuantidadeAjudantes = entity.QuantidadeAjudantes,
                QuantidadeServico = entity.QuantidadeServico,
                TempoEstimadoDias = entity.TempoEstimadoDias,
                ValorAjudanteCobrado = entity.ValorAjudanteCobrado,
                ValorProfissionalCobrado = entity.ValorProfissionalCobrado,
                Subtotal = entity.Subtotal
            };
        }

    }
}
