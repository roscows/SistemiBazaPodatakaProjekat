using Microsoft.AspNetCore.Mvc;
using Projekat2.DTOs;
using System;

namespace Projekat2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        [HttpGet]
        [Route("OsnovnaStatistika")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetOsnovnuStatistiku()
        {
            try
            {
                var statistika = DTOManager.DashboardManager.VratiOsnovnuStatistiku();
                return Ok(statistika);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}