using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class OrcamentosService : IOrcamentosService
    {
        private readonly IOrcamentosRepository _repository;
        private readonly IClientesRepository _crepository;
        private readonly IEnderecosClientesRepository _ecRepository;

        public OrcamentosService(IOrcamentosRepository repository, IClientesRepository crepository, IEnderecosClientesRepository ecRepository)
        {
            _repository = repository;
            _crepository = crepository;
            _ecRepository = ecRepository;
        }

        public void Adicionar(CriarOrcamentosDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Não há dados para serem adicionados");
            if (_crepository.GetResumoClienteById(dto.IdCliente) == null)
                throw new ArgumentNullException("Dado inválido para Id do Cliente. Nenhum registro encontrado.");
            if (string.IsNullOrWhiteSpace(dto.DescricaoSolicitacao) || dto.DescricaoSolicitacao.Length < 20)
                throw new ArgumentNullException("Dado inválido para Descrição da Solicitação. Verifique se o dado contém ao menos 20 caracteres.");

            var entity = new Orcamentos(dto.IdCliente, dto.DescricaoSolicitacao, StatusOrcamentoEnum.Pendente);
           
            _repository.AddOrcamento(entity);
        }

        public async Task Atualizar(int id, AtualizarOrcamentosDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetOrcamentoById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (dto.StatusOrcamento.HasValue)
            {
                if (dto.StatusOrcamento.Value == 0 || !Enum.IsDefined<StatusOrcamentoEnum>(dto.StatusOrcamento.Value))
                    throw new ArgumentException("Dado inválido para o tipo StatusOrcamentoEnum.");
                entity.AtualizarStatus(dto.StatusOrcamento.Value);
            }

            if (!string.IsNullOrWhiteSpace(dto.DescricaoSolicitacao))
            {
                if (dto.DescricaoSolicitacao.Length < 20)
                    throw new ArgumentException("Dado inválido para Descrição da Solicitação. Verifique se o dado contém ao menos 20 caracteres.");
                entity.AtualizarDescricaoSolicitacao(dto.DescricaoSolicitacao);
            }

            if (dto.DataEmissao.HasValue)
            {
                if (dto.DataEmissao.Value < DateTime.Now) 
                    throw new ArgumentException("A data de emissão não pode ser anterior ao dia atual.");
                entity.AtualizarDataEmissao(dto.DataEmissao.Value);
            }

            if (dto.IdEndereco.HasValue)
            {
                var endereco = await _ecRepository.GetEnderecoClienteById(dto.IdEndereco.Value);
                if (endereco == null)
                    throw new ArgumentException("Nenhum registro encontrado para o endereço informado.");
                if (endereco.IdCliente != entity.IdCliente)
                    throw new ArgumentException("O endereço apresentado não pertence ao cliente informado.");

                entity.AtualizarEndereco(dto.IdEndereco.Value);
            }

            _repository.UpdateOrcamento();
        }

        public void Deletar(int id)
        {
            var entity = _repository.GetOrcamentoById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível realizar exclusão.");

            _repository.DeleteOrcamento(id);
        }

        public IEnumerable<ResponseOrcamentosDTO> ObterPorClienteId(int clienteId, int pagina, int tamanho)
        {
            var entity = _repository.GetOrcamentosByClienteId(clienteId, pagina, tamanho);

            return entity.Select(o => new ResponseOrcamentosDTO
            {
                IdOrcamento = o.IdOrcamento,
                IdCliente = o.IdCliente,
                DataEmissao = o.DataEmissao,
                DescricaoSolicitacao = o.DescricaoSolicitacao,
                PrevisaoDiasTrabalho = o.PrevisaoDiasTrabalho,
                StatusOrcamento = o.StatusOrcamento,
                ValorTotalCustosAdicionais = o.ValorTotalCustosAdicionais,
                ValorTotalMateriais = o.ValorTotalMateriais,
                ValorTotalServicos = o.ValorTotalServicos,
                ValorTotalGeral = o.ValorTotalGeral,
                IdEndereco = o.IdEndereco,
            });
        }

        public IEnumerable<ResponseOrcamentosDTO> ObterPorDataRange(DateTime dataInicial, DateTime dataFinal, int pagina, int tamanho)
        {
            var entity = _repository.GetOrcamentosByDataRange(dataInicial, dataFinal, pagina, tamanho);

            return entity.Select(o => new ResponseOrcamentosDTO
            {
                IdOrcamento = o.IdOrcamento,
                IdCliente = o.IdCliente,
                DataEmissao = o.DataEmissao,
                DescricaoSolicitacao = o.DescricaoSolicitacao,
                PrevisaoDiasTrabalho = o.PrevisaoDiasTrabalho,
                StatusOrcamento = o.StatusOrcamento,
                ValorTotalCustosAdicionais = o.ValorTotalCustosAdicionais,
                ValorTotalMateriais = o.ValorTotalMateriais,
                ValorTotalServicos = o.ValorTotalServicos,
                ValorTotalGeral = o.ValorTotalGeral,
                IdEndereco = o.IdEndereco,
            });
        }

        public ResponseOrcamentosDTO ObterPorId(int id)
        {
            var entity = _repository.GetOrcamentoById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return new ResponseOrcamentosDTO
            {
                IdOrcamento = entity.IdOrcamento,
                IdCliente = entity.IdCliente,
                DataEmissao = entity.DataEmissao,
                DescricaoSolicitacao = entity.DescricaoSolicitacao,
                PrevisaoDiasTrabalho = entity.PrevisaoDiasTrabalho,
                StatusOrcamento = entity.StatusOrcamento,
                ValorTotalCustosAdicionais = entity.ValorTotalCustosAdicionais,
                ValorTotalMateriais = entity.ValorTotalMateriais,
                ValorTotalServicos = entity.ValorTotalServicos,
                ValorTotalGeral = entity.ValorTotalGeral,
                IdEndereco = entity.IdEndereco,
            };
        }

        public IEnumerable<ResponseOrcamentosDTO> ObterPorStatus(StatusOrcamentoEnum status, int pagina, int tamanho)
        {
            var entity = _repository.GetOrcamentosByStatus(status, pagina, tamanho);

            return entity.Select(o => new ResponseOrcamentosDTO
            {
                IdOrcamento = o.IdOrcamento,
                IdCliente = o.IdCliente,
                DataEmissao = o.DataEmissao,
                DescricaoSolicitacao = o.DescricaoSolicitacao,
                PrevisaoDiasTrabalho = o.PrevisaoDiasTrabalho,
                StatusOrcamento = o.StatusOrcamento,
                ValorTotalCustosAdicionais = o.ValorTotalCustosAdicionais,
                ValorTotalMateriais = o.ValorTotalMateriais,
                ValorTotalServicos = o.ValorTotalServicos,
                ValorTotalGeral = o.ValorTotalGeral,
                IdEndereco = o.IdEndereco,
            });
        }

        public IEnumerable<ResponseOrcamentosDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllOrcamentos(pagina, tamanho);

            return entity.Select(o => new ResponseOrcamentosDTO
            {
                IdOrcamento = o.IdOrcamento,
                IdCliente = o.IdCliente,
                DataEmissao = o.DataEmissao,
                DescricaoSolicitacao = o.DescricaoSolicitacao,
                PrevisaoDiasTrabalho = o.PrevisaoDiasTrabalho,
                StatusOrcamento = o.StatusOrcamento,
                ValorTotalCustosAdicionais = o.ValorTotalCustosAdicionais,
                ValorTotalMateriais = o.ValorTotalMateriais,
                ValorTotalServicos = o.ValorTotalServicos,
                ValorTotalGeral = o.ValorTotalGeral,
                IdEndereco = o.IdEndereco,
            }); ;
        }
    }
}
