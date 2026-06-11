using System;
using System.Collections.Generic;
using System.Text;

namespace Clientes.Application.DTOs
{
    public class LoginRequestDto
    {
        public string Usuario { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
