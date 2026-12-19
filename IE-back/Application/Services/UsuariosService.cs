using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Utils;
using BCrypt.Net;
using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Application.Services
{
    public class UsuariosService : IUsuariosServices
    {
        private readonly IUsuariosRepository _repository;

        public UsuariosService(IUsuariosRepository repository)
        {
            _repository = repository;
        }

        public void Adicionar(CriarUsuariosDTO dto)
        {
            if(dto == null)
                throw new ArgumentNullException("Não há dados para serem criados.");
            if(!DataValidation.IsValidEmailRegex(dto.Email))
                throw new ArgumentNullException("E-mail inválido para criação.");
            if(dto.Nome.Length < 3)
                throw new ArgumentNullException("Nome inválido para criação.");
            if(!DataValidation.SenhaValida(dto.Senha))
                throw new ArgumentNullException("Senha inválida para criação.");
            if(!Enum.IsDefined<RoleEnum>(dto.Role))
                throw new ArgumentNullException("Role inválido para criação.");

            var senhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha);
            var entity = new Usuarios(dto.Email, senhaHash, dto.Nome, dto.Role);

            _repository.AddUser(entity);
        }

        public void Atualizar(int id, AtualizarUsuariosDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Não há dados para serem criados.");

            var entity = _repository.GetUsuarioById(id);
            if (entity == null)
                throw new ArgumentException("Nenhum registro encontrado. Não foi possível atualizar");

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                if (!DataValidation.IsValidEmailRegex(dto.Email))
                    throw new ArgumentNullException("E-mail inválido para criação.");
                entity.AtualizarEmail(dto.Email);
            }
            if (!string.IsNullOrWhiteSpace(dto.Nome))
            {
                if (dto.Nome.Length < 3)
                    throw new ArgumentNullException("Nome inválido para criação.");
                entity.AtualizarNome(dto.Nome);
            }
            if (!string.IsNullOrWhiteSpace(dto.Senha))
            {
                if (!DataValidation.SenhaValida(dto.Senha))
                    throw new ArgumentNullException("Senha inválida para criação.");
                var senhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha);
                entity.AtualizarSenha(senhaHash);
            }
            
            _repository.UpdateUser();
        }

        public void Deletar(int id)
        {
            var entity = _repository.GetUsuarioById(id);
            if (entity == null)
                throw new ArgumentException("Nenhum registro encontrado. Não foi possível atualizar.");

            _repository.DeleteUser(id);
        }

        public ResponseUsuariosDTO ObterPorEmail(string email)
        {
            var entity = _repository.GetUsuarioByEmail(email);
            if (entity == null)
                throw new ArgumentException("Nenhum registro encontrado.");

            return MapToResponseDTO(entity);
        }

        public ResponseUsuariosDTO ObterPorId(int id)
        {
            var entity = _repository.GetUsuarioById(id);
            if (entity == null)
                throw new ArgumentException("Nenhum registro encontrado.");

            return MapToResponseDTO(entity);
        }

        public IEnumerable<ResponseUsuariosDTO> ObterPorNome(string name)
        {
            var entity = _repository.GetUsuarioByName(name);

            return entity.Select(MapToResponseDTO);
        }

        public IEnumerable<ResponseUsuariosDTO> ObterTodos(int pagina, int tamanho)
        {
            var entity = _repository.GetAllUsuarios(pagina, tamanho);

            return entity.Select(MapToResponseDTO);
        }


        ResponseUsuariosDTO MapToResponseDTO(Usuarios entity)
        {
            return new ResponseUsuariosDTO
            {
                IdUsuario = entity.IdUsuario,
                Email = entity.Email,
                Nome = entity.Nome,
                Role = entity.Role,
            };
        }
    }
}
