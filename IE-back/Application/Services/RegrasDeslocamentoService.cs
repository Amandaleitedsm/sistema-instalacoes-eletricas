using Application.DTO.Create;
using Application.DTO.Response.Resumo;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using Domain.Entities;

namespace Application.Services
{
    public class RegrasDeslocamentoService : IRegrasDeslocamentoService
    {
        private readonly IRegrasDeslocamentoRepository _repository;

        public RegrasDeslocamentoService(IRegrasDeslocamentoRepository repository)
        {
            _repository = repository;
        }

        public void Adicionar(CriarRegrasDeslocamentoDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Não há dados para serem adicionados");
            var nomeRegra = TextExtensions.FormatarTitulo(dto.NomeRegra);
            if (string.IsNullOrWhiteSpace(dto.NomeRegra) || dto.NomeRegra.Length < 3)
                throw new ArgumentException("Dado inválido para nome da regra. Verifique se o conteúdo tem ao menos 3 caracteres");
            if (dto.ValorKmAdicional <= 0)
                throw new ArgumentException("O valor do KM adicional não pode ser negativo ou nulo.");
            if (dto.FranquiaKmBase < 0)
                throw new ArgumentException("A franquia de KM base não pode ser negativa.");
            if (dto.ValorTaxaBase < 0)
                throw new ArgumentException("O valor da taxa base não pode ser negativo.");

            var entity = new RegrasDeslocamento(nomeRegra, 
                dto.FranquiaKmBase, 
                dto.ValorKmAdicional, 
                dto.ValorTaxaBase, 
                dto.CobrarIdaEVolta
            );
            if (dto.FranquiaKmIsento.HasValue)
            {
                if (dto.FranquiaKmIsento.Value < 0)
                    throw new ArgumentException("A franquia de KM isento não pode ser negativa.");
                entity.AdicionarKmIsento(dto.FranquiaKmIsento.Value);
            }

            _repository.AddRegrasDeslocamento(entity);
        }

        public void Atualizar(int id, AtualizarRegrasDeslocamentoDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = _repository.GetRegrasDeslocamentoById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (!string.IsNullOrWhiteSpace(dto.NomeRegra))
            {
                var nomeRegra = TextExtensions.FormatarTitulo(dto.NomeRegra);
                if (nomeRegra.Length < 3)
                    throw new ArgumentException("Dado inválido para nome da regra. Verifique se o conteúdo tem ao menos 3 caracteres");
                entity.AtualizarNomeRegra(nomeRegra);
            }

            if (dto.FranquiaKmBase.HasValue)
            {
                if (dto.FranquiaKmBase.Value < 0)
                    throw new ArgumentException("A franquia de KM base não pode ser negativa.");
                entity.AtualizarKmBase(dto.FranquiaKmBase.Value);
            }

            if (dto.FranquiaKmIsento.HasValue)
            {
                if (dto.FranquiaKmIsento.Value < 0)
                    throw new ArgumentException("A franquia de KM isento não pode ser negativa.");
                entity.AdicionarKmIsento(dto.FranquiaKmIsento.Value);
            }

            if (dto.ValorTaxaBase.HasValue)
            {
                if (dto.ValorTaxaBase.Value < 0)
                    throw new ArgumentException("O valor da taxa base não pode ser negativo.");
                entity.AtualizarValorTaxaBase(dto.ValorTaxaBase.Value);
            }

            if (dto.ValorKmAdicional.HasValue)
            {
                if (dto.ValorKmAdicional.Value <= 0)
                    throw new ArgumentException("O valor do KM adicional não pode ser negativo ou nulo.");
                entity.AtualizarValorKmAdicional(dto.ValorKmAdicional.Value);
            }

            if (dto.CobrarIdaEVolta.HasValue)
                entity.AtualizarCobrarIdaEVolta();

            _repository.UpdateRegrasDeslocamento();
        }

        public void Deletar(int id)
        {
            var entity = _repository.GetRegrasDeslocamentoById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado. Não foi possível realizar exclusão");

            _repository.DeleteRegrasDeslocamento(id);
        }

        public ResponseRegrasDeslocamentoDTO ObterPorId(int id)
        {
            var entity = _repository.GetRegrasDeslocamentoById(id);

            if (entity == null)
                throw new Exception("Registro não encontrado.");

            return new ResponseRegrasDeslocamentoDTO
            {
                IdRegra = entity.IdRegra,
                NomeRegra = entity.NomeRegra,
                FranquiaKmIsento = entity.FranquiaKmIsento,
                FranquiaKmBase = entity.FranquiaKmBase,
                ValorTaxaBase = entity.ValorTaxaBase,
                ValorKmAdicional = entity.ValorKmAdicional,
                CobrarIdaEVolta = entity.CobrarIdaEVolta
            };
        }

        public IEnumerable<ResponseRegrasDeslocamentoDTO> ObterPorKmBase(int kmBase, int pagina, int tamanho)
        {
            var entity = _repository.GetRegrasDeslocamentoByKmBase(kmBase, pagina, tamanho);

            return entity.Select(rd => new ResponseRegrasDeslocamentoDTO
            {
                IdRegra = rd.IdRegra,
                NomeRegra = rd.NomeRegra,
                FranquiaKmIsento = rd.FranquiaKmIsento,
                FranquiaKmBase = rd.FranquiaKmBase,
                ValorTaxaBase = rd.ValorTaxaBase,
                ValorKmAdicional = rd.ValorKmAdicional,
                CobrarIdaEVolta = rd.CobrarIdaEVolta
            });
        }

        public IEnumerable<ResponseRegrasDeslocamentoDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllRegrasDeslocamento(pagina, tamanho);

            return entity.Select(rd => new ResponseRegrasDeslocamentoDTO
            {
                IdRegra = rd.IdRegra,
                NomeRegra = rd.NomeRegra,
                FranquiaKmIsento = rd.FranquiaKmIsento,
                FranquiaKmBase = rd.FranquiaKmBase,
                ValorTaxaBase = rd.ValorTaxaBase,
                ValorKmAdicional = rd.ValorKmAdicional,
                CobrarIdaEVolta = rd.CobrarIdaEVolta
            });
        }
    }
}
