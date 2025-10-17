using Microsoft.AspNetCore.Mvc;
using Projekat2.DTOs;
using System;

namespace Projekat2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MolbaController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveMolbeZaUcenika/{idUcenika}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetByUcenik(int idUcenika)
        {
            try
            {
                var molbe = DTOManager.VratiSveMolbeZaUcenika(idUcenika);
                return Ok(molbe);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VratiMolbu/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetById(int id)
        {
            try
            {
                var molba = DTOManager.VratiMolbu(id);
                if (molba == null) return NotFound();
                return Ok(molba);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("DodajMolbu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] MolbaDetalji dto)
        {
            try
            {
                DTOManager.SacuvajMolbu(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiMolbu/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Delete(int id)
        {
            try
            {
                DTOManager.ObrisiMolbu(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}