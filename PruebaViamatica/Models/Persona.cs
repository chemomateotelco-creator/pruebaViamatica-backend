using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PruebaViamatica.Models
{
    public class Persona
    {
        [Key]
        public int Id { get; set; }

        public string Nombres { get; set; }

        public string Apellidos { get; set; }

        public string Identificacion { get; set; }

        public DateTime FechaNacimiento { get; set; }

        [JsonIgnore]
        public List<Usuario> Usuarios { get; set; } = new List<Usuario>();


    }
}
