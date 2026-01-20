using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.DTO
{
    public class RolUsuarioDTO
    {
        public string nombre { get; set; }

        public List<int> usuariosIds { get; set; } = new List<int>();
    }
}
