using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Medhasya.Smriti.Api.Swagger;

/// <summary>
/// Adds MessagePack as a supported content type for all operations in Swagger.
/// </summary>
public class MessagePackContentTypeOperationFilter : IOperationFilter
{
    private const string MsgPack = "application/x-msgpack";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // Add MessagePack to request body content types
        if (operation.RequestBody != null)
        {
            if (!operation.RequestBody.Content.ContainsKey(MsgPack))
            {
                var first = operation.RequestBody.Content.FirstOrDefault();
                if (first.Value != null)
                {
                    operation.RequestBody.Content.Add(MsgPack, first.Value);
                }
            }
        }
        // Add MessagePack to response content types
        foreach (var response in operation.Responses)
        {
            if (!response.Value.Content.ContainsKey(MsgPack))
            {
                var first = response.Value.Content.FirstOrDefault();
                if (first.Value != null)
                {
                    response.Value.Content.Add(MsgPack, first.Value);
                }
            }
        }
    }
}
