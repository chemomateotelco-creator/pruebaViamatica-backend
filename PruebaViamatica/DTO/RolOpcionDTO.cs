using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.DTO
{
    public class RolOpcionDTO
    {
        public string nombre { get; set; }
        public List<int> opcionesIds { get; set; } = new List<int>();
    }
}
