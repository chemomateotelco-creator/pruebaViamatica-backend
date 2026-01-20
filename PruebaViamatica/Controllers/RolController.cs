using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PruebaViamatica.DTO;
using PruebaViamatica.Models;
using PruebaViamatica.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PruebaViamatica.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RolController : ControllerBase
    {
        // GET: RolController

       private readonly CSRol _csRol;
       public RolController(CSRol csRol)
        {
            _csRol = csRol;
        }


        [HttpGet]
        public List<Rol> obtenerRoles()
        {
            return _csRol.obtenerRoles();
            
        }

        [HttpGet("{id:int}")]
        public IActionResult obtenerRolById(int id)
        {
            Rol rol= _csRol.obtenerRolById(id);
            return Ok(rol);
        }

        [HttpPut("{id}")]
        public IActionResult actualizarRol(int id,[FromBody]Rol rol)
        {
            Rol rolact = _csRol.editarRol(rol);
            return Ok(rolact);
        }

        [HttpDelete("{id}")]
        public IActionResult eliminarRol(int id)
        {
            bool booResp = _csRol.eliminarRolLogico(id);
            return Ok(booResp);
        }

        [HttpPost]
        public IActionResult grabarRol([FromBody] Rol rol)
        {
            Rol rolBase = _csRol.agregarRol(rol);
            return Ok(rolBase);
        }



        [HttpPost("grabarOpcionesRol")]
        public IActionResult crearRolconOpciones([FromBody] RolOpcionDTO dto)
        {
            Rol rol=_csRol.addRolconOpciones(dto);
            return Created(String.Empty,rol);
        }

        
        [HttpPost("grabarOpcionesRolExistente")]
        public IActionResult asignarOpcionesaRol([FromBody] RolOpcionesIdDTO dto)
        {
            bool retorno = _csRol.asignarRolconOpciones(dto);
            return Created(String.Empty, retorno);
        }


        [HttpPost("grabarUsuariosRol")]
        public IActionResult crearRolconUsuarios([FromBody] RolUsuarioDTO dto)
        {
            Rol rol = _csRol.addRolconUsuarios(dto);
            return Created(String.Empty, rol);
        }

        [HttpPost("grabarUsuariosRolExistente")]
        public IActionResult asignarUsuariosconRol([FromBody] RolUsuarioIdDTO dto)
        {
            bool retorno = _csRol.asignarRolconUsuarios(dto);
            return Created(String.Empty, retorno);
        }
      
    }
}
