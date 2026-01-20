using PruebaViamatica.Datos;
using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Services
{
    public class CSOpcion
    {

        private readonly DBAppContext _context;

        private CDOpcion cdOpcion;
        public CSOpcion(DBAppContext context)
        {
            _context = context;
            cdOpcion = new CDOpcion(context);
        }

        public List<Opcion> obtenerOpciones()
        {
            return cdOpcion.listarOpciones();
        }

        public Opcion obtenerOpcionById(int id)
        {
            return cdOpcion.obtenerOpcion(id);
        }

        public Opcion editarOpcion(Opcion opcion)
        {
            return cdOpcion.editarOpcion(opcion);
        }

        public bool eliminarOpcionLogico(int id)
        {
            return cdOpcion.eliminarOpcionLogico(id);
        }

        public Opcion agregarOpcion(Opcion opcion)
        {
            return cdOpcion.addOpcion(opcion);
        }

        public List<RolOpcion> obtenerOpcionesByRol(int idRol)
        {
            return cdOpcion.listarOpcionesByRol(idRol);
        }

        public List<string> obtenerOpcionesxids(int[] listadoopciones)
        {
            return cdOpcion.obtenerOpcionesxids(listadoopciones);
        }
    }
}
