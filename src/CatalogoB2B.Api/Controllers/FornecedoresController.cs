using CatalogoB2B.Application.DTOs.Enderecos;
using CatalogoB2B.Application.DTOs.Fornecedores;
using CatalogoB2B.Application.Interfaces;
using CatalogoB2B.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoB2B.Api.Controllers
{
    [ApiController]
    [Route("api/fornecedores")]
    public class FornecedoresController : ControllerBase
    {
        private readonly IFornecedorService _fornecedorService;

        public FornecedoresController(IFornecedorService fornecedorService)
        {
            _fornecedorService = fornecedorService;
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<FornecedorResponseDto?>> ObterPorIdAsync(Guid id)
        {
            var fornecedor = await _fornecedorService.ObterPorIdAsync(id);
            if (fornecedor is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(fornecedor);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FornecedorResponseDto>>> ListarAsync([FromQuery] StatusFiltro statusFiltro = StatusFiltro.Ativos)
        {
            return Ok(await _fornecedorService.ListarAsync(statusFiltro));
        }
        
        [HttpPost]
        public async Task<ActionResult<Guid>> AdicionarAsync(AdicionarFornecedorDto fornecedorDto)
        {
            var id = await _fornecedorService.AdicionarAsync(fornecedorDto);
            return CreatedAtAction(nameof(ObterPorIdAsync), new { id }, id);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> AtualizarAsync(Guid id, AtualizarFornecedorDto fornecedorDto)
        {
            if (id != fornecedorDto.Id) 
                return BadRequest("O ID da URL difere do ID do corpo da requisição.");

            await _fornecedorService.AtualizarAsync(fornecedorDto);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoverAsync(Guid id)
        {
            await _fornecedorService.RemoverAsync(id);
            return NoContent();
        }

        [HttpPatch("{id:guid}/ativar")]
        public async Task<IActionResult> AtivarAsync(Guid id)
        {
            await _fornecedorService.AtivarAsync(id);
            return NoContent();
        }

        [HttpPatch("{id:guid}/inativar")]
        public async Task<IActionResult> InativarAsync(Guid id)
        {
            await _fornecedorService.InativarAsync(id);
            return NoContent();
        }        

        [HttpGet("{id:guid}/enderecos")]
        public async Task<ActionResult<FornecedorResponseDto?>> ObterComEnderecoPorIdAsync(Guid id)
        {
            var fornecedor = await _fornecedorService.ObterComEnderecoPorIdAsync(id);
            if (fornecedor is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(fornecedor);
            }
        }
        
        [HttpGet("documento/{documento}/enderecos")]
        public async Task<ActionResult<FornecedorResponseDto?>> ObterComEnderecoPorDocumentoAsync(string documento)
        {
            var fornecedor = await _fornecedorService.ObterComEnderecoPorDocumentoAsync(documento);
            if (fornecedor is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(fornecedor);
            }
        }

        [HttpGet("documento/{documento}")]
        public async Task<ActionResult<FornecedorResponseDto?>> ObterPorDocumentoAsync(string documento)
        {
            var fornecedor = await _fornecedorService.ObterPorDocumentoAsync(documento);
            if (fornecedor is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(fornecedor);
            } 
        }

        [HttpPost("enderecos")]
        public async Task<ActionResult<Guid>> AdicionarEnderecoAsync(AdicionarEnderecoDto enderecoDto)
        {
            var id = await _fornecedorService.AdicionarEnderecoAsync(enderecoDto);
            return StatusCode(StatusCodes.Status201Created, id);
        }
        
        [HttpPut("enderecos/{id:guid}")]
        public async Task<IActionResult> AtualizarEnderecoAsync(Guid id, AtualizarEnderecoDto enderecoDto)
        {
            if (id != enderecoDto.Id) 
                return BadRequest("O ID da URL difere do ID do corpo da requisição.");

            await _fornecedorService.AtualizarEnderecoAsync(enderecoDto);
            return NoContent();  
        }

        [HttpDelete("enderecos/{id:guid}")]
        public async Task<IActionResult> RemoverEnderecoAsync(Guid id)
        {
            await _fornecedorService.RemoverEnderecoAsync(id);
            return NoContent();
        }
    }
}