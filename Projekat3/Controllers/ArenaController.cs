using Microsoft.AspNetCore.Mvc;
using Projekat2.DTOs;
using System;

namespace Projekat2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ArenaController : ControllerBase
    {
        [HttpGet]
        [Route("PreuzmiSveArene")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetAll()
        {
            try
            {
                var arene = DTOManager.VratiSveArene();
                return Ok(arene);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("InformacijeOAreni/{naziv}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetByNaziv(string naziv)
        {
            try
            {
                var arena = DTOManager.VratiArenu(naziv);
                if (arena == null) return NotFound();
                return Ok(arena);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("DodajArenu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] ArenaDetalji arenaDTO)
        {
            try
            {
                DTOManager.SacuvajArenu(arenaDTO);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("IzbrisiArenu/{naziv}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Delete(string naziv)
        {
            try
            {
                DTOManager.ObrisiArenu(naziv);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("TreninziUAreni/{nazivArene}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetTreninziZaArenu(string nazivArene)
        {
            try
            {
                var treninzi = DTOManager.VratiTreningeZaArenu(nazivArene);
                return Ok(treninzi);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}