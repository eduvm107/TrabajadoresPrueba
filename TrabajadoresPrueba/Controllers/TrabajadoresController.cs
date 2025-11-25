using Microsoft.AspNetCore.Mvc;
using TrabajadoresPrueba.Core.DTOs;
using TrabajadoresPrueba.Core.Interfaces;

namespace TrabajadoresPrueba.Controllers
{
    public class TrabajadoresController : Controller
    {
        private readonly ITrabajadorService _trabajadorService;
        private readonly ILogger<TrabajadoresController> _logger;

        public TrabajadoresController(ITrabajadorService trabajadorService, ILogger<TrabajadoresController> logger)
        {
            _trabajadorService = trabajadorService;
            _logger = logger;
        }

        public async Task<IActionResult> Index(char? sexo)
        {
            try
            {
                var trabajadores = await _trabajadorService.GetAllAsync(sexo);
                ViewBag.FiltroSexo = sexo;
                return View(trabajadores);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de trabajadores");
                TempData["Error"] = "Ocurrió un error al cargar la lista de trabajadores";
                return View(new List<TrabajadorDto>());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return PartialView("_Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrabajadorDto trabajadorDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return PartialView("_Create", trabajadorDto);
                }

                if (await _trabajadorService.ExisteNumeroDocumentoAsync(trabajadorDto.NumeroDocumento))
                {
                    ModelState.AddModelError("NumeroDocumento", "Ya existe un trabajador con ese número de documento");
                    return PartialView("_Create", trabajadorDto);
                }

                await _trabajadorService.CreateAsync(trabajadorDto);
                TempData["Success"] = "Trabajador creado exitosamente";
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear trabajador");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var trabajador = await _trabajadorService.GetByIdAsync(id);
                if (trabajador == null)
                {
                    return NotFound();
                }
                return PartialView("_Edit", trabajador);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener trabajador para editar");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TrabajadorDto trabajadorDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return PartialView("_Edit", trabajadorDto);
                }

                if (await _trabajadorService.ExisteNumeroDocumentoAsync(trabajadorDto.NumeroDocumento, trabajadorDto.Id))
                {
                    ModelState.AddModelError("NumeroDocumento", "Ya existe otro trabajador con ese número de documento");
                    return PartialView("_Edit", trabajadorDto);
                }

                await _trabajadorService.UpdateAsync(trabajadorDto);
                TempData["Success"] = "Trabajador actualizado exitosamente";
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar trabajador");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var trabajador = await _trabajadorService.GetByIdAsync(id);
                if (trabajador == null)
                {
                    return NotFound();
                }
                return PartialView("_Delete", trabajador);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener trabajador para eliminar");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _trabajadorService.DeleteAsync(id);
                TempData["Success"] = "Trabajador eliminado exitosamente";
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar trabajador");
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
