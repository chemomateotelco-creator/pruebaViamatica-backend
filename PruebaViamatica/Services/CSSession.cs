using PruebaViamatica.Datos;
using PruebaViamatica.DTO;
using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Services
{
    
    public class CSSession
    {
        private readonly DBAppContext _context;

        private CDSession cdSession;
        public CSSession(DBAppContext context)
        {
            _context = context;
            cdSession = new CDSession(_context);

        }

        public Session addSession(Session session)
        {
            cdSession.addSession(session);
            return session;
        }

        public List<SesionDTO> obtenerSesionesporUsuario(int idUsuario)
        {
            return cdSession.obtenerSesionesporUsuario(idUsuario);
        }

    }
}
