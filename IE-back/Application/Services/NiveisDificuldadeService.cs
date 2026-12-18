using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;

namespace Application.Services
{
    public class NiveisDificuldadeService : INiveisDificuldadeService
    {
        private readonly INiveisDificuldadeRepository _repository;

        public NiveisDificuldadeService(INiveisDificuldadeRepository repository)
        {
            _repository = repository;
        }

        public void Adicionar(CriarNiveisDificuldadeDTO dto)
        {

            var busca = _repository.GetNivelDificuldadeByNomeNivel(dto.NomeNivel);

            if (dto == null)
                throw new ArgumentException("Nenhum dado enviado. Não foi possível adicionar.");

            if (busca != null)
                throw new ArgumentException("Já existe um nível de dificuldade com esse nome.");

            if (dto.NomeNivel.Length <= 3)
                throw new ArgumentException("Valor inválido para a definição de 'Nome Nivel'. Deve possuir mais de 3 caracteres.");

            var nomeNivel = TextExtensions.FormatarTitulo(dto.NomeNivel);
            var entity = new NiveisDificuldade(nomeNivel);

            if (dto.ValorProfissional.HasValue)
            {
                if (dto.ValorProfissional.Value <= 0)
                    throw new ArgumentException("Valor inválido para 'Valor Profissional'. Deve ser maior que 0.");
                entity.AdicionarValor(dto.ValorProfissional.Value);
            }
            if (dto.ValorAjudante.HasValue)
            {
                if(dto.ValorAjudante.Value <= 0)
                    throw new ArgumentException("Valor inválido para 'Valor Ajudante'. Deve ser maior que 0.");
                entity.AdicionarValor(dto.ValorAjudante.Value, false);
            }

            _repository.AddNivelDificuldade(entity);
        }

        public void Atualizar(int id, AtualizarNiveisDificuldadeDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetNivelDificuldadeById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (dto.ValorProfissional.HasValue)
            {
                if (dto.ValorProfissional.Value <= 0)
                    throw new ArgumentException("Valor inválido para 'Valor Profissional'. Deve ser maior que 0.");
                entity.AdicionarValor(dto.ValorProfissional.Value);
            }

            if (dto.ValorAjudante.HasValue)
            {
                if (dto.ValorAjudante.Value <= 0)
                    throw new ArgumentException("Valor inválido para 'Valor Ajudante'. Deve ser maior que 0.");
                entity.AdicionarValor(dto.ValorAjudante.Value, false);
            }

            _repository.UpdateNivelDificuldade();
        }

        public void Deletar(int id)
        {
            if (_repository.GetNivelDificuldadeById(id) == null) 
                throw new ArgumentException("Registro não encontrado. Não foi possível realizar a exclusão.");

            _repository.DeleteNivelDificuldade(id);
        }

        public ResponseNiveisDificuldadeDTO ObterPorId(int id)
        {
            var entity = _repository.GetNivelDificuldadeById(id);
            if (entity == null) 
                throw new ArgumentException("Registro não encontrado");

            return new ResponseNiveisDificuldadeDTO()
            {
                NomeNivel = entity.NomeNivel,
                ValorAjudante = entity.ValorAjudante,
                ValorProfissional = entity.ValorProfissional,
            };
        }

        public IEnumerable<ResponseNiveisDificuldadeDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllNiveisDificuldade(pagina, tamanho);

            return entity.Select(n => new ResponseNiveisDificuldadeDTO
            {
                NomeNivel = n.NomeNivel,
                ValorProfissional = n.ValorProfissional,
                ValorAjudante = n.ValorAjudante
            });
        }
    }
}
