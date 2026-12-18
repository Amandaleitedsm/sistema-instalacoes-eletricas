using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;

namespace Application.Services
{
    public class OrcamentoMateriaisService : IOrcamentoMateriaisService
    {
        private readonly IOrcamentoMateriaisRepository _repository;
        private readonly IOrcamentosRepository _oRepository;
        private readonly IOrcamentoServicosRepository _osRepository;
        private readonly ICatalogoMateriaisRepository _cmRepository;

        public OrcamentoMateriaisService(
            IOrcamentoMateriaisRepository repository, 
            IOrcamentosRepository oRepository, 
            IOrcamentoServicosRepository osRepository, 
            ICatalogoMateriaisRepository cmRepository
        )
        {
            _repository = repository;
            _oRepository = oRepository;
            _osRepository = osRepository;
            _cmRepository = cmRepository;
        }

        public async Task Adicionar(CriarOrcamentoMateriaisDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Não há dados para serem adicionados");
            
            var orcamento = _oRepository.GetOrcamentoById(dto.IdOrcamento);
            
            if (orcamento == null)
                throw new ArgumentNullException("Dado inválido para Id do Orçamento. Nenhum registro encontrado.");
            if (_osRepository.GetOrcamentoServicosById(dto.IdItemServico) == null)
                throw new ArgumentNullException("Dado inválido para Id do Item Serviço. Nenhum registro encontrado.");
            if (await _cmRepository.GetCatalogoMateriaisById(dto.IdMaterial) == null)
                throw new ArgumentNullException("Dado inválido para Id do Material. Nenhum registro encontrado.");
            if (dto.Quantidade <= 0)
                throw new ArgumentException("A quantidade não pode ser nula ou negativa");

            var material = await _cmRepository.GetCatalogoMateriaisById(dto.IdMaterial);
            var valorUnitario = BudgetCalculator.DefinirValorUnitarioCobrado(material, dto.Quantidade);

            var entity = new OrcamentoMateriais(dto.IdOrcamento,
                dto.IdItemServico,
                dto.IdMaterial,
                dto.Quantidade,
                valorUnitario
            );

            var subtotal = BudgetCalculator.CalcularSubtotal(valorUnitario, dto.Quantidade);
            entity.AtualizarSubtotal(subtotal);
            _repository.AddOrcamentoMateriais(entity);
            var orcamentoMateriais = _repository.GetOrcamentoMateriaisByOrcamentoId(entity.IdOrcamento);
            var subtotalMateriais = BudgetCalculator.CalcularSubtotalMateriais(orcamentoMateriais);
            orcamento.AtualizarValorTotalMateriais(subtotalMateriais);
            orcamento.AtualizarValorTotalGeral();
            _oRepository.UpdateOrcamento();
        }

        public async Task Atualizar(int id, AtualizarOrcamentoMateriaisDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetOrcamentoMateriaisById(id);
            var orcamento = _oRepository.GetOrcamentoById(entity.IdOrcamento);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (orcamento == null)
                throw new KeyNotFoundException("Orçamento não encontrado. Não foi possível atualizar.");

            if (dto.Quantidade != null)
            {
                if (dto.Quantidade <= 0)
                    throw new ArgumentException("A quantidade não pode ser nula ou negativa.");
                entity.AtualizarQuantidade(dto.Quantidade.Value);

                var material = await _cmRepository.GetCatalogoMateriaisById(entity.IdMaterial);
                var valorUnitario = BudgetCalculator.DefinirValorUnitarioCobrado(material, entity.Quantidade);
                entity.AtualizarValorUnitarioCobrado(valorUnitario);
            }


            var subtotal = BudgetCalculator.CalcularSubtotal(entity.ValorUnitarioCobrado, entity.Quantidade);
            entity.AtualizarSubtotal(subtotal);

            var orcamentoMateriais = _repository.GetOrcamentoMateriaisByOrcamentoId(entity.IdOrcamento);
            var subtotalMateriais = BudgetCalculator.CalcularSubtotalMateriais(orcamentoMateriais);
            orcamento.AtualizarValorTotalMateriais(subtotalMateriais);
            orcamento.AtualizarValorTotalGeral();
            _oRepository.UpdateOrcamento();
            _repository.UpdateOrcamentoMateriais();
        }

        public void Deletar(int id)
        {
            var entity = _repository.GetOrcamentoMateriaisById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível realizar exclusão");

            var orcamento = _oRepository.GetOrcamentoById(entity.IdOrcamento);
            _repository.DeleteOrcamentoMateriais(id);

            var orcamentoMateriais = _repository.GetOrcamentoMateriaisByOrcamentoId(entity.IdOrcamento);
            var subtotalMateriais = BudgetCalculator.CalcularSubtotalMateriais(orcamentoMateriais);
            orcamento.AtualizarValorTotalMateriais(subtotalMateriais);
            orcamento.AtualizarValorTotalGeral();
            _oRepository.UpdateOrcamento();
        }

        public ResponseOrcamentoMateriaisDTO ObterPorId(int id)
        {
            var entity = _repository.GetOrcamentoMateriaisById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return MapToResponseDTO(entity);
        }

        public IEnumerable<ResponseOrcamentoMateriaisDTO> ObterPorItemServico(int itemServicoId, int pagina, int tamanho)
        {
            var entity = _repository.GetOrcamentoMateriaisByItemServico(itemServicoId, pagina, tamanho);
            return entity.Select(MapToResponseDTO).ToList();
        }

        public IEnumerable<ResponseOrcamentoMateriaisDTO> ObterPorMaterialId(int materialId, int pagina, int tamanho)
        {
            var entity = _repository.GetOrcamentoMateriaisByMaterialId(materialId, pagina, tamanho);
            return entity.Select(MapToResponseDTO).ToList();
        }

        public IEnumerable<ResponseOrcamentoMateriaisDTO> ObterPorOrcamentoId(int orcamentoId, int pagina, int tamanho)
        {
            var entity = _repository.GetOrcamentoMateriaisByOrcamentoId(orcamentoId, pagina, tamanho);
            return entity.Select(MapToResponseDTO).ToList();
        }

        public IEnumerable<ResponseOrcamentoMateriaisDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllOrcamentoMateriais(pagina, tamanho);
            return entity.Select(MapToResponseDTO).ToList();
        }

        private ResponseOrcamentoMateriaisDTO MapToResponseDTO(OrcamentoMateriais entity)
        {
            return new ResponseOrcamentoMateriaisDTO
            {
                IdItemMaterial = entity.IdItemMaterial,
                IdItemServico = entity.IdItemServico,
                IdMaterial = entity.IdMaterial,
                IdOrcamento = entity.IdOrcamento,
                Quantidade = entity.Quantidade,
                ValorUnitarioCobrado = entity.ValorUnitarioCobrado,
                Subtotal = entity.Subtotal,
            };
        }
    }
}
