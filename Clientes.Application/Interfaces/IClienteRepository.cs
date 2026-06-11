using System;
using System.Collections.Generic;
using System.Text;
using Clientes.Domain.Entities;

namespace Clientes.Application.Interfaces
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> ObtenerTodos();
        Task<Cliente> Crear(Cliente cliente);
    }
}
