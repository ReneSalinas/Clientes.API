using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using Clientes.Application.DTOs;
using Clientes.Application.Interfaces;
using System.Linq;
using Clientes.Domain.Entities;

namespace Clientes.Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<ClienteDto>> ObtenerTodos()
        {
            var clientes = await _repository.ObtenerTodos();
            return clientes.Select(c => new ClienteDto
            {
                Nombre = c.Nombre,
                Correo = c.Correo
            }).ToList();
        }

        public async Task<ClienteDto> Crear(ClienteDto clienteDto)
        {
            var cliente = new Cliente
            {
                Nombre = clienteDto.Nombre,
                Correo = clienteDto.Correo
            };
            await _repository.Crear(cliente);
            return new ClienteDto
            {
                Nombre = cliente.Nombre,
                Correo = cliente.Correo
            }
            ;
        }
}
}
