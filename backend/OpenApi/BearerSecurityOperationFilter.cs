using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace E_Commerce_Full_Stack_main.OpenApi;

public sealed class BearerSecurityOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        foreach (var parametro in operation.Parameters ?? [])
        {
            if (parametro.Name is "incluirInactivos" or "incluirInactivas")
            {
                parametro.Description = "Solo administradores pueden incluir registros inactivos; para otros usuarios se ignora.";
            }
        }

        var metadata = context.MethodInfo.GetCustomAttributes(inherit: true)
            .Concat(context.MethodInfo.DeclaringType?.GetCustomAttributes(inherit: true)
                ?? Array.Empty<object>())
            .ToArray();

        if (metadata.OfType<IAllowAnonymous>().Any() ||
            !metadata.OfType<IAuthorizeData>().Any())
        {
            return;
        }

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
        });
    }
}
