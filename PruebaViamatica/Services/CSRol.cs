using PruebaViamatica.Datos;
using PruebaViamatica.DTO;
using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Services
{
     
    public class CSRol
    {
        private readonly DBAppContext _context;

        private CDRol cdRol;
        public CSRol(DBAppContext context)
        {
            _context = context;
            cdRol = new CDRol(context);
        }

        public List<Rol> obtenerRoles()
        {
            return cdRol.listarRoles();
        }

        public Rol obtenerRolById(int id)
        {
            return cdRol.obtenerRol(id);
        }

        public Rol editarRol(Rol rol)
        {
            return cdRol.editarRol(rol);
        }

        public bool eliminarRolLogico(int id)
        {
            return cdRol.eliminarRolLogico(id);
        }

        public Rol addRolconOpciones(RolOpcionDTO rolDto)
        {
            return cdRol.addRolconOpciones(rolDto);
        }

        public Rol addRolconUsuarios(RolUsuarioDTO rolUserdto)
        {
            return cdRol.addRolconUsuarios(rolUserdto);
        }

        public bool asignarRolconUsuarios(RolUsuarioIdDTO dto)
        {
            return cdRol.asignarUsuariosRolExistentes(dto);
        }

        public bool asignarRolconOpciones(RolOpcionesIdDTO dto)
        {
            return cdRol.asignarOpcionesRolExistente(dto);
        }

        public Rol agregarRol(Rol rol)
        {
            return cdRol.addRol(rol);
        }
    }
    
}
