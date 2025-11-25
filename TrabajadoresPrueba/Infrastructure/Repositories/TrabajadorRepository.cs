using Microsoft.EntityFrameworkCore;
using TrabajadoresPrueba.Core.Entities;
using TrabajadoresPrueba.Core.Interfaces;
using TrabajadoresPrueba.Infrastructure.Data;

namespace TrabajadoresPrueba.Infrastructure.Repositories
{
    public class TrabajadorRepository : ITrabajadorRepository
    {
        private readonly AppDbContext _context;

        public TrabajadorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Trabajador>> GetAllAsync(char? sexo = null)
        {
            var query = _context.Trabajadores.AsQueryable();

            if (sexo.HasValue)
            {
                string sexoStr = sexo.Value.ToString();
                query = query.Where(t => t.Sexo == sexoStr);
            }

            return await query
                .OrderBy(t => t.Apellidos)
                .ThenBy(t => t.Nombres)
                .ToListAsync();
        }

        public async Task<Trabajador?> GetByIdAsync(int id)
        {
            return await _context.Trabajadores.FindAsync(id);
        }

        public async Task<Trabajador> AddAsync(Trabajador trabajador)
        {
            _context.Trabajadores.Add(trabajador);
            await _context.SaveChangesAsync();
            return trabajador;
        }

        public async Task UpdateAsync(Trabajador trabajador)
        {
            _context.Entry(trabajador).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var trabajador = await GetByIdAsync(id);
            if (trabajador != null)
            {
                _context.Trabajadores.Remove(trabajador);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExisteNumeroDocumentoAsync(string numeroDocumento, int? idExcluir = null)
        {
            var query = _context.Trabajadores.Where(t => t.NumeroDocumento == numeroDocumento);

            if (idExcluir.HasValue)
            {
                query = query.Where(t => t.Id != idExcluir.Value);
            }

            return await query.AnyAsync();
        }
    }
}
