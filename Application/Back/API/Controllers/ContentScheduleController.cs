using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.DTOs;
using Services.Interfaces;

namespace API.Controllers
{
    /// <summary>
    /// Endpoints para consultar tipos de contenido y administrar su programación.
    /// </summary>
    [ApiController]
    [Route("api/content")]
    public class ContentScheduleController(IContentService contentService) : ControllerBase
    {
        /// <summary>
        /// Consulta los tipos de contenido activos.
        /// </summary>
        /// <remarks>
        /// Lee la entidad TblDicTipoContenido.
        /// </remarks>
        [Authorize]
        [HttpGet("types")]
        public async Task<ActionResult> GetContentTypes()
        {
            try
            {
                var response = await contentService.GetContentTypes();
                return StatusCode(200, response);
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(400, ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }

        /// <summary>
        /// Consulta las programaciones de contenido activas.
        /// </summary>
        /// <remarks>
        /// Lee la entidad TblProgramacionContenido.
        /// </remarks>
        [HttpGet("programation")]
        public async Task<ActionResult> GetProgramationHours()
        {
            try
            {
                var response = await contentService.GetProgramationContent();
                return StatusCode(200, response);
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(400, ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }

        /// <summary>
        /// Programa un contenido a una hora determinada.
        /// </summary>
        /// <remarks>
        /// Crea un registro en TblProgramacionContenido.
        /// </remarks>
        [Authorize]
        [HttpPost("setcontent")]
        public async Task<ActionResult> SetHourContent([FromQuery] int id, [FromBody] SetHourDto form)
        {
            try
            {
                await contentService.SetContentHour(id, form.Hour);
                return StatusCode(200, new { success = true, message = "Hora de contenido programada!" });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(400, ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }
    }
}
