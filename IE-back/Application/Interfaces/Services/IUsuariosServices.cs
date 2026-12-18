using Application.DTO.Create;
using Application.DTO.Response;
using Application.DTO.Update;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface IUsuariosServices
    {
        void Adicionar (CriarUsuariosDTO dto);
        void Atualizar(int id, AtualizarUsuariosDTO dto);
        void Deletar(int id);
        IEnumerable<ResponseUsuariosDTO> ObterTodos(int pagina, int tamanho);
        ResponseUsuariosDTO ObterPorId(int id);
        ResponseUsuariosDTO ObterPorEmail(string email);
        IEnumerable<ResponseUsuariosDTO> ObterPorNome(string name);
    }
}
