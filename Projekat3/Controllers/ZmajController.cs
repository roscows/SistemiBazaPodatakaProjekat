using Microsoft.AspNetCore.Mvc;
using Projekat2.DTOs;
using System;

namespace Projekat2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ZmajController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveZmajeve")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetAll()
        {
            try
            {
                var zmajevi = DTOManager.VratiSveZmajeve();
                return Ok(zmajevi);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VratiSveSlobodneZmajeve")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetSlobodni()
        {
            try
            {
                var zmajevi = DTOManager.VratiSveSlobodneZmajeve();
                return Ok(zmajevi);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VratiSveSlobodneRezervneZmajeve")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetSlobodniRezervni()
        {
            try
            {
                var zmajevi = DTOManager.VratiSlobodneRezervneZmajeve();
                return Ok(zmajevi);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VratiZmajaPoImenu/{ime}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetByIme(string ime)
        {
            try
            {
                var zmaj = DTOManager.VratiZmaja(ime);
                if (zmaj == null) return NotFound();
                return Ok(zmaj);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("DodajZmaja")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] ZmajDetalji zmajDTO)
        {
            try
            {
                DTOManager.SacuvajZmaja(zmajDTO);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiZmaja/{ime}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Delete(string ime)
        {
            try
            {
                DTOManager.ObrisiZmaja(ime);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("DodeliZmajaUceniku")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult DodeliUceniku([FromQuery] int idUcenika, [FromQuery] string imeZmaja)
        {
            try
            {
                DTOManager.DodeliZmajaUceniku(idUcenika, imeZmaja);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("IstorijaTreningaZaZmaja/{imeZmaja}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetIstorijaTreninga(string imeZmaja)
        {
            try
            {
                var istorija = DTOManager.VratiIstorijuTreningaZaZmaja(imeZmaja);
                return Ok(istorija);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}