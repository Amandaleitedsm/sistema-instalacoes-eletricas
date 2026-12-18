using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;

namespace Application.Services
{
    public class CatalogoServicosService : ICatalogoServicosService
    {
        private readonly ICatalogoServicosRepository _repository;
        private readonly INiveisDificuldadeRepository _ndRepository;

        public CatalogoServicosService(ICatalogoServicosRepository repository, INiveisDificuldadeRepository ndRepository)
        {
            _repository = repository;
            _ndRepository = ndRepository;
        }

        public async Task Adicionar(CriarCatalogoServicosDTO dto)
        {
            var busca = await _repository.GetCatalogoServicosByDescription(dto.DescricaoServico);

            if (dto == null || string.IsNullOrWhiteSpace(dto.DescricaoServico))
                throw new ArgumentNullException("Não há dados para serem criados.");
            if (busca != null)
                throw new ArgumentException("Já existe um serviço com esse nome.");
            if (_ndRepository.GetNivelDificuldadeById(dto.IdDificuldade) == null)
                throw new ArgumentException("O nível de dificuldade informado ainda não foi criado.");
            if (dto.DescricaoServico.Length <= 3)
                throw new ArgumentException("A descrição do serviço deve ter mais que 3 caracteres.");

            var descricaoServico = TextExtensions.FormatarTitulo(dto.DescricaoServico);
            var entity = new CatalogoServicos(descricaoServico, dto.IdDificuldade);
            _repository.AddCatalogoServicos(entity);
        }

        public async Task Atualizar(int id, AtualizarCatalogoServicosDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = await _repository.GetCatalogoServicosById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (!string.IsNullOrWhiteSpace(dto.DescricaoServico))
            {
                var descricaoServico = TextExtensions.FormatarTitulo(dto.DescricaoServico);
                var busca = _repository.GetCatalogoServicosByExactDescription(descricaoServico);
                if (busca != null)
                {
                    if (busca.IdServico == id)
                        throw new ArgumentException("A descrição enviada é igual a descrição já salva para o Id informado");
                    throw new ArgumentException("Já existe um serviço com esta descrição.");
                }
                if (dto.DescricaoServico.Length < 3)
                    throw new ArgumentException("A descrição do serviço deve conter ao menos 3 caracteres.");
                entity.AdicionarDescricaoServico(descricaoServico);
            }
            else
            {
                throw new ArgumentException("A descrição do serviço não pode ser nula.");
            }

            _repository.UpdateCatalogoServicos();
        }

        public async Task Deletar(int id)
        {
            if (await _repository.GetCatalogoServicosById(id) == null)
                throw new ArgumentException("Registro não encontrado. Não foi possível realizar exclusão.");

            _repository.DeleteCatalogoServicos(id);
        }

        public async Task<IEnumerable<ResponseResumoServicosDTO>> ObterPorDescricao(string descricao)
        {
            var entity = await _repository.GetCatalogoServicosByDescription(descricao);

            return entity.Select(n => new ResponseResumoServicosDTO
            {
                IdServico = n.IdServico,
                DescricaoServico = n.DescricaoServico,
                IdDificuldade = n.IdDificuldade
            });
        }

        public async Task<ResponseCatalogoServicosDTO> ObterPorId(int id)
        {
            var entity = await _repository.GetCatalogoServicosById(id);
            if (entity == null)
                throw new ArgumentException("Registro não encontrado.");

            return new ResponseCatalogoServicosDTO()
            {
                IdServico = entity.IdServico,
                DescricaoServico = entity.DescricaoServico,
                IdDificuldade = entity.IdDificuldade,
                NivelDificuldade = new ResponseNiveisDificuldadeDTO
                {
                    NomeNivel = entity.NivelDificuldade.NomeNivel,
                    ValorAjudante = entity.NivelDificuldade.ValorAjudante,
                    ValorProfissional = entity.NivelDificuldade.ValorProfissional
                }
            };
        }

        public IEnumerable<ResponseResumoServicosDTO> ObterPorNivelDificuldade(int nivelDficuldade, int pagina, int tamanho)
        {
            var busca = _ndRepository.GetNivelDificuldadeById(nivelDficuldade);
            if (busca == null)
                throw new ArgumentException("Não há nível de dificuldade para o id informado.");
            var entity = _repository.GetCatalogoServicosByNivelDificuldade(nivelDficuldade, pagina, tamanho);
            if (entity == null)
                throw new ArgumentException("Registro não encontrado.");

            return entity.Select(n => new ResponseResumoServicosDTO
            {
                IdServico = n.IdServico,
                DescricaoServico = n.DescricaoServico,
                IdDificuldade = n.IdDificuldade,
            });
        }

        public IEnumerable<ResponseResumoServicosDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllCatalogoServicos(pagina, tamanho);

            return entity.Select(n => new ResponseResumoServicosDTO
            {
                IdServico = n.IdServico,
                DescricaoServico = n.DescricaoServico,
                IdDificuldade = n.IdDificuldade,
            });
        }
    }
}
