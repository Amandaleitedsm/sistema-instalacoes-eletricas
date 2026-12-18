using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IUsuariosRepository
    {
        void AddUser(Usuarios usuario);
        void UpdateUser();
        void DeleteUser(int id);
        IEnumerable<Usuarios> GetAllUsuarios(int pagina, int tamanho);
        Usuarios GetUsuarioById(int id);
        Usuarios GetUsuarioByEmail(string email);
        IEnumerable<Usuarios> GetUsuarioByName(string name);

    }
}
