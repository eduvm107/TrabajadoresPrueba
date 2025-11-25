using TrabajadoresPrueba.Core.DTOs;

namespace TrabajadoresPrueba.Core.Interfaces
{
    public interface ITrabajadorService
    {
        Task<IEnumerable<TrabajadorDto>> GetAllAsync(char? sexo = null);
        Task<TrabajadorDto?> GetByIdAsync(int id);
        Task<TrabajadorDto> CreateAsync(TrabajadorDto trabajadorDto);
        Task UpdateAsync(TrabajadorDto trabajadorDto);
        Task DeleteAsync(int id);
        Task<bool> ExisteNumeroDocumentoAsync(string numeroDocumento, int? idExcluir = null);
    }
}
