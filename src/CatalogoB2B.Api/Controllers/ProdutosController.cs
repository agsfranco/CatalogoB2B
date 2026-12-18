using CatalogoB2B.Application.DTOs.Produtos;
using CatalogoB2B.Application.Interfaces;
using CatalogoB2B.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoB2B.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/produtos")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoService _produtoService;

        public ProdutosController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ProdutoResponseDto?>> ObterPorIdAsync(Guid id)
        {
            var produto = await _produtoService.ObterPorIdAsync(id);
            if (produto is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(produto);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProdutoResponseDto>>> ListarAsync([FromQuery] StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return Ok(await _produtoService.ListarAsync(statusFiltro));
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> AdicionarAsync(AdicionarProdutoDto produtoDto)
        {
            var id = await _produtoService.AdicionarAsync(produtoDto);
            return CreatedAtAction(nameof(ObterPorIdAsync), new { id }, id);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> AtualizarAsync(Guid id, AtualizarProdutoDto produtoDto)
        {
            if (id != produtoDto.Id)
                return BadRequest("O ID da URL difere do ID do corpo da requisição.");

            await _produtoService.AtualizarAsync(produtoDto);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoverAsync(Guid id)
        {
            await _produtoService.RemoverAsync(id);
            return NoContent();
        }

        [HttpPatch("{id:guid}/ativar")]
        public async Task<IActionResult> AtivarAsync(Guid id)
        {
            await _produtoService.AtivarAsync(id);
            return NoContent();
        }

        [HttpPatch("{id:guid}/inativar")]
        public async Task<IActionResult> InativarAsync(Guid id)
        {
            await _produtoService.InativarAsync(id);
            return NoContent();
        }

        [HttpGet("codigo-sku/{codigoSKU}")]
        public async Task<ActionResult<ProdutoResponseDto?>> ObterPorCodigoSKUAsync(string codigoSKU)
        {
            var produto = await _produtoService.ObterPorCodigoSKUAsync(codigoSKU);
            if (produto is null)
            {
                return NotFound();
            }
            return Ok(produto);
        }

        [HttpGet("fornecedor/{fornecedorId:guid}")]
        public async Task<ActionResult<IEnumerable<ProdutoResponseDto>>> ObterPorFornecedorIdAsync(Guid fornecedorId, [FromQuery] StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return Ok(await _produtoService.ObterPorFornecedorIdAsync(fornecedorId,statusFiltro));
        }

        [HttpGet("categoria/{categoriaId:guid}")]
        public async Task<ActionResult<IEnumerable<ProdutoResponseDto>>> ObterPorCategoriaIdAsync(Guid categoriaId, [FromQuery] StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return Ok(await _produtoService.ObterPorCategoriaIdAsync(categoriaId,statusFiltro));
        }
    }
}