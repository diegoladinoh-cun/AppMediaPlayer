using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models.Data;
using Services.DTOs;
using Services.Interfaces;

namespace API.Controllers
{
    [ApiController]
    //[ValidateAntiForgeryToken]
    [Route("api/[controller]")]
    public class ContentController(IContentService contentService, AppDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> Get()
        {
            try
            {
                var enviorementRoute = $"{Request.Scheme}://{Request.Host}";
                var response = await contentService.GetAllContent(enviorementRoute);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }

        [Authorize]
        [HttpGet("types")]
        public async Task<ActionResult> GetContentTypes()
        {
            try
            {
                var response = await contentService.GetContentTypes();
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }

        [Authorize]
        [HttpPost("create")]
        public async Task<ActionResult> Create([FromForm] ContentDto form)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(value => value.Errors)
                        .Select(error => error.ErrorMessage);
                    throw new InvalidOperationException(string.Join(" ", errors));
                }

                if (form.CtoBanner == null && form.CtoVideo == null)
                {
                    throw new InvalidOperationException("Ups! No se han encontrado archivos multimedia para guardar.");
                }

                await contentService.AddContent(form);
                return Ok(new { success = true, message = "Contenido almacenado exitosamente!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update([FromRoute] int id, [FromForm] UpdateContentDto form)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(value => value.Errors)
                        .Select(error => error.ErrorMessage);
                    throw new InvalidOperationException(string.Join(" ", errors));
                }

                var updated = await contentService.UpdateContent(id, form);
                if (!updated)
                {
                    throw new InvalidOperationException("Ups! No se pudo actualizar el contenido.");
                }

                return Ok(new { success = true, message = "Contenido actualizado exitosamente!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }

        [Authorize]
        [HttpPatch("{id}/status")]
        public async Task<ActionResult> ChangeStatus([FromQuery] int id, [FromQuery] int typeContent)
        {
            try
            {
                await contentService.ChangeStatus(id, typeContent);
                return Ok(new { success = true, message = "Contenido eliminado!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                await contentService.Delete(id);
                await transaction.CommitAsync();
                return Ok(new { success = true, message = "Contenido eliminado!" });
            }
            catch (InvalidOperationException ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { success = false, error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }

        [HttpGet("programation")]
        public async Task<ActionResult> GetProgramationHours()
        {
            try
            {
                var response = await contentService.GetProgramationContent();
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }

        [Authorize]
        [HttpPost("setcontent")]
        public async Task<ActionResult> SetHourContent([FromQuery] int id, [FromBody] SetHourDto form)
        {
            try
            {
                await contentService.SetContentHour(id, form.Hour);
                return Ok(new { success = true, message = "Hora de contenido programada!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
            }
        }
    }
}