using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Data;
using Services.DTOs;
using Services.Interfaces;

namespace API.Controllers;

/// <summary>
/// Endpoints para consultar y administrar operaciones relacionadas con el contenido multimedia.
/// </summary>
/// <param name="contentService">Servicio de consulta y administración de contenido.</param>
/// <param name="context">Contexto de datos para controlar transacciones de eliminación.</param>
[ApiController]
[Route("api/[controller]")]
public class ContentController(IContentService contentService, AppDbContext context) : ControllerBase
{
    /// <summary>
    /// Consulta el contenido y sus datos relacionados de tipo, banner y video.
    /// </summary>
    /// <remarks>
    /// Lee las entidades TblContenido, TblDicTipoContenido, TblBanner y TblVideo mediante SP_GetAllFullContent.
    /// </remarks>
    [HttpGet]
    public async Task<ActionResult> Get([FromQuery] bool onlyActive = true)
    {
        try
        {
            var enviorementRoute = $"{Request.Scheme}://{Request.Host}";
            var response = await contentService.GetAllContent(enviorementRoute, onlyActive);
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
    /// Crea contenido multimedia y sus registros asociados.
    /// </summary>
    /// <remarks>
    /// Crea un registro en TblContenido y, según el tipo enviado, también en TblBanner, TblVideo o ambas.
    /// Y se guardan los archivos multimedia.
    /// </remarks>
    [Authorize]
    [HttpPost]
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
                throw new InvalidOperationException("Ups! No se han encontrado archivos multimedia para guardar.");

            await contentService.AddContent(form);
            return StatusCode(201, new { success = true, message = "Contenido almacenado exitosamente!" });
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
    /// Actualiza los datos de un contenido existente.
    /// </summary>
    /// <remarks>
    /// Actualiza TblContenido. Para contenido tipo Banner o VideoAndBanner, también actualiza TblBanner.
    /// </remarks>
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
                throw new InvalidOperationException("Ups! No se pudo actualizar el contenido.");

            return StatusCode(200, new { success = true, message = "Contenido actualizado exitosamente!" });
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

    /// <summary>
    /// Actualiza el estado de un contenido y sus registros multimedia asociados.
    /// </summary>
    /// <remarks>
    /// Actualiza el estado en TblContenido y, según typeContent, también en TblBanner, TblVideo o ambas.
    /// </remarks>
    [Authorize]
    [HttpPatch("{id}/status")]
    public async Task<ActionResult> ChangeStatus(
        int id,
        [FromQuery] int typeContent,
        [FromQuery] bool isActive)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            await contentService.ChangeStatus(id, typeContent, isActive);
            await transaction.CommitAsync();
            var message = isActive
                ? "Contenido activado correctamente."
                : "Contenido desactivado correctamente.";
            return StatusCode(200, new { success = true, message });
        }
        catch (InvalidOperationException ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(400, ex.Message);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { success = false, error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
        }
    }

    /// <summary>
    /// Elimina permanentemente un contenido y sus datos relacionados.
    /// </summary>
    /// <remarks>
    /// Elimina registros de TblProgramacionContenido, TblBanner, TblVideo y TblContenido.
    /// </remarks>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete([FromRoute] int id)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            await contentService.Delete(id);
            await transaction.CommitAsync();
            return StatusCode(200, new { success = true, message = "Contenido eliminado!" });
        }
        catch (InvalidOperationException ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(400, ex.Message);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { success = false, error = $"Ups! Ha ocurrido un error inesperado: {ex.Message}" });
        }
    }
}