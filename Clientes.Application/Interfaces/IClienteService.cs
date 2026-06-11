using System;
using System.Collections.Generic;
using System.Text;
using Clientes.Application.DTOs;

namespace Clientes.Application.Interfaces
{
    public interface IClienteService
    {
        Task<List<ClienteDto>> ObtenerTodos();
        Task<ClienteDto> Crear(ClienteDto clienteDto);
    }
}
