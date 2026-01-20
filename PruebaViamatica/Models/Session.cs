using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Models
{
    public class Session
    {
        [Key]
        public int Id { get; set; }
        public DateTime FechaIngreso { get; set; }

        public DateTime? FechaCierre { get; set; }

        public int UsuarioId { get; set; }

        public Usuario Usuario { get; set; }
    }
}
