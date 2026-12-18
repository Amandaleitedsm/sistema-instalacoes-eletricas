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
    public class CatalogoMateriaisService : ICatalogoMateriaisService
    {
        private readonly ICatalogoMateriaisRepository _repository;
        private readonly ICategoriaMateriaisRepository _cmRepository;

        public CatalogoMateriaisService(ICatalogoMateriaisRepository repository, ICategoriaMateriaisRepository cmRepository)
        {
            _repository = repository;
            _cmRepository = cmRepository;
        }

        public async Task Adicionar(CriarCatalogoMateriaisDTO dto, string webRootPath)
        {
            if (dto == null)
                throw new ArgumentException("Não há dados para serem criados.");

            if (string.IsNullOrWhiteSpace(dto.DescricaoMaterial) || dto.DescricaoMaterial.Length < 3)
                throw new ArgumentException("A descrição informada é inválida, deve conter ao menos três caracteres.");

            if (dto.PrecoUnitario <= 0)
                throw new ArgumentException("O preço unitário deve ser maior que zero.");

            if (!Enum.IsDefined(typeof(UnidadeMedidaEnum), dto.UnidadeMedida) || dto.UnidadeMedida == 0)
                throw new ArgumentException("A unidade de medida informada é inválida.");

            if (_cmRepository.GetCategoriaMateriaisById(dto.IdCategoria) == null)
                throw new KeyNotFoundException("Não há categoria com este ID. Não foi possível cadastrar.");

            if (dto.QuantidadeMinimaAtacado.HasValue ^ dto.PrecoAtacado.HasValue)
            {
                throw new ArgumentException("Para definir o atacado, informe tanto a quantidade mínima quanto o preço de atacado.");
            }

            if (dto.PrecoAtacado.HasValue && dto.PrecoAtacado.Value <= 0)
                throw new ArgumentException("O preço de atacado deve ser maior que zero.");

            if (dto.QuantidadeMinimaAtacado.HasValue && dto.QuantidadeMinimaAtacado.Value <= 0)
                throw new ArgumentException("A quantidade mínima de atacado deve ser maior que zero.");

            var descricaoMaterialFormatada = TextExtensions.FormatarTitulo(dto.DescricaoMaterial);

            var busca = _repository.GetCatalogoMateriaisByExactName(descricaoMaterialFormatada);
            if (busca != null)
            {
                throw new ArgumentException("Já existe um material cadastrado com este nome.");
            }


            var entity = new CatalogoMateriais(
                descricaoMaterialFormatada,
                dto.IdCategoria,
                dto.UnidadeMedida,
                dto.PrecoUnitario
            );

            string caminhoFotoBanco = null;
            if (dto.UrlFoto != null && dto.UrlFoto.Length > 0)
            {
                var nomeUnico = Guid.NewGuid().ToString() + Path.GetExtension(dto.UrlFoto.FileName);
                var pastaDestino = Path.Combine(webRootPath, "uploads", "materiais");

                if (!Directory.Exists(pastaDestino))
                    Directory.CreateDirectory(pastaDestino);

                var caminhoCompleto = Path.Combine(pastaDestino, nomeUnico);

                using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    await dto.UrlFoto.CopyToAsync(stream);
                }

                caminhoFotoBanco = $"uploads/materiais/{nomeUnico}";

                entity.AtualizarUrlFoto(caminhoFotoBanco);
            }
            if (dto.QuantidadeMinimaAtacado.HasValue && dto.PrecoAtacado.HasValue)
            {
                entity.AdicionarAtacado(dto.QuantidadeMinimaAtacado.Value, dto.PrecoAtacado.Value);
            }
            _repository.AddCatalogoMateriais(entity);
        }

        public async Task Atualizar(int id, AtualizarCatalogoMateriaisDTO dto, string webRootPath)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Não há dados para serem atualizados.");

            var entity = await _repository.GetCatalogoMateriaisById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado. Não foi possível atualizar.");

            if (dto.IdCategoria.HasValue)
            {
                if (_cmRepository.GetCategoriaMateriaisById(dto.IdCategoria.Value) == null)
                    throw new KeyNotFoundException("Não há categoria com este ID. Não foi possível atualizar.");
                entity.AtualizarIdCategoria(dto.IdCategoria.Value);
            }

            if (!string.IsNullOrEmpty(dto.DescricaoMaterial))
            {
                var descricaoMaterial = TextExtensions.FormatarTitulo(dto.DescricaoMaterial);
                var busca = _repository.GetCatalogoMateriaisByExactName(descricaoMaterial);
                if (busca != null)
                {
                    if (busca.IdMaterial == id)
                        throw new ArgumentException("A descrição enviada é igual a descrição já salva para o Id informado");
                    throw new ArgumentException("Já existe um serviço com este nome.");
                }
                if (dto.DescricaoMaterial.Length < 3)
                    throw new ArgumentException("A descrição do material deve conter ao menos 3 caracteres.");
                entity.AtualizarDescricao(dto.DescricaoMaterial);
            }

            if (dto.UnidadeMedida.HasValue)
            {
                if (dto.UnidadeMedida.Value == 0 || !Enum.IsDefined<UnidadeMedidaEnum>(dto.UnidadeMedida.Value))
                    throw new ArgumentException("A unidade de medida informada é inválida.");
                entity.AtualizarUnidadeMedida(dto.UnidadeMedida.Value);
            }

            if (dto.PrecoAtacado.HasValue)
            {
                if (dto.PrecoAtacado.Value < 0)
                    throw new ArgumentException("O preço de atacado não pode ser negativo.");
                entity.AtualizarPrecoAtacado(dto.PrecoAtacado.Value);
            }

            if (dto.QuantidadeMinimaAtacado.HasValue)
            {
                if (dto.QuantidadeMinimaAtacado.Value < 0)
                    throw new ArgumentException("A quantidade mínima de atacado não pode ser negativa.");
                entity.AtualizarQuantidadeMinimaAtacado(dto.QuantidadeMinimaAtacado.Value);
            }

            if (dto.PrecoUnitario.HasValue)
            {
                if (dto.PrecoUnitario.Value < 0)
                    throw new ArgumentException("O preço unitário não pode ser negativo.");
                entity.AtualizarPrecoUnitario(dto.PrecoUnitario.Value);
            }

            if (!string.IsNullOrEmpty(dto.DescricaoMaterial))
            {
                var descricaoMaterial = TextExtensions.FormatarTitulo(dto.DescricaoMaterial);
                var busca = _repository.GetCatalogoMateriaisByExactName(descricaoMaterial);
                if (busca != null)
                {
                    if (busca.IdMaterial == id)
                        throw new ArgumentException("A descrição enviada é igual a descrição já salva para o Id informado");
                    throw new ArgumentException("Já existe um serviço com este nome.");
                }
                if (dto.DescricaoMaterial.Length < 3)
                    throw new ArgumentException("A descrição do material deve conter ao menos 3 caracteres.");
                entity.AtualizarDescricao(dto.DescricaoMaterial);
            }

            string caminhoFotoBanco = entity.UrlFoto;

            if (dto.UrlFoto != null && dto.UrlFoto.Length > 0)
            {
                if (!string.IsNullOrEmpty(entity.UrlFoto))
                {
                    var caminhoAntigoCompleto = Path.Combine(webRootPath, entity.UrlFoto);
                    if (File.Exists(caminhoAntigoCompleto))
                    {
                        File.Delete(caminhoAntigoCompleto); 
                    }
                }

                var nomeUnico = Guid.NewGuid().ToString() + Path.GetExtension(dto.UrlFoto.FileName);
                var pastaDestino = Path.Combine(webRootPath, "uploads", "materiais");

                if (!Directory.Exists(pastaDestino))
                    Directory.CreateDirectory(pastaDestino);

                var caminhoCompleto = Path.Combine(pastaDestino, nomeUnico);

                using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    await dto.UrlFoto.CopyToAsync(stream);
                }

                caminhoFotoBanco = $"uploads/materiais/{nomeUnico}";

                entity.AtualizarUrlFoto(caminhoFotoBanco);
            }

            _repository.UpdateCatalogoMateriais();
        }

        public async Task Delete(int id)
        {
            if (await _repository.GetCatalogoMateriaisById(id) == null)
                throw new Exception("Registro não encontrado.");

            _repository.DeleteCatalogoMateriais(id);
        }

        public IEnumerable<ResponseCatalogoMateriaisDTO> ObterPorCategoria(int idCategoria, int pagina, int tamanho)
        {
            var entity = _repository.GetCatalogoMateriaisByCategory(idCategoria, pagina, tamanho);

            return entity.Select(n => new ResponseCatalogoMateriaisDTO
            {
                IdMaterial = n.IdMaterial,
                IdCategoria = n.IdCategoria,
                DescricaoMaterial = n.DescricaoMaterial,
                UnidadeMedida = n.UnidadeMedida,
                PrecoUnitario = n.PrecoUnitario,
                QuantidadeMinimaAtacado = n.QuantidadeMinimaAtacado,
                PrecoAtacado = n.PrecoAtacado,
                UrlFoto = n.UrlFoto
            }).ToList();
        }

        public async Task<ResponseCatalogoMateriaisDTO> ObterPorId(int id)
        {
            var entity = await _repository.GetCatalogoMateriaisById(id);

            if (entity == null)
                throw new KeyNotFoundException("Registro não encontrado.");

            return new ResponseCatalogoMateriaisDTO
            {
                IdMaterial = entity.IdMaterial,
                IdCategoria = entity.IdCategoria,
                DescricaoMaterial = entity.DescricaoMaterial,
                UnidadeMedida = entity.UnidadeMedida,
                PrecoUnitario = entity.PrecoUnitario,
                QuantidadeMinimaAtacado = entity.QuantidadeMinimaAtacado,
                PrecoAtacado = entity.PrecoAtacado,
                UrlFoto = entity.UrlFoto,
                Categoria = new ResponseResumoCategoriaMateriaisDTO
                {
                    IdCategoria = entity.Categoria.IdCategoria,
                    NomeCategoria = entity.Categoria.NomeCategoria
                }
            };
        }

        public IEnumerable<ResponseResumoCatalogoMateriaisDTO> ObterPorNome(string name)
        {
            var entity = _repository.GetCatalogoMateriaisByName(name);

            return entity.Select(cm => new ResponseResumoCatalogoMateriaisDTO
            {
                IdMaterial = cm.IdMaterial,
                IdCategoria = cm.IdCategoria,
                DescricaoMaterial = cm.DescricaoMaterial,
                UnidadeMedida = cm.UnidadeMedida,
                PrecoUnitario = cm.PrecoUnitario,
                QuantidadeMinimaAtacado = cm.QuantidadeMinimaAtacado,
                PrecoAtacado = cm.PrecoAtacado,
                UrlFoto = cm.UrlFoto
            });
        }

        public IEnumerable<ResponseResumoCatalogoMateriaisDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllCatalogoMateriais(pagina, tamanho);

            return entity.Select(cm => new ResponseResumoCatalogoMateriaisDTO
            {
                IdMaterial = cm.IdMaterial,
                IdCategoria = cm.IdCategoria,
                DescricaoMaterial = cm.DescricaoMaterial,
                UnidadeMedida = cm.UnidadeMedida,
                PrecoUnitario = cm.PrecoUnitario,
                QuantidadeMinimaAtacado = cm.QuantidadeMinimaAtacado,
                PrecoAtacado = cm.PrecoAtacado,
                UrlFoto = cm.UrlFoto
            });
        }
    }
}
