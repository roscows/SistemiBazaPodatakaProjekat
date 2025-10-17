using Microsoft.AspNetCore.Mvc;
using Projekat2.DTOs;
using System;

namespace Projekat2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MagijskaSpecijalnostController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveSpecijalnosti")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetAll()
        {
            try
            {
                var specijalnosti = DTOManager.VratiSveSpecijalnosti();
                return Ok(specijalnosti);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VratiSveSpecijalnostiPoID-u/{id}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetById(int id)
        {
            try
            {
                var specijalnost = DTOManager.VratiSpecijalnost(id);
                if (specijalnost == null) return NotFound();
                return Ok(specijalnost);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("DodajMagijskuSpecijalnost")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] MagijskaSpecijalnostDetalji dto)
        {
            try
            {
                DTOManager.SacuvajSpecijalnost(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiMagijskuSpecijalnost")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Delete(int id)
        {
            try
            {
                DTOManager.ObrisiSpecijalnost(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}