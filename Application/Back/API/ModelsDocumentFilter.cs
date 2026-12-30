using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace API;

public sealed class ModelsDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        var modelTypes = typeof(Models.TblContenido).Assembly.GetExportedTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                (type.Namespace == "Models" || type.Namespace == "Models.Shared"))
            .OrderBy(type => type.FullName);

        foreach (var modelType in modelTypes)
            context.SchemaGenerator.GenerateSchema(modelType, context.SchemaRepository);
    }
}
