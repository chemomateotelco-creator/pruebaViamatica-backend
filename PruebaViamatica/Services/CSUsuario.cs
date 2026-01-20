using PruebaViamatica.Datos;
using PruebaViamatica.DTO;
using PruebaViamatica.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Services
{
    public class CSUsuario
    {
        private readonly DBAppContext _context;

        private CDUsuario cdUsuario;

        public CSUsuario(DBAppContext context)
        {
            _context = context;
            cdUsuario = new CDUsuario(_context);
        }


        public List<Usuario> obtenerUsuarios()
        {
            return cdUsuario.listarUsuarios();
        }

        public Usuario obtenerUsuarioById(int id)
        {
            return cdUsuario.obtenerUsuario(id);
        }

        public Usuario editarUsuario(Usuario user)
        {
            return cdUsuario.editarUsuario(user);
        }

        public bool eliminarUsuarioLogico(int id)
        {
            return cdUsuario.eliminarUsuarioLogico(id);
        }


        public bool validarPassword(Usuario user)
        {
            bool passMay8dig = false;
            bool passTieneMayuscula = false;
            bool passTieneEspacio = false;
            bool passTieneSignos = false;
            if (user.password.Length >= 8)
            {
                passMay8dig = true;
            }
            
            foreach (char c in user.password)
            {
                if (char.IsUpper(c))
                {
                    passTieneMayuscula = true;
                }
            }

            foreach(char c in user.password)
            {
                if (char.IsWhiteSpace(c))
                {
                    passTieneEspacio = true;
                }
            }

            foreach(char c in user.password)
            {
                if(!char.IsDigit(c) && !char.IsWhiteSpace(c))
                {
                    passTieneSignos = true;
                }
            }
            if(passTieneSignos && !passTieneEspacio && passTieneMayuscula && passMay8dig)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool validarPassword(string password)
        {
            bool passMay8dig = false;
            bool passTieneMayuscula = false;
            bool passTieneEspacio = false;
            bool passTieneSignos = false;
            if (password.Length >= 8)
            {
                passMay8dig = true;
            }

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                {
                    passTieneMayuscula = true;
                }
            }

            foreach (char c in password)
            {
                if (char.IsWhiteSpace(c))
                {
                    passTieneEspacio = true;
                }
            }

            foreach (char c in password)
            {
                if (!char.IsDigit(c) && !char.IsWhiteSpace(c))
                {
                    passTieneSignos = true;
                }
            }
            if (passTieneSignos && !passTieneEspacio && passTieneMayuscula && passMay8dig)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool validarNombreUsuario(Usuario user)
        {

            bool hayMayuscula = false;
            bool hayDigito = false;
            bool haySignos = false;
            bool hayNombreDuplicado = false;
            bool booLongRequerida = false;

            if (user.userName.Length >= 8 && user.userName.Length <= 20)
            {
                booLongRequerida = true;
            }

            foreach (char c in user.userName)
            {
                if (char.IsUpper(c))
                {
                    hayMayuscula = true;
                }
            }

            //Validacion de al menos un digito
            foreach (char c in user.userName)
            {
                if (char.IsDigit(c))
                {
                    hayDigito = true;
                }
            }

            //Validacion de que no existan signos
            foreach (char c in user.userName)
            {
                if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c))
                {
                    haySignos = true;
                }
            }

            if (user.id == 0) { 
                hayNombreDuplicado = cdUsuario.validarNombreUserDuplicado(user.userName);
            }
            else
            {
               hayNombreDuplicado= cdUsuario.validarNombreUserDuplicadoEdicion(user.userName, user.id);
            }
            if (hayDigito && hayMayuscula && !haySignos && !hayNombreDuplicado && booLongRequerida) {
                return true;
            }
            else
            {
                return false;
            }
        }



        public Usuario addUsuario(Usuario user)
        {
            //Validacion de al menos una mayuscula

            //if(validarNombreUsuario(user) && validarPassword(user)){

                Usuario usuario = cdUsuario.addUsuario(user);
                return usuario;

            //}        
            //else
            //{
              //  return null;
            //}
            
        }

        public Usuario validarLoginUsuarioExiste(LoginDTO userDto)
        {
            Usuario user = cdUsuario.validarUsuarioLog(userDto);
            return user;
        }

        public Boolean validarPasswordUsuario(LoginDTO userDto, Usuario user)
        {
            return cdUsuario.validarPassword(userDto, user);
        }

        public bool bloquearUsuario(string user)
        {
            return cdUsuario.bloquearUsuario(user);
        }

        public Usuario actualizarIntetosFallidos(string user)
        {
            return cdUsuario.actualizarIntentosFallidos(user);
        }

        public bool resetearUsuario(ResetUsuarioDTO dto)
        {
            return cdUsuario.resetearUsuario(dto);
        }

        public Usuario actualizarUsuarioSesionActiva(Usuario user)
        {
            return cdUsuario.actualizarUsuarioSesionActiva(user);
        }

        public bool cerrarSesion(string user)
        {
            return cdUsuario.cerrarSesion(user);
        }

        public List<RolUsuario> obtenerUsuariosByRol(int idRol)
        {
            return cdUsuario.listarUsuariosByRol(idRol);
        }


        public Usuario obtenerRolesUsuario(string username)
        {
            return cdUsuario.obtenerRolesUsuario(username);
        }

    }
}
