using Application.Interfaces.Repositories;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class UsuariosRepository : IUsuariosRepository
    {
        private readonly AppDbContext _appDbContext;

        public UsuariosRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddUser(Usuarios usuario)
        {
            _appDbContext.Usuarios.Add(usuario);
            _appDbContext.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var entity = _appDbContext.Usuarios.Find(id);
            if (entity != null)
            {
                _appDbContext.Usuarios.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        public IEnumerable<Usuarios> GetAllUsuarios(int pagina, int tamanho)
        {
            return _appDbContext.Usuarios
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToList();
        }

        public Usuarios GetUsuarioByEmail(string email)
        {
            return _appDbContext.Usuarios.FirstOrDefault(u => u.Email == email);
        }

        public Usuarios GetUsuarioById(int id)
        {
            return _appDbContext.Usuarios.Find(id);
        }

        public IEnumerable<Usuarios> GetUsuarioByName(string name)
        {
            return _appDbContext.Usuarios.Where(u => u.Nome == name).ToList();
        }

        public void UpdateUser()
        {
            _appDbContext.SaveChanges();
        }
    }
}
