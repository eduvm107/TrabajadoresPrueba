using TrabajadoresPrueba.Core.Entities;

namespace TrabajadoresPrueba.Core.Interfaces
{
    public interface ITrabajadorRepository
    {
        Task<IEnumerable<Trabajador>> GetAllAsync(char? sexo = null);
        Task<Trabajador?> GetByIdAsync(int id);
        Task<Trabajador> AddAsync(Trabajador trabajador);
        Task UpdateAsync(Trabajador trabajador);
        Task DeleteAsync(int id);
        Task<bool> ExisteNumeroDocumentoAsync(string numeroDocumento, int? idExcluir = null);
    }
}
