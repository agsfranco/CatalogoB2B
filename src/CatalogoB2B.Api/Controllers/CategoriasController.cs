using CatalogoB2B.Application.DTOs.Categorias;
using CatalogoB2B.Application.Interfaces;
using CatalogoB2B.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoB2B.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/categorias")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CategoriaResponseDto?>> ObterPorIdAsync(Guid id)
        {
            var categoria = await _categoriaService.ObterPorIdAsync(id);
            if (categoria is null)
            {
                return NotFound();
            }
            return Ok(categoria);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> Listar([FromQuery] StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return Ok(await _categoriaService.ListarAsync(statusFiltro));
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> AdicionarAsync(AdicionarCategoriaDto categoriaDto)
        {
            var id = await _categoriaService.AdicionarAsync(categoriaDto);
            return CreatedAtAction(nameof(ObterPorIdAsync), new { id }, id);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> AtualizarAsync(Guid id, AtualizarCategoriaDto categoriaDto)
        {
            if (id != categoriaDto.Id) 
                return BadRequest("O ID da URL difere do ID do corpo da requisição.");

            await _categoriaService.AtualizarAsync(categoriaDto);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoverAsync(Guid id)
        {
            await _categoriaService.RemoverAsync(id);
            return NoContent();
        }

        [HttpPatch("{id:guid}/ativar")]
        public async Task<IActionResult> AtivarAsync(Guid id)
        {
            await _categoriaService.AtivarAsync(id);
            return NoContent();
        }

        [HttpPatch("{id:guid}/inativar")]
        public async Task<IActionResult> InativarAsync(Guid id)
        {
            await _categoriaService.InativarAsync(id);
            return NoContent();
        }
    }
}