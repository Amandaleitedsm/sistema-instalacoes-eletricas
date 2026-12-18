using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class AgendaVisitasService : IAgendaVisitasService
    {
        private readonly IAgendaVisitasRepository _repository;
        private readonly IClientesRepository _cRepository;
        private readonly IEnderecosClientesRepository _ecRepository;
        private readonly IOrcamentosRepository _oRepository;

        public AgendaVisitasService(IAgendaVisitasRepository repository, IClientesRepository cRepository, IEnderecosClientesRepository ecRepository, IOrcamentosRepository oRepository)
        {
            _repository = repository;
            _cRepository = cRepository;
            _ecRepository = ecRepository;
            _oRepository = oRepository;
        }

        public async Task Adicionar(CriarAgendaVisitasDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Não há dados para serem adicionados");
            
            if (await _cRepository.GetClienteById(dto.IdCliente) == null)
                throw new ArgumentException("Dado inválido para Id do Cliente. Nenhum registro encontrado.");
            
            if (!Enum.IsDefined<TipoVisitaEnum>(dto.TipoVisita) || dto.TipoVisita == 0)
                throw new ArgumentException("Dado inválido para o tipo TipoVisitaEnum.");
            
            var endereco = await _ecRepository.GetEnderecoClienteById(dto.IdEndereco);
            
            if (endereco == null)
                throw new ArgumentException("Dado inválido para Id do Endereço. Nenhum registro encontrado.");
            
            if (endereco.IdCliente != dto.IdCliente)
                throw new ArgumentException("Dado inválido para Id do Endereço. Não pertence ao cliente informado.");

            var entity = new AgendaVisitas(dto.IdCliente, dto.TipoVisita, dto.DataAgendada, dto.IdEndereco);

            if (!string.IsNullOrWhiteSpace(dto.ObservacoesVisita))
            {
                if (dto.ObservacoesVisita.Length < 5)
                    throw new ArgumentException("As observações devem ter ao menos 5 caracteres.");
                entity.AtualizarObservacoes(dto.ObservacoesVisita);
            }
            if (dto.IdOrcamento.HasValue)
            {
                var orcamento = _oRepository.GetOrcamentoById(dto.IdOrcamento.Value);
                if (orcamento.IdCliente != entity.IdCliente)
                    throw new ArgumentException("Dado inválido para Id do Orçamento. Não pertence ao cliente informado.");
                entity.AdicionarIdOrcamento(dto.IdOrcamento.Value);
            }

            _repository.AddAgendaVisitas(entity);
        }

        public void Atualizar(int id, AtualizarAgendaVisitasDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetAgendaVisitasById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (!string.IsNullOrWhiteSpace(dto.ObservacoesVisita))
            {
                if (dto.ObservacoesVisita.Length < 5)
                    throw new ArgumentException("As observações devem ter ao menos 5 caracteres.");
                entity.AtualizarObservacoes(dto.ObservacoesVisita);
            }

            if (dto.DataAgendada.HasValue)
            {
                if (dto.DataAgendada.Value <= DateTime.Now)
                    throw new ArgumentException("A data agendada não pode ser no passado.");

                entity.AtualizarDataAgendada(dto.DataAgendada.Value);
            }

            _repository.UpdateAgendaVisitas();
        }

        public void Deletar(int id)
        {
            var entity = _repository.GetAgendaVisitasById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível realizar exclusão.");

            _repository.DeleteAgendaVisitas(id);
        }

        public IEnumerable<ResponseAgendaVisitasDTO> ObterPorData(DateTime date)
        {
            var entity = _repository.GetAgendaVisitasByDate(date);

            return entity.Select(MapToResponseDTO);
        }

        public ResponseAgendaVisitasDTO ObterPorId(int id)
        {
            var entity = _repository.GetAgendaVisitasById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return MapToResponseDTO(entity);
        }

        public IEnumerable<ResponseAgendaVisitasDTO> ObterProximas(int qtd)
        {
            var entity = _repository.GetNextAgendaVisitas(qtd);

            return entity.Select(MapToResponseDTO);
        }

        public IEnumerable<ResponseAgendaVisitasDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllAgendaVisitas(pagina, tamanho);

            return entity.Select(MapToResponseDTO);
        }

        private ResponseAgendaVisitasDTO MapToResponseDTO (AgendaVisitas entity)
        {
            return new ResponseAgendaVisitasDTO
            {
                IdCliente = entity.IdCliente,
                IdOrcamento = entity.IdOrcamento,
                IdVisita = entity.IdVisita,
                TipoVisita = entity.TipoVisita,
                DataAgendada = entity.DataAgendada,
                ObservacoesVisita = entity.ObservacoesVisita
            };
        }
    }
}
