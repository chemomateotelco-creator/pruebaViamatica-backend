using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PruebaViamatica.Models
{
    public class Usuario
    {
        [Key]
        public int id { get; set; }
        public string userName{ get; set; }

        public string password { get; set; }

        public string mail { get; set; }

        public bool sesionActiva { get; set; }

        public string status { get; set; }

        public int intentosFallidos { get; set; }

        public int PersonaId{ get; set; }

        
        public Persona Persona { get; set; }

        [JsonIgnore]
        public List<RolUsuario> RolesUsuarios { get; set; }

        [JsonIgnore]
        public List <Session> Sesiones { get; set; }


    }
}
