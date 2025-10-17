using Microsoft.AspNetCore.Mvc;
using Projekat2.DTOs;
using Projekat2.Entiteti;
using System;

namespace Projekat2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UcenikController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveUcenike")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetAll()
        {
            try
            {
                var ucenici = DTOManager.VratiSveUcenike();
                return Ok(ucenici);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VratiUcenikePoID-u/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetById(int id)
        {
            try
            {
                var ucenik = DTOManager.VratiUcenika(id);
                if (ucenik == null) return NotFound();
                return Ok(ucenik);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("DodajUcenika")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] UcenikDetalji ucenikDTO)
        {
            try
            {
                DTOManager.SacuvajUcenika(ucenikDTO);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiUcenika/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Delete(int id)
        {
            try
            {
                DTOManager.ObrisiUcenika(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VratiUcenikeIzKraljevstva/{nazivKraljevstva}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetByKraljevstvo(string nazivKraljevstva)
        {
            try
            {
                var ucenici = DTOManager.VratiUcenikeIzKraljevstva(nazivKraljevstva);
                return Ok(ucenici);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("PronadjiNajboljegUcenika")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetNajbolji()
        {
            try
            {
                var ucenik = DTOManager.PronadjiNajboljegUcenika();
                if (ucenik == null) return NotFound();
                return Ok(ucenik);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}