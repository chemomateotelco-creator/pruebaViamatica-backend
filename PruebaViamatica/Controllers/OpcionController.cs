using Microsoft.AspNetCore.Mvc;
using PruebaViamatica.Models;
using PruebaViamatica.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PruebaViamatica.Controllers
{
    [Route("api/opciones")]
    [ApiController]
    public class OpcionController : ControllerBase
    {

        private readonly CSOpcion _csOpcion;
        public OpcionController(CSOpcion csOpcion)
        {
            _csOpcion = csOpcion;
        }


        [HttpGet]
        public List<Opcion> obtenerOpciones()
        {
            return _csOpcion.obtenerOpciones();

        }

        [HttpGet("{id:int}")]
        public IActionResult obtenerOpcionById(int id)
        {
            Opcion opcion = _csOpcion.obtenerOpcionById(id);
            return Ok(opcion);
        }

        [HttpPut("{id}")]
        public IActionResult actualizarOpcion(int id, [FromBody] Opcion opcion)
        {
            Opcion opcionact = _csOpcion.editarOpcion(opcion);
            return Ok(opcionact);
        }

        [HttpDelete("{id}")]
        public IActionResult eliminarOpcion(int id)
        {
            bool booResp = _csOpcion.eliminarOpcionLogico(id);
            return Ok(booResp);
        }

        [HttpPost]
        public IActionResult grabarOpcion([FromBody] Opcion opcion)
        {
            Opcion opcionBase = _csOpcion.agregarOpcion(opcion);
            return Ok(opcionBase);
        }

        [HttpGet("ByRol/{id}")]
        public List<RolOpcion> obtenerOpcionesByRol(int id)
        {
            return _csOpcion.obtenerOpcionesByRol(id);

        }
    }
}
