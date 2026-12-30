using Azure;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;
using Models.Data;
using Models.Enums;
using Models.Shared;
using Repository.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services;
public class ContentService(
    IContentRepository contentRepository,
    IBannerRepository bannerRepository,
    IVideoRepository videoRepository,
    IStorageService storageService,
    AppDbContext context
    )
    : IContentService
{
    public async Task<List<ContentTypesDto>> GetContentTypes()
    {
        var repository = await contentRepository.GetAllTypesAsync();
        var filterResponse = repository
                .Select(t => new ContentTypesDto
                {
                    Id = t.TctoIdTipoContenidoPk,
                    Description = $"{t.TctoTipoContenido} - {t.TctoDescripcion}"
                })
                .ToList();

        return filterResponse;
    }

    public async Task<List<SpContentDto>> GetAllContent(string enviorementRoute, bool onlyActive)
    {
        var repository = await contentRepository.GetAllAsync();

        // Filtrar solo los contenidos activos si se solicita
        if (onlyActive)
            repository = repository.Where(c => c.CtoEstado).ToList();

        // Complementar la ruta de acceso de los archivos multimedia
        foreach (var item in repository)
        {
            if (item.CtoBanner != null)
                item.CtoBanner = Path.Combine(enviorementRoute, "media", item.CtoBanner).Replace("\\", "/");
            if (item.CtoVideo != null)
                item.CtoVideo = Path.Combine(enviorementRoute, "media", item.CtoVideo).Replace("\\", "/");
        }
        return repository;
    }

    public async Task AddContent(ContentDto content)
    {
        TblContenido model = new()
        {
            CtoTitulo = content.CtoTitulo,
            CtoTipoContenidoFk = content.CtoTipoContenidoFk,
            CtoEstado = content.CtoEstado
        };
        await contentRepository.AddAsync(model);

        var idContent = model.CtoIdContenidoPk;
        switch ((ContentMediaType)content.CtoTipoContenidoFk)
        {
            case ContentMediaType.Banner:
                await AddBanner(idContent, content.CtoTextoBanner, content.CtoEstado, content.CtoBanner, content.CtoDurationBanner);
                break;
            case ContentMediaType.Video:
                if (content.CtoVideo == null)
                    throw new InvalidOperationException("Ups! No se ha encontrado el Video para guardar.");
                await AddVideo(idContent, content.CtoEstado, content.CtoVideo);
                break;
            case ContentMediaType.VideoAndBanner:
                if (content.CtoVideo == null)
                    throw new InvalidOperationException("Ups! No se ha encontrado el Video para guardar.");

                await AddVideo(idContent, content.CtoEstado, content.CtoVideo);
                await AddBanner(idContent, content.CtoTextoBanner, content.CtoEstado, content.CtoBanner, content.CtoDurationBanner);
                break;
            default:
                throw new InvalidOperationException("Ups! No se ha encontrado el tipo de contenido para guardar archivos.");
        }
    }

    public async Task<bool> UpdateContent(int id, UpdateContentDto content)
    {
        if (id <= 0)
            throw new InvalidOperationException("Ups! No se ha encontrado el identificador del contenido.");

        var existingContent = await contentRepository.GetByIdAsync(id);
        if (existingContent == null)
            throw new InvalidOperationException("Ups! No se ha encontrado el contenido.");

        TblBanner? existingBanner = null;
        var contentType = (ContentMediaType)existingContent.CtoTipoContenidoFk;
        if (contentType is ContentMediaType.Banner or ContentMediaType.VideoAndBanner)
        {
            existingBanner = await bannerRepository.GetByIdAsync(id);
            if (existingBanner == null)
                throw new InvalidOperationException("Ups! No se ha encontrado el Banner para actualizar.");
        }

        TblContenido model = new()
        {
            CtoIdContenidoPk = id,
            CtoTitulo = content.CtoTitulo
        };

        var rtn = await contentRepository.UpdateAsync(model);
        if (!rtn)
            throw new InvalidOperationException("Ups! No se pudo actualizar el contenido.");

        if (existingBanner != null)
        {
            TblBanner banner = new()
            {
                BnrIdBannerPk = existingBanner.BnrIdBannerPk,
                BnrTexto = content.CtoTextoBanner,
                BnrDuracion = content.CtoDurationBanner ?? existingBanner.BnrDuracion
            };

            rtn = await bannerRepository.UpdateAsync(banner);
            if (!rtn)
                throw new InvalidOperationException("Ups! No se pudo actualizar la descripción o duración del Banner.");
        }

        return true;
    }

    public async Task<bool> ChangeStatus(int id, int typeContent, bool isActive)
    {
        if (!Enum.IsDefined(typeof(ContentMediaType), typeContent))
            throw new InvalidOperationException("Ups! No se ha encontrado el tipo de contenido.");

        if (!await contentRepository.ChangeStatus(id, isActive))
            throw new InvalidOperationException("Ups! No se ha encontrado el contenido.");

        switch ((ContentMediaType)typeContent)
        {
            case ContentMediaType.Banner:
                if (!await bannerRepository.ChangeStatus(id, isActive))
                    throw new InvalidOperationException("Ups! No se ha encontrado el Banner del contenido.");
                break;
            case ContentMediaType.Video:
                if (!await videoRepository.ChangeStatus(id, isActive))
                    throw new InvalidOperationException("Ups! No se ha encontrado el Video del contenido.");
                break;
            case ContentMediaType.VideoAndBanner:
                if (!await bannerRepository.ChangeStatus(id, isActive))
                    throw new InvalidOperationException("Ups! No se ha encontrado el Banner del contenido.");
                if (!await videoRepository.ChangeStatus(id, isActive))
                    throw new InvalidOperationException("Ups! No se ha encontrado el Video del contenido.");
                break;
        }
        return isActive;
    }

    public async Task Delete(int id)
    {
        if (id <= 0)
            throw new InvalidOperationException("Ups! El identificador del contenido no es válido.");

        await contentRepository.DeleteProgramationsAsync(id);
        await bannerRepository.DeletePermanentlyAsync(id);
        await videoRepository.DeletePermanentlyAsync(id);

        var deleted = await contentRepository.DeletePermanentlyAsync(id);
        if (!deleted)
            throw new InvalidOperationException("Ups! No se ha encontrado el contenido para eliminar.");
    }
    
    public async Task SetContentHour(int id, TimeOnly hour)
    {
        TblProgramacionContenido setHour = new()
        {
            PcoIdContenidoFk = id,
            PcoHoraProgramada = hour,
            PcoEstado = true
        };
        await context.TblProgramacionContenidos.AddAsync(setHour);
        await context.SaveChangesAsync();
    }

    public async Task<List<TblProgramacionContenido>> GetProgramationContent()
    {
        var responseDb = await context.TblProgramacionContenidos
            .Where(p => p.PcoEstado == true)
            .OrderByDescending(p => p.PcoHoraProgramada)
            .ToListAsync();
        return responseDb;
    }

    #region Private Methods
    private async Task AddBanner(int idContent, string? textoBanner, bool estado, IFormFile? file, int? duration)
    {
        var fileRoute = (file != null) ? await AddFile("Banner", file) : null;
        TblBanner banner = new()
        {
            BnrIdContenidoFk = idContent,
            BnrRutaAcceso = fileRoute,
            BnrTexto = textoBanner ?? null,
            BnrDuracion = duration ?? 10,
            BnrEstado = estado
        };
        await bannerRepository.AddAsync(banner);
    }

    private async Task AddVideo(int idContent, bool estado, IFormFile file)
    {
        var fileRoute = await AddFile("Video", file);
        TblVideo video = new()
        {
            VdoIdContenidoFk = idContent,
            VdoRutaAcceso = fileRoute,
            VdoEstado = estado
        };
        await videoRepository.AddAsync(video);
    }

    private async Task<string> AddFile(string folder, IFormFile file)
    {
        var fileRoute = await storageService.SaveFile(folder, file);
        return fileRoute;
    }

    #endregion
}
