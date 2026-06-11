using System;
using System.Collections.Generic;
using System.Text;
using Clientes.Domain.Entities;
using Clientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Clientes.Application.Interfaces;

namespace Clientes.Infrastructure.Repositories;

public class ClienteRepository  : IClienteRepository
{
    private readonly AppDbContext _context;
    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> ObtenerTodos()
    {
        return await _context.Clientes.ToListAsync();
    }

    public async Task<Cliente> Crear(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }
}
