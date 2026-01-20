using Microsoft.EntityFrameworkCore;
using PruebaViamatica.DTO;
using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Datos
{
    public class CDSession
    {

        private DBAppContext _context { get; set; }
        public CDSession(DBAppContext context)
        {
            _context = context;
        }

        public Session addSession(Session session)
        {

            _context.Sesiones.Add(session);
            _context.SaveChanges();
            return session;
        }

        public List<SesionDTO> obtenerSesionesporUsuario(int idUsuario)
        {
            return _context.Set<SesionDTO>()
            .FromSqlRaw("EXEC dbo.ObtenerSesiones @UsuarioId = {0}", idUsuario)
            .ToList();
        }
    }
}
