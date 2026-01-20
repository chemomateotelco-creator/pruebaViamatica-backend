using Microsoft.AspNetCore.Mvc;
using PruebaViamatica.DTO;
using PruebaViamatica.Models;
using PruebaViamatica.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PruebaViamatica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {

        private readonly CSPersona csPersona;
        private readonly CSUsuario csUsuario;
        private readonly CSSession csSession;
        private readonly CSOpcion csOpcion;


        public UsuarioController(CSPersona _csPersona, CSUsuario _csUsuario, CSSession _csSession, CSOpcion _csOpcion)
        {
            csPersona = _csPersona;
            csUsuario = _csUsuario;
            csSession = _csSession;
            csOpcion = _csOpcion;
        }

        [HttpGet]
        public List<Usuario> obtenerUsuarios()
        {
            return csUsuario.obtenerUsuarios();

        }

        [HttpGet("ByRol/{id}")]
        public List<RolUsuario> obtenerUsuariosByRol(int id)
        {
            return csUsuario.obtenerUsuariosByRol(id);

        }


        [HttpGet("{id}")]
        public IActionResult obtenerUsuarioById(int id)
        {
            Usuario user = csUsuario.obtenerUsuarioById(id);
            return Ok(user);
        }

        [HttpPut("{id}")]
        public IActionResult actualizarUsuario(int id, [FromBody] UsuarioPersona dtoUsuarioPersona)
        {
            Usuario user=csUsuario.obtenerUsuarioById(id);
            Persona persona = user.Persona;


            persona.Nombres = dtoUsuarioPersona.Nombres;
            persona.Apellidos = dtoUsuarioPersona.Apellidos;
            persona.Identificacion = dtoUsuarioPersona.Identificacion;
            persona.FechaNacimiento = dtoUsuarioPersona.FechaNacimiento;
            
            if (csPersona.validarIdentificacion(persona))
            {
                /*int indiceespacio = dtoUsuarioPersona.Apellidos.IndexOf(' ');
                string primerapellido = dtoUsuarioPersona.Apellidos.Substring(0, (indiceespacio));
                string primeraletrasegundoapellido = dtoUsuarioPersona.Apellidos.Substring(indiceespacio + 1, 1);*/
                //var usuario = new Usuario()
                //{
                user.userName = dtoUsuarioPersona.userName;
                user.password = dtoUsuarioPersona.password;
                user.status = "A";
                user.mail = dtoUsuarioPersona.mail;//dtoUsuarioPersona.Nombres.Substring(0, 1).ToLower() + primerapellido.ToLower() + primeraletrasegundoapellido.ToLower() + "@mail.com"
                //};
                if (csUsuario.validarNombreUsuario(user) && csUsuario.validarPassword(user))
                {
                    csPersona.actualizarPersona(persona);
                    user.PersonaId = persona.Id;
                    //csUsuario.addUsuario(usuario);
                    csUsuario.editarUsuario(user);
                    return Ok( user);
                }
                else
                {
                    return BadRequest(new { Mensaje = "Error en validacion" });
                }
            }
            else
            {
                return BadRequest(new { Mensaje = "Error en la identificacion del usuario o persona" });
            }

            //return Ok(usuarioact);
        }

        [HttpDelete("{id}")]
        public IActionResult eliminarUsuario(int id)
        {
            bool booResp = csUsuario.eliminarUsuarioLogico(id);
            return Ok(booResp);
        }


        [HttpPost]
        public IActionResult Post([FromBody] UsuarioPersona dtoUsuarioPersona)
        {

            var persona = new Persona()
            {
                Nombres = dtoUsuarioPersona.Nombres,
                Apellidos = dtoUsuarioPersona.Apellidos,
                Identificacion = dtoUsuarioPersona.Identificacion,
                FechaNacimiento = dtoUsuarioPersona.FechaNacimiento,
            };
            if (csPersona.validarIdentificacion(persona))
            {
                int indiceespacio=dtoUsuarioPersona.Apellidos.IndexOf(' ');
                string primerapellido = dtoUsuarioPersona.Apellidos.Substring(0, (indiceespacio));
                string primeraletrasegundoapellido = dtoUsuarioPersona.Apellidos.Substring(indiceespacio+1, 1);
                var usuario = new Usuario()
                {
                    userName = dtoUsuarioPersona.userName,
                    password = dtoUsuarioPersona.password,
                    status="A",
                    mail = dtoUsuarioPersona.Nombres.Substring(0, 1).ToLower() + primerapellido.ToLower()+primeraletrasegundoapellido.ToLower() + "@mail.com"                    
                };
                if (csUsuario.validarNombreUsuario(usuario) && csUsuario.validarPassword(usuario))
                {
                    csPersona.addPersona(persona);
                    usuario.PersonaId = persona.Id;
                    csUsuario.addUsuario(usuario);
                    return Created(String.Empty, usuario);
                }
                else
                {
                    return BadRequest(new { Mensaje = "Error en validacion" });
                }
            }
            else
            {
                return BadRequest(new { Mensaje = "Error en la identificacion del usuario o persona" });
            }
            
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginDTO login)
        {
            //int intentos = 0;
            string usuario = "";
            if(string.IsNullOrEmpty(login.UserName)|| string.IsNullOrEmpty(login.Password))
            {
                return BadRequest("Enviar datos de user y password");
            }
            Usuario user=csUsuario.validarLoginUsuarioExiste(login);


            Boolean booPassValido = csUsuario.validarPasswordUsuario(login, user);

            if (booPassValido)
            {
                Session session = new Session();
                session.UsuarioId = user.id;
                session.FechaIngreso = DateTime.Now;
                session.FechaCierre = null;
                csSession.addSession(session);
                csUsuario.actualizarUsuarioSesionActiva(user);
                Usuario userroles=csUsuario.obtenerRolesUsuario(login.UserName);
                List<RolUsuario> rolesuser=userroles.RolesUsuarios;
                if (rolesuser != null && rolesuser.Count>0)
                {
                    List<RolOpcion> rolesOpciones = csOpcion.obtenerOpcionesByRol(rolesuser[0].IdRol);
                    List<int> listopciones = new List<int>();
                    foreach (RolOpcion opcion in rolesOpciones)
                    {
                        listopciones.Add(opcion.IdOpcion);
                    }
                    int[] listadoarrayopciones = listopciones.ToArray();
                    List<string> listadoops = csOpcion.obtenerOpcionesxids(listadoarrayopciones);
                    List<SesionDTO> listasesiones = csSession.obtenerSesionesporUsuario(user.id);

                    return Ok(new { success = true, opciones = listadoops, sesiones=listasesiones });
                }
                else
                {
                    return Ok(new { success = false, mensaje = "El usuario no tiene asignado roles" });
                }
            }
            else
            {
                    usuario = login.UserName;
                    Usuario userbase=csUsuario.actualizarIntetosFallidos(usuario);
                    if (userbase.intentosFallidos > 2)
                    {                        
                        csUsuario.bloquearUsuario(usuario);
                    //return BadRequest("Usuario bloqueado");
                    return Ok(new { success = false, mensaje = "El usuario se bloqueo" });
                }
            }
            return Ok(new { success = false, mensaje = "El usuario o el password es incorrecto" });
            //return BadRequest("El usuario o el password es incorrecto");
        }
        

        



        [HttpPost("reseteopassword")]
        public IActionResult ReseteoPassword([FromBody] ResetUsuarioDTO dto)
        {
            if (dto != null)
            {
                if (dto.password == dto.confirmpassword)
                {
                    if (csUsuario.validarPassword(dto.password))
                    {
                        if (csUsuario.resetearUsuario(dto))
                        {
                            return Ok();
                        }
                        else
                        {
                            return BadRequest("Error al resetear");
                        }
                    }
                    else
                    {
                        return BadRequest("El password no cumple las reglas");
                    }

                }
                else
                {
                    return BadRequest("No coinciden los passwords");
                }
            }
            else
            {
                return BadRequest("Faltan datos para resetear password");
            }
        }

        [HttpGet("cierre/{username}")]
        public IActionResult cerrarSesion(string username)
        {
            bool booretorno = false;
            if (!string.IsNullOrEmpty(username))
            {
                booretorno=csUsuario.cerrarSesion(username);
                
            }
            return Ok(booretorno);
        }
    }
}
