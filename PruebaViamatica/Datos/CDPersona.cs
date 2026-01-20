using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Datos
{
    public class CDPersona
    {
        private DBAppContext _context;

        public CDPersona(DBAppContext context)
        {
            _context = context;
        }

        public Persona addPersona(Persona persona)
        {
         
                _context.Personas.Add(persona);
                _context.SaveChanges();
                return persona;
        }

        public Persona actualizarPersona(Persona persona)
        {
            _context.Personas.Update(persona);
            _context.SaveChanges();
            return persona;
        }

    }
}
