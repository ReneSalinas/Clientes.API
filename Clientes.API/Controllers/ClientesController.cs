using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Clientes.Application.Interfaces;
using Clientes.Application.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace Clientes.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var clientes = await _clienteService.ObtenerTodos();
            return Ok(clientes);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(ClienteDto cliente)
        {
            var resultado = await _clienteService.Crear(cliente);
            return Ok("Cliente creado exitosamente.");

        }

        [HttpGet("usuario")]
        public IActionResult ObtenerUsuario()
        {
            return Ok(new
            {
                Usuario = User.Identity?.Name
            });
        }
}
}
