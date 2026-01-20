using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Models
{
    public class RolUsuario
    {
        public int IdRol { get; set; }

        public int IdUsuario { get; set; }

        public Rol Rol { get; set; }

        public Usuario Usuario { get; set; }
    }
}
