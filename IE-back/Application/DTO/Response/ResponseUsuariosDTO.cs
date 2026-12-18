using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO.Response
{
    public class ResponseUsuariosDTO
    {
        public int IdUsuario { get; set; }
        public string Email { get; set; } 
        public string Nome { get; set; } 
        public RoleEnum Role { get; set; }
    }
}
