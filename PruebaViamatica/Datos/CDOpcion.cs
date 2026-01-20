using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Datos
{
    public class CDOpcion
    {

        private DBAppContext _context;


        public CDOpcion(DBAppContext context)
        {
            _context = context;
        }


        public List<Opcion> listarOpciones()
        {
            List<Opcion> opciones = _context.Opciones.Where(r => r.Estado == true).ToList();
            return opciones;
        }

        public Opcion addOpcion(Opcion opcion)
        {
            _context.Opciones.Add(opcion);
            _context.SaveChanges();
            return opcion;
        }

        public Opcion obtenerOpcion(int id)
        {
            Opcion opcion = null;
            if (id > 0)
            {
                opcion = _context.Opciones.Find(id);
            }
            return opcion;
        }


        public Opcion editarOpcion(Opcion opcion)
        {
            _context.Opciones.Update(opcion);
            _context.SaveChanges();
            return opcion;
        }

        public bool eliminarOpcionLogico(int id)
        {
            Opcion opcion = _context.Opciones.Find(id);
            opcion.Estado = false;
            _context.SaveChanges();
            return true;
        }


        public List<RolOpcion> listarOpcionesByRol(int idRol)
        {
            List<RolOpcion> opciones = _context.RolesOpciones
                .Where(r => r.IdRol == idRol)
                .ToList();
            return opciones;
        }

        public List<string> obtenerOpcionesxids(int[] listadoopciones)
        {
           return _context.Opciones
                           .Where(o => listadoopciones.Contains(o.Id))
                           .Select(o=>o.Nombre)
                           .ToList();
        }

    }
}
