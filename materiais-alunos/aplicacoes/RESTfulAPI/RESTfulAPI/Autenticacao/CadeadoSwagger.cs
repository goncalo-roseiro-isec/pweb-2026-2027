using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace RESTfulAPI.Autenticacao;

// Põe um cadeado no Swagger só nos endpoints que pedem token, e documenta os 401 e 403.
// O Swagger chama o Apply uma vez por endpoint, quando monta a página.
// Ligado no Program.cs: options.OperationFilter<CadeadoSwagger>().
public class CadeadoSwagger : IOperationFilter
{
    public void Apply(OpenApiOperation operacao, OperationFilterContext contexto)
    {
        // Os atributos do método E da classe do controller ([Authorize], [AllowAnonymous]...).
        var atributos = contexto.ApiDescription.ActionDescriptor.EndpointMetadata;

        // Sem [Authorize], ou com [AllowAnonymous]: é público, fica sem cadeado.
        if (!atributos.OfType<IAuthorizeData>().Any() || atributos.OfType<IAllowAnonymous>().Any())
            return;

        // O cadeado: este endpoint usa o esquema "Bearer" (definido no Program.cs).
        var esquema = new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        };
        operacao.Security.Add(new OpenApiSecurityRequirement { [esquema] = [] });

        operacao.Responses.TryAdd("401", new OpenApiResponse { Description = "NAO_AUTENTICADO (sem token), TOKEN_EXPIRADO ou TOKEN_INVALIDO." });

        // 403 só faz sentido se o endpoint pedir um role (Roles = ...).
        if (atributos.OfType<IAuthorizeData>().Any(a => !string.IsNullOrEmpty(a.Roles)))
            operacao.Responses.TryAdd("403", new OpenApiResponse { Description = "SEM_PERMISSAO: o token é válido, mas o utilizador não tem o role pedido." });
    }
}
