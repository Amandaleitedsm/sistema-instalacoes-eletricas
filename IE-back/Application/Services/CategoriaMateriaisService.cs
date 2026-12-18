using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;

namespace Application.Services
{
    public class CategoriaMateriaisService : ICategoriaMateriaisService
    {
        private readonly ICategoriaMateriaisRepository _repository;

        public CategoriaMateriaisService(ICategoriaMateriaisRepository repository)
        {
            _repository = repository;
        }

        public void Adicionar(CriarCategoriaMateriaisDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.NomeCategoria))
                throw new ArgumentNullException("Dados vazios ou em branco. Não foi possível criar.");
            var busca = _repository.GetCategoriaMateriaisByExactName(dto.NomeCategoria);
            if (busca != null)
                throw new ArgumentException("Já existe um serviço com este nome.");
            if (dto.NomeCategoria.Length < 3)
                throw new ArgumentException("O nome da categoria deve conter ao menos 3 caracteres.");
            var nomeCategoria = TextExtensions.FormatarTitulo(dto.NomeCategoria);
            var entity = new CategoriaMateriais(nomeCategoria);

            _repository.AddCategoriaMateriais(entity);
        }

        public void Atualizar(int id, AtualizarCategoriaMateriaisDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetCategoriaMateriaisById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (!string.IsNullOrWhiteSpace(dto.NomeCategoria))
            {
                var nomeCategoria = TextExtensions.FormatarTitulo(dto.NomeCategoria);
                var busca = _repository.GetCategoriaMateriaisByExactName(nomeCategoria);
                if (busca != null)
                {
                    if (busca.IdCategoria == id)
                        throw new ArgumentException("O nome enviado é igual ao nome já salvo para o Id informado");
                    throw new ArgumentException("Já existe um serviço com este nome.");
                }
                if (dto.NomeCategoria.Length < 3)
                    throw new ArgumentException("O nome da categoria deve conter ao menos 3 caracteres.");
                entity.AdicionarNomeCategoria(nomeCategoria);
            } else
            {
                throw new ArgumentException("A descrição do serviço não pode ser nula.");
            }

            _repository.UpdateCategoriaMateriais();
        }

        public void Delete(int id)
        {
            if (_repository.GetCategoriaMateriaisById(id) == null)
                throw new Exception("Registro não encontrado. Não foi possível realizar a exclusão.");

            _repository.DeleteCategoriaMateriais(id);
        }

        public ResponseCategoriaMateriaisDTO ObterPorId(int id)
        {
            var entity = _repository.GetCategoriaMateriaisById(id);
            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return new ResponseCategoriaMateriaisDTO
            {
                NomeCategoria = entity.NomeCategoria,
                IdCategoria = entity.IdCategoria
            };
        }

        public IEnumerable<ResponseCategoriaMateriaisDTO> ObterPorNome(string nome)
        {
            var entity = _repository.GetCategoriaMateriaisByName(nome);
            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return entity.Select(n => new ResponseCategoriaMateriaisDTO
            {
                NomeCategoria = n.NomeCategoria,
                IdCategoria = n.IdCategoria
            });
        }

        public IEnumerable<ResponseCategoriaMateriaisDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllCategoriaMateriais(pagina, tamanho);
            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return entity.Select(n => new ResponseCategoriaMateriaisDTO
            {
                NomeCategoria = n.NomeCategoria,
                IdCategoria = n.IdCategoria
            });
        }
    }
}
