using Microsoft.EntityFrameworkCore;
using PruebaViamatica.DTO;
using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Datos
{

    public class CDUsuario
    {
        private DBAppContext _context;
        public CDUsuario(DBAppContext context)
        {
            _context = context;
        }

        public Usuario addUsuario(Usuario usuario)
        {

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
            return usuario;
        }

        public List<Usuario> listarUsuarios()
        {
            List<Usuario> usuarios = _context.Usuarios
                .Where(r => r.status=="A")
                .Include(p => p.Persona)
                .ToList();
            return usuarios;
        }

        public List<RolUsuario> listarUsuariosByRol(int idRol)
        {
            List<RolUsuario> usuarios = _context.RolesUsuarios
                .Where(r => r.IdRol==idRol)
                .ToList();
            return usuarios;
        }

        public Usuario obtenerUsuario(int id)
        {
            Usuario user = null;
            if (id > 0)
            {
                user = _context.Usuarios
                    .Where(u=> u.id==id)
                    .Include(p => p.Persona)
                    .FirstOrDefault();
            }
            return user;
        }

        public Usuario editarUsuario(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            _context.SaveChanges();
            return usuario;
        }


        public bool eliminarUsuarioLogico(int id)
        {
            Usuario user = _context.Usuarios.Find(id);
            user.status = "I";
            _context.SaveChanges();
            return true;
        }

        public Usuario validarUsuarioLog(LoginDTO dtoUser)
        {
            Usuario user = null;
            user= _context.Usuarios.Where(c => c.userName == dtoUser.UserName).FirstOrDefault();
            if (user == null)
            {
                user = _context.Usuarios.Where(c => c.mail== dtoUser.UserName).FirstOrDefault();
            }
            return user;
        }

        public bool validarPassword(LoginDTO dtoUser, Usuario user)
        {
            if (user.password != dtoUser.Password)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        public bool bloquearUsuario(string user)
        {
            if (!String.IsNullOrEmpty(user)){
                Usuario userbase=_context.Usuarios.Where(u => u.userName == user).FirstOrDefault();
                if (userbase != null)
                {
                    userbase.status = "B";
                    _context.SaveChanges();
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool resetearUsuario(ResetUsuarioDTO dto)
        {
            Usuario usuario;
            if (dto != null)
            {
                usuario=_context.Usuarios.Where(u => u.userName == dto.nombre).FirstOrDefault();
                usuario.password = dto.password;
                usuario.status = "A";
                _context.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }


        public Usuario actualizarUsuarioSesionActiva(Usuario user)
        {
            if (user != null)
            {
                user=_context.Usuarios.Find(user.id);
                user.sesionActiva = true;
                _context.SaveChanges();
                return user;
            }
            return null;
        }

        public Usuario actualizarIntentosFallidos(string user)
        {
            if (!String.IsNullOrEmpty(user))
            {
                Usuario userbase = _context.Usuarios.Where(u => u.userName == user).FirstOrDefault();
                if (userbase != null)
                {
                    userbase.intentosFallidos = userbase.intentosFallidos +1;
                    _context.SaveChanges();
                }
                return userbase;
            }
            else
            {
                return null;
            }

        }

        public bool cerrarSesion(string user)
        {
            Usuario userbase = _context.Usuarios.Where(u => u.userName == user).FirstOrDefault();
            if (userbase != null)
            {
                userbase.sesionActiva = false;
                Session sesion = _context.Sesiones.Where(s => s.UsuarioId==userbase.id && s.FechaCierre==null).FirstOrDefault();
                sesion.FechaCierre = DateTime.Now;
                _context.SaveChanges();
                return true;
            }
            else
            {
                return false;

            }
            
        }

        public bool validarNombreUserDuplicado(string userName)
        {
            
            Usuario userbase = _context.Usuarios.Where(u => u.userName == userName).FirstOrDefault();
            if (userbase != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool validarNombreUserDuplicadoEdicion(string userName, int id)
        {

            Usuario userbase = _context.Usuarios.Where(u => u.userName == userName && u.id!=id).FirstOrDefault();
            if (userbase != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public Usuario obtenerRolesUsuario(string username)
        {
            return _context.Usuarios
                .Include(u => u.RolesUsuarios)
                .Where(u => u.userName == username)
                .SingleOrDefault();
        }
    }
}
