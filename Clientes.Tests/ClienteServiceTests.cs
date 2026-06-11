using System;
using System.Collections.Generic;
using System.Text;
using Clientes.Application.Interfaces;
using Clientes.Application.Services;
using Clientes.Application.DTOs;
using Clientes.Domain.Entities;
using Moq;
using System.Transactions;

namespace Clientes.Tests
{
    public class ClienteServiceTests
    {
        [Fact]
        public void DosMasDosEsCuatro()
        {            
            Assert.Equal(4, 2+2);
        }

        [Fact]
        public async Task ObtenerTodos_DebeRetornarClientes()
        {
            var mockRepository = new Mock<IClienteRepository>();

            mockRepository.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Cliente>
            {
                new Cliente
                {
                    Id = 1,
                    Nombre = "Juan",
                    Correo = "pruebva@gmailc.om"
                }
            });
            var service = new ClienteService(mockRepository.Object);
            var resultado = await service.ObtenerTodos();
            Assert.Single(resultado);
            Assert.Equal("Juan", resultado[0].Nombre);
        }
        /// <summary>
        /// Por si no se hace el cmbio
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task Crear_DebeLlamarAlRepository()
        {
            var mockRepository = new Mock<IClienteRepository>();
            
            mockRepository.Setup(r => r.Crear(It.IsAny<Cliente>())).ReturnsAsync(new Cliente());

            var service = new ClienteService(mockRepository.Object);

            var clienteDto = new ClienteDto
            {
                Nombre = "Maria PURUEBA JKUANITA",
                Correo = "PRUEBAMARIA@GMAIL.COM"
            };
            await service.Crear(clienteDto);

            mockRepository.Verify(r => r.Crear(It.IsAny<Cliente>()),Times.Once);
        }
    }
}
