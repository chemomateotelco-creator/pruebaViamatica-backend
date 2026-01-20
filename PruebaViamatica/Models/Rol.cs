using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PruebaViamatica.Models
{
    public class Rol
    {
        [Key]
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }
        public bool Estado { get; set; }


        [JsonIgnore]
        public List<RolUsuario> RolesUsuarios { get; set; }

        [JsonIgnore]
        public List<RolOpcion> RolesOpciones { get; set; }



    }
}
