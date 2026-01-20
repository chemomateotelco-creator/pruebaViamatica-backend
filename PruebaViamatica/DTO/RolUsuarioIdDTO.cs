using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.DTO
{
    public class RolUsuarioIdDTO
    {
        public int IdRol { get; set; }

        public List<int> usuariosIds { get; set; }
    }
}
