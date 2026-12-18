using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;
using System.Text.RegularExpressions;

namespace Application.Services
{
    public class EnderecosClientesService : IEnderecosClientesService
    {
        private readonly IEnderecosClientesRepository _repository;
        private readonly IClientesRepository _crepository;

        public EnderecosClientesService(IEnderecosClientesRepository repository, IClientesRepository crepository)
        {
            _repository = repository;
            _crepository = crepository;
        }

        public async Task Adicionar(CriarEnderecosClientesDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Não há dados para serem adicionados");
            if (await _crepository.GetClienteById(dto.IdCliente) == null)
                throw new ArgumentNullException("Dado inválido para Id do Cliente. Nenhum registro encontrado.");
            if (string.IsNullOrWhiteSpace(dto.IdentificacaoLocal) || dto.IdentificacaoLocal.Length < 3)
                throw new ArgumentException("Dado inválido para identificação do local. Verifique se o conteúdo tem ao menos 3 caracteres");
            var cep = Regex.Replace(dto.Cep, @"\D", "");
            if (string.IsNullOrWhiteSpace(cep)  || cep.Length != 8 || !cep.All(char.IsDigit))
                throw new ArgumentException("Dado inválido para CEP");
            if (string.IsNullOrWhiteSpace(dto.Cidade) || dto.Cidade.Length < 3)
                throw new ArgumentException("Dado inválido para Cidade. Deve haver no mínimo 3 caracteres.");
            var estado = dto.Estado.Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(estado) || estado.Length != 2)
                throw new ArgumentException("Dado inválido para Estado");
            if (string.IsNullOrWhiteSpace(dto.Bairro) || dto.Bairro.Length < 3)
                throw new ArgumentException("Dado inválido para Bairro. Deve haver no mínimo 3 caracteres.");
            if (string.IsNullOrWhiteSpace(dto.Numero) || !dto.Numero.All(char.IsDigit))
                throw new ArgumentException("Dado inválido para número");
            if (string.IsNullOrWhiteSpace(dto.Logradouro) || dto.Logradouro.Length < 5)
                throw new ArgumentException("Dado inválido para logradouro");

            var entity = new EnderecosClientes(dto.IdCliente,
                TextExtensions.FormatarTitulo(dto.IdentificacaoLocal), 
                cep, 
                TextExtensions.FormatarTitulo(dto.Logradouro), 
                dto.Numero,
                TextExtensions.FormatarTitulo(dto.Bairro), 
                TextExtensions.FormatarTitulo(dto.Cidade),
                estado
            );

            if (!string.IsNullOrWhiteSpace(dto.Complemento))
                entity.AtualizarComplemento(dto.Complemento);

            _repository.AddEnderecoCliente(entity);
        }

        public async Task Atualizar(int id, AtualizarEnderecosClientes dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = await _repository.GetEnderecoClienteById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (!string.IsNullOrWhiteSpace(dto.IdentificacaoLocal))
            {
                var idLocal = TextExtensions.FormatarTitulo(dto.Bairro);
                if (idLocal.Length < 3)
                    throw new ArgumentException("Dado inválido para identificação do local. Verifique se o conteúdo tem ao menos 3 caracteres.");
                entity.AtualizarIdentificacaoLocal(idLocal);
            }

            if (!string.IsNullOrWhiteSpace(dto.Cep))
            {
                var cep = Regex.Replace(dto.Cep, @"\D", "");
                if (cep.Length != 8 || !cep.All(char.IsDigit))
                    throw new ArgumentException("Dado inválido para CEP.");
                entity.AtualizarCep(cep);
            }

            if (!string.IsNullOrWhiteSpace(dto.Cidade))
            {
                var cidade = TextExtensions.FormatarTitulo(dto.Cidade);
                if (cidade.Length < 3)
                    throw new ArgumentException("Dado inválido para cidade. Verifique se o conteúdo tem ao menos 3 caracteres.");
                entity.AtualizarCidade(cidade);
            }

            if (!string.IsNullOrWhiteSpace(dto.Estado))
            {
                var estado = dto.Estado.Trim().ToUpper();
                if (estado.Trim().Length != 2)
                    throw new ArgumentException("Dado inválido para Estado.");
                entity.AtualizarEstado(estado);
            }

            if (!string.IsNullOrWhiteSpace(dto.Bairro))
            {
                var bairro = TextExtensions.FormatarTitulo(dto.Bairro);
                if (bairro.Length < 3)
                    throw new ArgumentException("Dado inválido para bairro. Verifique se o conteúdo tem ao menos 3 caracteres.");
                entity.AtualizarBairro(bairro);
            }

            if (!string.IsNullOrWhiteSpace(dto.Numero))
            {
                if (!dto.Numero.All(char.IsDigit))
                    throw new ArgumentException("Dado inválido para número");
                entity.AtualizarNumero(dto.Numero);
            }

            if (!string.IsNullOrWhiteSpace(dto.Logradouro))
            {
                var logradouro = TextExtensions.FormatarTitulo(dto.Logradouro);
                if (logradouro.Length < 5)
                    throw new ArgumentException("Dado inválido para logradouro. Verifique se o conteúdo tem ao menos 3 caracteres.");
                entity.AtualizarLogradouro(logradouro);
            }

            if (!string.IsNullOrWhiteSpace(dto.Complemento))
                entity.AdicionarComplemento(dto.Complemento);

            _repository.UpdateEnderecoCliente();
        }

        public async Task Deletar(int id)
        {
            var entity = await _repository.GetEnderecoClienteById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível realizar exclusão");

            _repository.DeleteEnderecoCliente(id);
        }

        public IEnumerable<ResponseEnderecosClientesDTO> ObterPorCidade(string cidade, int pagina, int tamanho)
        {
            var entity = _repository.GetEnderecosClientesByCidade(cidade, pagina, tamanho);

            return entity.Select(ec => new ResponseEnderecosClientesDTO
            {
                IdEndereco = ec.IdEndereco,
                IdCliente = ec.IdCliente,
                IdentificacaoLocal = ec.IdentificacaoLocal,
                Estado = ec.Estado,
                Bairro = ec.Bairro,
                Cep = ec.Cep,
                Cidade = ec.Cidade,
                Complemento = ec.Complemento,
                Logradouro = ec.Logradouro,
                Numero = ec.Numero
            });
        }

        public async Task<IEnumerable<ResponseEnderecosClientesDTO>> ObterPorCliente(int clienteId, int pagina, int tamanho)
        {
            var entity = _repository.GetEnderecosClientesByClienteId(clienteId, pagina, tamanho);

            if (await _crepository.GetClienteById(clienteId) == null)
                    throw new ArgumentException("Cliente não encontrado para o id informado.");

            return entity.Select(ec => new ResponseEnderecosClientesDTO
            {
                IdEndereco = ec.IdEndereco,
                IdCliente = ec.IdCliente,
                IdentificacaoLocal = ec.IdentificacaoLocal,
                Estado = ec.Estado,
                Bairro = ec.Bairro,
                Cep = ec.Cep,
                Cidade = ec.Cidade,
                Complemento = ec.Complemento,
                Logradouro = ec.Logradouro,
                Numero = ec.Numero
            });
        }

        public IEnumerable<ResponseEnderecosClientesDTO> ObterPorEstado(string estado, int pagina, int tamanho)
        {
            var entity = _repository.GetEnderecosClientesByEstado(estado, pagina, tamanho);

            return entity.Select(ec => new ResponseEnderecosClientesDTO
            {
                IdEndereco = ec.IdEndereco,
                IdCliente = ec.IdCliente,
                IdentificacaoLocal = ec.IdentificacaoLocal,
                Estado = ec.Estado,
                Bairro = ec.Bairro,
                Cep = ec.Cep,
                Cidade = ec.Cidade,
                Complemento = ec.Complemento,
                Logradouro = ec.Logradouro,
                Numero = ec.Numero
            });
        }

        public async Task<ResponseEnderecosClientesDTO> ObterPorId(int id)
        {
            var entity = await _repository.GetEnderecoClienteById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado.");

            return new ResponseEnderecosClientesDTO
            {
                IdEndereco = entity.IdEndereco,
                IdCliente = entity.IdCliente,
                IdentificacaoLocal = entity.IdentificacaoLocal,
                Estado = entity.Estado,
                Bairro = entity.Bairro,
                Cep = entity.Cep,
                Cidade = entity.Cidade,
                Complemento = entity.Complemento,
                Logradouro = entity.Logradouro,
                Numero = entity.Numero
            };
        }

        public IEnumerable<ResponseEnderecosClientesDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllEnderecosClientes(pagina, tamanho);

            return entity.Select(ec => new ResponseEnderecosClientesDTO
            {
                IdEndereco = ec.IdEndereco,
                IdCliente = ec.IdCliente,
                IdentificacaoLocal = ec.IdentificacaoLocal,
                Estado = ec.Estado,
                Bairro = ec.Bairro,
                Cep = ec.Cep,
                Cidade = ec.Cidade,
                Complemento = ec.Complemento,
                Logradouro = ec.Logradouro,
                Numero = ec.Numero
            });
        }
    }
}
