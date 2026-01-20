using Microsoft.EntityFrameworkCore;
using PruebaViamatica.DTO;
using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Datos
{
    public class CDRol
    {
        private DBAppContext _context;


        public CDRol(DBAppContext context)
        {
            _context = context;
        }


        public List<Rol> listarRoles()
        {
            //List<Rol> roles=_context.Roles.ToList();
            List<Rol> roles = _context.Roles.Where(r => r.Estado == true).ToList();
            return roles;
        }

        public Rol addRol(Rol rol)
        {
            _context.Roles.Add(rol);
            _context.SaveChanges();
            return rol;
        }

        public Rol obtenerRol(int id)
        {
            Rol rol=null;
            if (id>0)
            {
                rol = _context.Roles.Find(id);
            }
            return rol;
        }


        public Rol editarRol(Rol rol)
        {
            _context.Roles.Update(rol);
            _context.SaveChanges();
            return rol;
        }

        public bool eliminarRolLogico(int id)
        {
            Rol rol=_context.Roles.Find(id);
            rol.Estado = false;
            _context.SaveChanges();
            return true;
        }

        public Rol addRolconOpciones(RolOpcionDTO dto)
        {
            Rol rol = new Rol()
            {
                Nombre = dto.nombre
            };
            _context.Roles.Add(rol);
            _context.SaveChanges();
            if(dto.opcionesIds!=null && dto.opcionesIds.Any())
            {
                foreach(var opcion in dto.opcionesIds)
                {
                    RolOpcion rolOpcion = new RolOpcion()
                    {
                        IdOpcion = opcion,
                        IdRol = rol.Id
                    };
                    _context.RolesOpciones.Add(rolOpcion);
                }
                _context.SaveChanges();
            }
            return rol;
        }


        public Rol addRolconUsuarios(RolUsuarioDTO dto)
        {
            Rol rol = new Rol()
            {
                Nombre = dto.nombre
            };
            _context.Roles.Add(rol);
            _context.SaveChanges();
            foreach(int iduser in dto.usuariosIds)
            {
                _context.RolesUsuarios.Add(new RolUsuario() { IdRol = rol.Id, IdUsuario = iduser });
            }
            _context.SaveChanges();
            return rol;
        }


        public bool asignarUsuariosRolExistentes(RolUsuarioIdDTO dto)
        {
            var rolesusers=_context.RolesUsuarios.Where(ru => ru.IdRol == dto.IdRol);
            _context.RolesUsuarios.RemoveRange(rolesusers);

            if(dto.usuariosIds!=null && dto.usuariosIds.Any())
            {
                foreach(int id in dto.usuariosIds)
                {
                    _context.RolesUsuarios.Add(new RolUsuario() { IdRol = dto.IdRol, IdUsuario =id});
                }
                _context.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool asignarOpcionesRolExistente(RolOpcionesIdDTO dto)
        {
            var rolesOpciones=_context.RolesOpciones.Where(ro => ro.IdRol == dto.IdRol);
            _context.RolesOpciones.RemoveRange(rolesOpciones);

            if(dto.opcionesIds!=null && dto.opcionesIds.Any())
            {
                foreach(int id in dto.opcionesIds)
                {
                    _context.RolesOpciones.Add(new RolOpcion() { IdRol = dto.IdRol, IdOpcion = id });
                }
                _context.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
