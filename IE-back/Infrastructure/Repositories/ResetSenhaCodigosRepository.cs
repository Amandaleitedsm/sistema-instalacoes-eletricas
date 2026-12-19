using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ResetSenhaCodigosRepository : IResetSenhaCodigosRepository
    {
        private readonly AppDbContext _context;

        public ResetSenhaCodigosRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(ResetSenhaCodigos codigo)
        {
            await _context.ResetSenhaCodigos.AddAsync(codigo);
            await _context.SaveChangesAsync();
        }

        public async Task<ResetSenhaCodigos?> ObterUltimoAtivoPorUsuarioAsync(int usuarioId)
        {
            return await _context.ResetSenhaCodigos
                .Where(r => r.UsuarioId == usuarioId && !r.Usado)
                .OrderByDescending(r => r.CriadoEm)
                .FirstOrDefaultAsync();
        }

        public async Task InvalidarCodigosAnterioresAsync(int usuarioId)
        {
            var pendentes = await _context.ResetSenhaCodigos
                .Where(r => r.UsuarioId == usuarioId && !r.Usado)
                .ToListAsync();

            if (pendentes.Count == 0)
                return;

            foreach (var item in pendentes)
                item.MarcarComoUsado();

            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(ResetSenhaCodigos codigo)
        {
            _context.ResetSenhaCodigos.Update(codigo);
            await _context.SaveChangesAsync();
        }
    }
}