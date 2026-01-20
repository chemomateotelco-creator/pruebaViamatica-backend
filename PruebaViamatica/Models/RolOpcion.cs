using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Models
{
    public class RolOpcion
    {
        public int IdRol { get; set; }

        public int IdOpcion { get; set; }

        public Rol Rol { get; set; }

        public Opcion Opcion { get; set; }
    }
}
