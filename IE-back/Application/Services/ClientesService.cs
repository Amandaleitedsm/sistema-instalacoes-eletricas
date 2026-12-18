using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Response.Resumo;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class ClientesService : IClientesService
    {
        private readonly IClientesRepository _repository;

        public ClientesService(IClientesRepository repository)
        {
            _repository = repository;
        }

        public void Adicionar(CriarClientesDTO dto)
        {
            if (!Enum.IsDefined<OrigemContatoEnum>(dto.OrigemContato) || dto.OrigemContato == 0)
                throw new ArgumentException("Valor inválido para a definição de 'Origem Contato'");
            if (string.IsNullOrWhiteSpace(dto.NomeCompleto) || dto.NomeCompleto.Length < 3)
                throw new ArgumentException("Valor inválido para a definição de 'Nome Completo'");
            if (string.IsNullOrWhiteSpace(dto.TelefoneContato) || dto.TelefoneContato.Length != 11 || !dto.TelefoneContato.All(char.IsDigit))
                throw new ArgumentException("Valor inválido para a definição de 'Telefone Contato'.");

            var nomeCompleto = TextExtensions.FormatarTitulo(dto.NomeCompleto);
            var entity = new Clientes(nomeCompleto, dto.TelefoneContato, dto.OrigemContato);
            _repository.AddCliente(entity);
        }

        public void Atualizar(int id, AtualizarClienteDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetResumoClienteById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (!string.IsNullOrWhiteSpace(dto.NomeCompleto))
            {
                var nomeCompleto = TextExtensions.FormatarTitulo(dto.NomeCompleto);
                if (nomeCompleto.Length < 3)
                    throw new ArgumentException("O nome completo deve conter ao menos 3 caracteres.");
                entity.AtualizarNomeCompleto(nomeCompleto);
            }

            if (!string.IsNullOrWhiteSpace(dto.TelefoneContato))
            {
                if (dto.TelefoneContato.Length != 11 || !dto.TelefoneContato.All(char.IsDigit))
                    throw new ArgumentException("O telefone de contato é inválido.");
                entity.AtualizarTelefoneContato(dto.TelefoneContato);
            }

            _repository.UpdateCliente();
        }

        public void Deletar(int id)
        {
            if (_repository.GetResumoClienteById(id) == null)
                throw new Exception("Registro não encontrado. Não foi possível realizar a exclusão.");

            _repository.DeleteCliente(id);
        }

        public async Task<ResponseClientesDTO?> ObterPorId(int id)
        {
            var entity = await _repository.GetClienteById(id);
            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return new ResponseClientesDTO
            {
                IdCliente = entity.IdCliente,
                NomeCompleto = entity.NomeCompleto,
                TelefoneContato = entity.TelefoneContato,
                OrigemContato = entity.OrigemContato,
                Enderecos = entity.Enderecos?.Select(e => new ResponseEnderecosClientesDTO
                {
                    IdEndereco = e.IdEndereco,
                    IdentificacaoLocal = e.IdentificacaoLocal,
                    Cep = e.Cep,
                    Logradouro = e.Logradouro,
                    Bairro = e.Bairro,
                    Cidade = e.Cidade,
                    Estado = e.Estado,
                    Numero = e.Numero,
                    Complemento = e.Complemento
                }),
                Orcamentos = entity.Orcamentos?.Select(o => new ResponseOrcamentosDTO
                {
                    IdOrcamento = o.IdOrcamento,
                    DataEmissao = o.DataEmissao.Value,
                    StatusOrcamento = o.StatusOrcamento,
                    DescricaoSolicitacao = o.DescricaoSolicitacao,
                    PrevisaoDiasTrabalho = o.PrevisaoDiasTrabalho,
                    ValorTotalMateriais = o.ValorTotalMateriais,
                    ValorTotalServicos = o.ValorTotalServicos,
                    ValorTotalCustosAdicionais = o.ValorTotalCustosAdicionais,
                    ValorTotalGeral = o.ValorTotalGeral
                }),
                AgendaVisitas = entity.AgendaVisitas?.Select(av => new ResponseAgendaVisitasDTO
                {
                    IdVisita = av.IdVisita,
                    IdOrcamento = av.IdOrcamento,
                    TipoVisita = av.TipoVisita,
                    DataAgendada = av.DataAgendada,
                    ObservacoesVisita = av.ObservacoesVisita
                })
            };
        }
        public IEnumerable<ResponseResumoClientesDTO> ObterPorOrigemContato(OrigemContatoEnum origemContato, int pagina, int tamanho)
        {
            var entity = _repository.GetClientesByOrigemContato(origemContato, pagina, tamanho);
            if (entity == null)
                throw new Exception("Não há registros para este tipo de origem contato.");
            if (origemContato == 0)
                throw new Exception("Valor inválido para tal operação");
            return entity.Select(c => new ResponseResumoClientesDTO
            {
                IdCliente = c.IdCliente,
                NomeCompleto = c.NomeCompleto,
                TelefoneContato = c.TelefoneContato,
                OrigemContato = c.OrigemContato,
            });
        }

        public ResponseResumoClientesDTO ObterResumoPorId(int id)
        {
            var entity = _repository.GetResumoClienteById(id);
            if (entity == null)
                throw new Exception("Nenhum registro encontrado.");

            return new ResponseResumoClientesDTO
            {
                IdCliente = entity.IdCliente,
                NomeCompleto = entity.NomeCompleto,
                TelefoneContato = entity.TelefoneContato,
                OrigemContato = entity.OrigemContato,
            };
        }

        public IEnumerable<ResponseResumoClientesDTO> ObterResumoPorNome(string name)
        {
            var entity = _repository.GetClientesResumoByName(name);
            if (entity == null)
                throw new Exception("Não há registros para este nome.");

            return entity.Select(c => new ResponseResumoClientesDTO
            {
                IdCliente = c.IdCliente,
                NomeCompleto = c.NomeCompleto,
                TelefoneContato = c.TelefoneContato,
                OrigemContato = c.OrigemContato
            });
        }

        public IEnumerable<ResponseResumoClientesDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllClientes(pagina, tamanho);

            return entity.Select(c => new ResponseResumoClientesDTO
            {
                IdCliente = c.IdCliente,
                NomeCompleto = c.NomeCompleto,
                TelefoneContato = c.TelefoneContato,
                OrigemContato = c.OrigemContato
            });
        }
    }
}
