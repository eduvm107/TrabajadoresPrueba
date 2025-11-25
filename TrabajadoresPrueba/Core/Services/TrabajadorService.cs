using TrabajadoresPrueba.Core.DTOs;
using TrabajadoresPrueba.Core.Entities;
using TrabajadoresPrueba.Core.Interfaces;

namespace TrabajadoresPrueba.Core.Services
{
    public class TrabajadorService : ITrabajadorService
    {
        private readonly ITrabajadorRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public TrabajadorService(ITrabajadorRepository repository, IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }

        public async Task<IEnumerable<TrabajadorDto>> GetAllAsync(char? sexo = null)
        {
            var trabajadores = await _repository.GetAllAsync(sexo);
            return trabajadores.Select(MapToDto);
        }

        public async Task<TrabajadorDto?> GetByIdAsync(int id)
        {
            var trabajador = await _repository.GetByIdAsync(id);
            return trabajador != null ? MapToDto(trabajador) : null;
        }

        public async Task<TrabajadorDto> CreateAsync(TrabajadorDto trabajadorDto)
        {
            if (await _repository.ExisteNumeroDocumentoAsync(trabajadorDto.NumeroDocumento))
            {
                throw new InvalidOperationException("Ya existe un trabajador con ese número de documento");
            }

            var trabajador = MapToEntity(trabajadorDto);

            if (trabajadorDto.FotoArchivo != null)
            {
                trabajador.Foto = await GuardarFotoAsync(trabajadorDto.FotoArchivo);
            }

            var trabajadorCreado = await _repository.AddAsync(trabajador);
            return MapToDto(trabajadorCreado);
        }

        public async Task UpdateAsync(TrabajadorDto trabajadorDto)
        {
            if (await _repository.ExisteNumeroDocumentoAsync(trabajadorDto.NumeroDocumento, trabajadorDto.Id))
            {
                throw new InvalidOperationException("Ya existe otro trabajador con ese número de documento");
            }

            var trabajadorExistente = await _repository.GetByIdAsync(trabajadorDto.Id);
            if (trabajadorExistente == null)
            {
                throw new KeyNotFoundException("Trabajador no encontrado");
            }

            string? fotoAnterior = trabajadorExistente.Foto;

            trabajadorExistente.Nombres = trabajadorDto.Nombres;
            trabajadorExistente.Apellidos = trabajadorDto.Apellidos;
            trabajadorExistente.TipoDocumento = trabajadorDto.TipoDocumento;
            trabajadorExistente.NumeroDocumento = trabajadorDto.NumeroDocumento;
            trabajadorExistente.Sexo = trabajadorDto.Sexo;
            trabajadorExistente.FechaNacimiento = trabajadorDto.FechaNacimiento;
            trabajadorExistente.Direccion = trabajadorDto.Direccion;

            if (trabajadorDto.FotoArchivo != null)
            {
                trabajadorExistente.Foto = await GuardarFotoAsync(trabajadorDto.FotoArchivo);

                if (!string.IsNullOrEmpty(fotoAnterior))
                {
                    EliminarFoto(fotoAnterior);
                }
            }

            await _repository.UpdateAsync(trabajadorExistente);
        }

        public async Task DeleteAsync(int id)
        {
            var trabajador = await _repository.GetByIdAsync(id);
            if (trabajador != null && !string.IsNullOrEmpty(trabajador.Foto))
            {
                EliminarFoto(trabajador.Foto);
            }

            await _repository.DeleteAsync(id);
        }

        public async Task<bool> ExisteNumeroDocumentoAsync(string numeroDocumento, int? idExcluir = null)
        {
            return await _repository.ExisteNumeroDocumentoAsync(numeroDocumento, idExcluir);
        }

        private async Task<string> GuardarFotoAsync(IFormFile foto)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "fotos");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var extension = Path.GetExtension(foto.FileName);
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var rutaCompleta = Path.Combine(uploadsFolder, nombreArchivo);

            using (var fileStream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await foto.CopyToAsync(fileStream);
            }

            return $"/uploads/fotos/{nombreArchivo}";
        }

        private void EliminarFoto(string rutaFoto)
        {
            try
            {
                var rutaCompleta = Path.Combine(_environment.WebRootPath, rutaFoto.TrimStart('/').Replace("/", "\\"));
                if (File.Exists(rutaCompleta))
                {
                    File.Delete(rutaCompleta);
                }
            }
            catch
            {
                // Log error but don't fail the operation
            }
        }

        private TrabajadorDto MapToDto(Trabajador trabajador)
        {
            return new TrabajadorDto
            {
                Id = trabajador.Id,
                Nombres = trabajador.Nombres,
                Apellidos = trabajador.Apellidos,
                TipoDocumento = trabajador.TipoDocumento,
                NumeroDocumento = trabajador.NumeroDocumento,
                Sexo = trabajador.Sexo,
                FechaNacimiento = trabajador.FechaNacimiento,
                Foto = trabajador.Foto,
                Direccion = trabajador.Direccion,
                NombreCompleto = trabajador.NombreCompleto,
                Edad = trabajador.Edad
            };
        }

        private Trabajador MapToEntity(TrabajadorDto dto)
        {
            return new Trabajador
            {
                Id = dto.Id,
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                TipoDocumento = dto.TipoDocumento,
                NumeroDocumento = dto.NumeroDocumento,
                Sexo = dto.Sexo,
                FechaNacimiento = dto.FechaNacimiento,
                Foto = dto.Foto,
                Direccion = dto.Direccion
            };
        }
    }
}
