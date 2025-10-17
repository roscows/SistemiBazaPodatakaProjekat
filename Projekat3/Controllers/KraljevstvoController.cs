using Microsoft.AspNetCore.Mvc;
using Projekat2.DTOs;
using System;

namespace Projekat2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class KraljevstvoController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvaKraljevstva")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetZaPrikaz()
        {
            try
            {
                var kraljevstva = DTOManager.VratiSvaKraljevstvaZaPrikaz();
                return Ok(kraljevstva);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VratiKraljevstvoPoNazivu/{naziv}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetByNaziv(string naziv)
        {
            try
            {
                var kraljevstvo = DTOManager.VratiKraljevstvo(naziv);
                if (kraljevstvo == null) return NotFound();
                return Ok(kraljevstvo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("DodajKraljevstvo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] KraljevstvoDetalji dto)
        {
            try
            {
                DTOManager.SacuvajKraljevstvo(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiKraljevstvo/{naziv}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Delete(string naziv)
        {
            try
            {
                DTOManager.ObrisiKraljevstvo(naziv);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VratiStatistikuKraljevstava")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public IActionResult GetStatistika()
        {
            try
            {
                var statistika = DTOManager.VratiStatistikuKraljevstava();
                return Ok(statistika);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}