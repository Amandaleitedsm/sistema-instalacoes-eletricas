using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO.Update
{
    public class AtualizarUsuariosDTO
    {
        public string? Email { get; set; }
        public string? Senha { get; set; }
        public string? Nome { get; set; }
        public RoleEnum? Role { get; set; }
    }
}
