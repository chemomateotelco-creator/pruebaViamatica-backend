using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.DTO
{
    public class UsuarioPersona
    {

        //Campos de persona
        public string Nombres { get; set; }

        public string Apellidos { get; set; }

        public string Identificacion { get; set; }

        public DateTime FechaNacimiento { get; set; }

        //Campos de usuario
        public string userName { get; set; }

        public string password { get; set; }

        public string mail { get; set; }


    }
}
